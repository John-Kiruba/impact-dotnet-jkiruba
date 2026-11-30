using System.Buffers.Binary;
using System.Security.Cryptography;

namespace SecureFileVault.Core.Crypto;

// The SecureFileVault engine: password -> PBKDF2 -> AES-256-GCM, streamed.
//
// AesGcm is a one-shot API (it needs the whole message), so a 100 MB+ file
// is split into fixed-size chunks and each chunk is sealed on its own. Only
// two chunk buffers are ever in memory, whatever the file size.
//
// File format (all integers little-endian):
//
//   Header (41 bytes)
//     magic "SFV1" (4) | version (1) | iterations (4) | chunkSize (4)
//     | salt (16) | baseNonce (12)
//   Then one record per chunk:
//     isFinal (1) | length (4) | tag (16) | ciphertext (length)
//
// Why each piece is there:
//   - salt + iterations: re-derive the same key from the password.
//   - nonce per chunk = baseNonce XOR chunkIndex: unique for every chunk of
//     this file, and the key itself is unique per file (random salt), so a
//     nonce is never reused under a key.
//   - Associated data (authenticated, not encrypted) for every chunk =
//     header ‖ chunkIndex ‖ isFinal. So the header can't be edited, chunks
//     can't be reordered or swapped, and the stream can't be truncated or
//     extended without a tag failing.
//
// Tamper behaviour: any changed byte makes Decrypt throw
// AuthenticationTagMismatchException (a CryptographicException). Chunks
// before the damaged one were already verified and written, so the
// *File helpers decrypt into a temp file and delete it on failure: the
// caller never sees partial plaintext.
public static class GcmStreamVault
{
    public const int DefaultChunkSize = 64 * 1024;
    public const int MinChunkSize = 16;
    public const int MaxChunkSize = 16 * 1024 * 1024;

    private const byte FormatVersion = 1;
    private const int NonceSize = AesGcmCipher.NonceSizeBytes;
    private const int TagSize = AesGcmCipher.TagSizeBytes;
    private static ReadOnlySpan<byte> Magic => "SFV1"u8;

    public const int HeaderSize = 4 + 1 + 4 + 4 + KeyDerivation.SaltSizeBytes + NonceSize; // 41
    private const int ChunkHeaderSize = 1 + 4 + TagSize;                                    // 21
    private const int AadSize = HeaderSize + 8 + 1;

    public static void Encrypt(Stream input, Stream output, string password,
        int iterations = KeyDerivation.DefaultIterations, int chunkSize = DefaultChunkSize)
    {
        ArgumentNullException.ThrowIfNull(input);
        ArgumentNullException.ThrowIfNull(output);
        if (chunkSize < MinChunkSize || chunkSize > MaxChunkSize)
            throw new ArgumentOutOfRangeException(nameof(chunkSize), chunkSize,
                $"Chunk size must be between {MinChunkSize} and {MaxChunkSize} bytes.");

        var salt = KeyDerivation.NewSalt();
        var baseNonce = RandomNumberGenerator.GetBytes(NonceSize);
        var key = KeyDerivation.DeriveKey(password, salt, iterations);

        try
        {
            var header = BuildHeader(iterations, chunkSize, salt, baseNonce);
            output.Write(header);

            using var aes = new AesGcm(key, TagSize);
            var current = new byte[chunkSize];
            var next = new byte[chunkSize];
            var ciphertext = new byte[chunkSize];
            var tag = new byte[TagSize];
            var nonce = new byte[NonceSize];
            var aad = new byte[AadSize];
            var chunkHeader = new byte[ChunkHeaderSize];
            header.CopyTo(aad, 0);

            var currentLength = input.ReadAtLeast(current, chunkSize, throwOnEndOfStream: false);
            long index = 0;

            while (true)
            {
                // Read one chunk ahead: the only way to know whether the
                // current chunk is the last one is to see if anything follows.
                var nextLength = currentLength == chunkSize
                    ? input.ReadAtLeast(next, chunkSize, throwOnEndOfStream: false)
                    : 0;
                var isFinal = nextLength == 0;

                BuildNonce(baseNonce, index, nonce);
                FillChunkAad(aad, index, isFinal);
                aes.Encrypt(nonce, current.AsSpan(0, currentLength), ciphertext.AsSpan(0, currentLength), tag, aad);

                chunkHeader[0] = isFinal ? (byte)1 : (byte)0;
                BinaryPrimitives.WriteInt32LittleEndian(chunkHeader.AsSpan(1, 4), currentLength);
                tag.CopyTo(chunkHeader, 5);
                output.Write(chunkHeader);
                output.Write(ciphertext, 0, currentLength);

                if (isFinal)
                    break;

                (current, next) = (next, current);
                currentLength = nextLength;
                index++;
            }

            CryptographicOperations.ZeroMemory(current);
            CryptographicOperations.ZeroMemory(next);
        }
        finally
        {
            CryptographicOperations.ZeroMemory(key);
        }
    }

    // Throws CryptographicException (or its subclass
    // AuthenticationTagMismatchException) on a wrong password, any tampered
    // byte, a truncated or extended file, or a file that isn't a vault.
    public static void Decrypt(Stream input, Stream output, string password)
    {
        ArgumentNullException.ThrowIfNull(input);
        ArgumentNullException.ThrowIfNull(output);

        var header = new byte[HeaderSize];
        if (input.ReadAtLeast(header, HeaderSize, throwOnEndOfStream: false) < HeaderSize)
            throw new CryptographicException("Not a SecureFileVault file (header is truncated).");

        var (iterations, chunkSize, salt, baseNonce) = ParseHeader(header);
        var key = KeyDerivation.DeriveKey(password, salt, iterations);

        try
        {
            using var aes = new AesGcm(key, TagSize);
            var chunkHeader = new byte[ChunkHeaderSize];
            var ciphertext = new byte[chunkSize];
            var plaintext = new byte[chunkSize];
            var nonce = new byte[NonceSize];
            var aad = new byte[AadSize];
            header.CopyTo(aad, 0);

            for (long index = 0; ; index++)
            {
                if (input.ReadAtLeast(chunkHeader, ChunkHeaderSize, throwOnEndOfStream: false) < ChunkHeaderSize)
                    throw new CryptographicException("Vault file is truncated (final chunk missing).");

                var flag = chunkHeader[0];
                var length = BinaryPrimitives.ReadInt32LittleEndian(chunkHeader.AsSpan(1, 4));
                var tag = chunkHeader.AsSpan(5, TagSize);

                if (flag > 1 || length < 0 || length > chunkSize || (flag == 0 && length != chunkSize))
                    throw new CryptographicException("Vault file is corrupt (bad chunk header).");

                // Bound the read to exactly `length` bytes: ReadAtLeast fills
                // as much of the span as it can, so passing the whole buffer
                // would swallow bytes that belong after this chunk.
                if (input.ReadAtLeast(ciphertext.AsSpan(0, length), length, throwOnEndOfStream: false) < length)
                    throw new CryptographicException("Vault file is truncated (chunk cut short).");

                var isFinal = flag == 1;
                BuildNonce(baseNonce, index, nonce);
                FillChunkAad(aad, index, isFinal);

                // Verifies the tag BEFORE producing any plaintext for this chunk.
                aes.Decrypt(nonce, ciphertext.AsSpan(0, length), tag, plaintext.AsSpan(0, length), aad);
                output.Write(plaintext, 0, length);

                if (isFinal)
                {
                    if (input.ReadByte() != -1)
                        throw new CryptographicException("Vault file has unexpected data after the final chunk.");
                    break;
                }
            }

            CryptographicOperations.ZeroMemory(plaintext);
        }
        finally
        {
            CryptographicOperations.ZeroMemory(key);
        }
    }

    public static void EncryptFile(string inputPath, string outputPath, string password,
        int iterations = KeyDerivation.DefaultIterations, int chunkSize = DefaultChunkSize) =>
        WriteViaTempFile(outputPath, output =>
        {
            using var input = new FileStream(inputPath, FileMode.Open, FileAccess.Read, FileShare.Read, 1 << 16);
            Encrypt(input, output, password, iterations, chunkSize);
        });

    public static void DecryptFile(string inputPath, string outputPath, string password) =>
        WriteViaTempFile(outputPath, output =>
        {
            using var input = new FileStream(inputPath, FileMode.Open, FileAccess.Read, FileShare.Read, 1 << 16);
            Decrypt(input, output, password);
        });

    // Writes to "<output>.partial" and only renames it into place when the
    // whole operation succeeded; on any failure the partial file is deleted.
    private static void WriteViaTempFile(string outputPath, Action<Stream> write)
    {
        var tempPath = outputPath + ".partial";
        try
        {
            using (var output = new FileStream(tempPath, FileMode.Create, FileAccess.Write, FileShare.None, 1 << 16))
            {
                write(output);
            }

            File.Move(tempPath, outputPath, overwrite: true);
        }
        catch
        {
            File.Delete(tempPath);
            throw;
        }
    }

    private static byte[] BuildHeader(int iterations, int chunkSize, byte[] salt, byte[] baseNonce)
    {
        var header = new byte[HeaderSize];
        var span = header.AsSpan();
        Magic.CopyTo(span);
        span[4] = FormatVersion;
        BinaryPrimitives.WriteInt32LittleEndian(span.Slice(5, 4), iterations);
        BinaryPrimitives.WriteInt32LittleEndian(span.Slice(9, 4), chunkSize);
        salt.CopyTo(span.Slice(13, KeyDerivation.SaltSizeBytes));
        baseNonce.CopyTo(span.Slice(13 + KeyDerivation.SaltSizeBytes, NonceSize));
        return header;
    }

    private static (int Iterations, int ChunkSize, byte[] Salt, byte[] BaseNonce) ParseHeader(byte[] header)
    {
        var span = header.AsSpan();
        if (!span[..4].SequenceEqual(Magic))
            throw new CryptographicException("Not a SecureFileVault file (bad magic).");
        if (span[4] != FormatVersion)
            throw new CryptographicException($"Unsupported vault format version {span[4]}.");

        var iterations = BinaryPrimitives.ReadInt32LittleEndian(span.Slice(5, 4));
        var chunkSize = BinaryPrimitives.ReadInt32LittleEndian(span.Slice(9, 4));

        // The header is authenticated, but only AFTER we've derived the key
        // from it - so bound these first to stop a crafted header asking for
        // a billion PBKDF2 rounds or a 2 GB buffer.
        if (iterations < KeyDerivation.MinimumIterations || iterations > KeyDerivation.MaximumIterations)
            throw new CryptographicException("Vault file is corrupt (iteration count out of range).");
        if (chunkSize < MinChunkSize || chunkSize > MaxChunkSize)
            throw new CryptographicException("Vault file is corrupt (chunk size out of range).");

        var salt = span.Slice(13, KeyDerivation.SaltSizeBytes).ToArray();
        var baseNonce = span.Slice(13 + KeyDerivation.SaltSizeBytes, NonceSize).ToArray();
        return (iterations, chunkSize, salt, baseNonce);
    }

    // nonce = baseNonce with its last 8 bytes XOR'd with the chunk index.
    private static void BuildNonce(byte[] baseNonce, long index, byte[] nonce)
    {
        baseNonce.CopyTo(nonce, 0);
        var counter = nonce.AsSpan(NonceSize - 8, 8);
        var mixed = BinaryPrimitives.ReadUInt64BigEndian(counter) ^ (ulong)index;
        BinaryPrimitives.WriteUInt64BigEndian(counter, mixed);
    }

    private static void FillChunkAad(byte[] aad, long index, bool isFinal)
    {
        BinaryPrimitives.WriteInt64LittleEndian(aad.AsSpan(HeaderSize, 8), index);
        aad[HeaderSize + 8] = isFinal ? (byte)1 : (byte)0;
    }
}
