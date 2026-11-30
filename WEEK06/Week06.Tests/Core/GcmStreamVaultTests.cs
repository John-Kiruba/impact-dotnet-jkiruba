using System.Buffers.Binary;
using System.Security.Cryptography;
using SecureFileVault.Core.Crypto;
using static Week06.Tests.TestConstants;

namespace Week06.Tests.Core;

// The vault's core logic, driven through MemoryStreams (no disk) except for
// the *File helper tests. A small chunk size forces multi-chunk files.
public class GcmStreamVaultTests
{
    private const string Password = "vault password";
    private const int Chunk = 64;
    private const int Header = GcmStreamVault.HeaderSize; // 41
    private const int ChunkHeader = 21;

    private static byte[] Encrypt(byte[] plaintext, string password = Password, int chunk = Chunk)
    {
        using var output = new MemoryStream();
        GcmStreamVault.Encrypt(new MemoryStream(plaintext), output, password, FastIterations, chunk);
        return output.ToArray();
    }

    private static byte[] Decrypt(byte[] vault, string password = Password)
    {
        using var output = new MemoryStream();
        GcmStreamVault.Decrypt(new MemoryStream(vault), output, password);
        return output.ToArray();
    }

    // Offset of chunk record `index` (all chunks before the last are full).
    private static int RecordOffset(int index) => Header + index * (ChunkHeader + Chunk);

    [Theory]
    [InlineData(0)]
    [InlineData(1)]
    [InlineData(Chunk - 1)]
    [InlineData(Chunk)]
    [InlineData(Chunk + 1)]
    [InlineData(Chunk * 3)]
    [InlineData(Chunk * 3 + 5)]
    public void RoundTrip_IsByteIdentical(int size)
    {
        var plaintext = RandomNumberGenerator.GetBytes(size);

        var vault = Encrypt(plaintext);

        Assert.Equal(plaintext, Decrypt(vault));
        var chunks = Math.Max(1, (size + Chunk - 1) / Chunk);
        Assert.Equal(Header + chunks * ChunkHeader + size, vault.Length);
    }

    [Fact]
    public void SameInputTwice_ProducesDifferentVaults()
    {
        var plaintext = RandomNumberGenerator.GetBytes(200);

        Assert.NotEqual(Encrypt(plaintext), Encrypt(plaintext));
    }

    [Fact]
    public void Ciphertext_DoesNotContainThePlaintext()
    {
        var plaintext = new byte[Chunk * 2]; // all zeros - would show up under ECB-like leakage

        var vault = Encrypt(plaintext);
        var firstCiphertext = vault.AsSpan(Header + ChunkHeader, Chunk).ToArray();
        var secondCiphertext = vault.AsSpan(RecordOffset(1) + ChunkHeader, Chunk).ToArray();

        Assert.NotEqual(plaintext[..Chunk], firstCiphertext);
        Assert.NotEqual(firstCiphertext, secondCiphertext); // identical plaintext chunks, different ciphertext
    }

    // A single flipped bit anywhere in the file must be rejected.
    [Theory]
    [InlineData(4, "version")]
    [InlineData(6, "iterations")]
    [InlineData(10, "chunk size")]
    [InlineData(20, "salt")]
    [InlineData(35, "base nonce")]
    [InlineData(Header + 0, "chunk 0 final flag")]
    [InlineData(Header + 1, "chunk 0 length")]
    [InlineData(Header + 10, "chunk 0 tag")]
    [InlineData(Header + ChunkHeader + 3, "chunk 0 ciphertext")]
    [InlineData(Header + 2 * (ChunkHeader + Chunk) + ChunkHeader, "last chunk ciphertext")]
    public void SingleBitTamper_AnywhereInTheFile_IsRejected(int offset, string _)
    {
        var vault = Encrypt(RandomNumberGenerator.GetBytes(Chunk * 2 + 10));
        vault[offset] ^= 0x01;

        Assert.ThrowsAny<CryptographicException>(() => Decrypt(vault));
    }

    [Fact]
    public void CiphertextTamper_ThrowsAuthenticationTagMismatch()
    {
        var vault = Encrypt(RandomNumberGenerator.GetBytes(Chunk * 2));
        vault[^1] ^= 0x01;

        Assert.Throws<AuthenticationTagMismatchException>(() => Decrypt(vault));
    }

    [Fact]
    public void WrongPassword_IsRejected()
    {
        var vault = Encrypt(RandomNumberGenerator.GetBytes(100));

        Assert.Throws<AuthenticationTagMismatchException>(() => Decrypt(vault, "wrong password"));
    }

    [Fact]
    public void DroppingTheFinalChunk_IsRejectedAsTruncated()
    {
        var vault = Encrypt(RandomNumberGenerator.GetBytes(Chunk * 2 + 10));
        var truncated = vault[..RecordOffset(2)]; // two full chunks, final one gone

        var ex = Assert.ThrowsAny<CryptographicException>(() => Decrypt(truncated));
        Assert.Contains("truncated", ex.Message);
    }

    [Fact]
    public void CuttingAChunkShort_IsRejected()
    {
        var vault = Encrypt(RandomNumberGenerator.GetBytes(Chunk * 2));

        Assert.ThrowsAny<CryptographicException>(() => Decrypt(vault[..^5]));
    }

    [Fact]
    public void AppendingBytes_IsRejected()
    {
        var vault = Encrypt(RandomNumberGenerator.GetBytes(Chunk + 3));

        Assert.ThrowsAny<CryptographicException>(() => Decrypt([.. vault, 0x00]));
    }

    [Fact]
    public void SwappingTwoChunks_IsRejected()
    {
        var vault = Encrypt(RandomNumberGenerator.GetBytes(Chunk * 3));
        var record = ChunkHeader + Chunk;
        var first = vault.AsSpan(RecordOffset(0), record).ToArray();
        vault.AsSpan(RecordOffset(1), record).CopyTo(vault.AsSpan(RecordOffset(0), record));
        first.CopyTo(vault.AsSpan(RecordOffset(1), record));

        Assert.Throws<AuthenticationTagMismatchException>(() => Decrypt(vault));
    }

    [Fact]
    public void ForgingTheFinalFlagOnAnEarlyChunk_IsRejected()
    {
        // Attacker marks chunk 0 as final and drops the rest: the flag is
        // in the associated data, so the tag fails.
        var vault = Encrypt(RandomNumberGenerator.GetBytes(Chunk * 2));
        var forged = vault[..RecordOffset(1)];
        forged[Header] = 1;

        Assert.Throws<AuthenticationTagMismatchException>(() => Decrypt(forged));
    }

    [Fact]
    public void NotAVaultFile_IsRejected()
    {
        Assert.ThrowsAny<CryptographicException>(() => Decrypt(new byte[10]));
        Assert.ThrowsAny<CryptographicException>(() => Decrypt(new byte[100])); // bad magic
    }

    [Theory]
    [InlineData(5, 50_000)]          // iterations below the floor
    [InlineData(5, int.MaxValue)]    // iterations absurdly high
    [InlineData(9, 1)]               // chunk size too small
    [InlineData(9, int.MaxValue)]    // chunk size too big
    public void HostileHeaderValues_AreRejectedBeforeDoingTheWork(int offset, int value)
    {
        var vault = Encrypt(RandomNumberGenerator.GetBytes(10));
        BinaryPrimitives.WriteInt32LittleEndian(vault.AsSpan(offset, 4), value);

        var ex = Assert.ThrowsAny<CryptographicException>(() => Decrypt(vault));
        Assert.Contains("out of range", ex.Message);
    }

    [Fact]
    public void BadChunkHeader_IsRejected()
    {
        var vault = Encrypt(RandomNumberGenerator.GetBytes(Chunk * 2));
        vault[Header] = 7; // flag must be 0 or 1

        var ex = Assert.ThrowsAny<CryptographicException>(() => Decrypt(vault));
        Assert.Contains("bad chunk header", ex.Message);
    }

    [Theory]
    [InlineData(1)]
    [InlineData(GcmStreamVault.MaxChunkSize + 1)]
    public void InvalidChunkSizeArgument_Throws(int chunkSize)
    {
        Assert.Throws<ArgumentOutOfRangeException>(() =>
            GcmStreamVault.Encrypt(new MemoryStream(), new MemoryStream(), Password, FastIterations, chunkSize));
    }

    [Fact]
    public void FileHelpers_RoundTrip()
    {
        using var dir = new TempDir();
        var plain = dir.File("plain.bin");
        File.WriteAllBytes(plain, RandomNumberGenerator.GetBytes(300_001));

        GcmStreamVault.EncryptFile(plain, dir.File("v.vault"), Password, FastIterations);
        GcmStreamVault.DecryptFile(dir.File("v.vault"), dir.File("out.bin"), Password);

        Assert.Equal(File.ReadAllBytes(plain), File.ReadAllBytes(dir.File("out.bin")));
        Assert.False(File.Exists(dir.File("out.bin.partial")));
    }

    [Fact]
    public void FileHelpers_TamperedFile_LeavesNoPlaintextBehind()
    {
        using var dir = new TempDir();
        var plain = dir.File("plain.bin");
        File.WriteAllBytes(plain, RandomNumberGenerator.GetBytes(200_000));
        GcmStreamVault.EncryptFile(plain, dir.File("v.vault"), Password, FastIterations);

        var bytes = File.ReadAllBytes(dir.File("v.vault"));
        bytes[^10] ^= 0x01; // damage the LAST chunk, after earlier chunks were written
        File.WriteAllBytes(dir.File("v.vault"), bytes);

        Assert.ThrowsAny<CryptographicException>(() =>
            GcmStreamVault.DecryptFile(dir.File("v.vault"), dir.File("out.bin"), Password));
        Assert.False(File.Exists(dir.File("out.bin")));
        Assert.False(File.Exists(dir.File("out.bin.partial")));
    }
}
