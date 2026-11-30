using System.Security.Cryptography;

namespace SecureFileVault.Core.Crypto;

// Task 6.12 - stream-encrypt a large file with FileStream -> CryptoStream,
// so the file is never loaded into memory whole.
//
// CryptoStreamMode:
//   - ENCRYPT uses Write mode: we write plaintext INTO the CryptoStream, and
//     it writes ciphertext on to the destination FileStream.
//   - DECRYPT uses Read mode: we read plaintext OUT of a CryptoStream that
//     itself reads ciphertext from the source FileStream.
//
// Disposal order: the CryptoStream must be disposed (FlushFinalBlock writes
// the last padded block) BEFORE the FileStream under it is closed. Nested
// `using` declarations dispose in reverse order of declaration, so
// declaring the FileStream first and the CryptoStream second gets this
// right. Close the file first and the last block is silently lost.
//
// File layout: IV (16) ‖ AES-256-CBC ciphertext. This is the CBC
// illustration for 6.12. CBC has no integrity check (see AesCbcCipher), so
// the real vault streams with AES-GCM instead (GcmStreamVault).
public static class CbcFileStreamer
{
    private const int BufferSize = 1 << 16;

    public static void EncryptFile(string inputPath, string outputPath, byte[] key)
    {
        using var aes = CreateAes(key);
        aes.GenerateIV();

        using var input = new FileStream(inputPath, FileMode.Open, FileAccess.Read, FileShare.Read, BufferSize);
        using var output = new FileStream(outputPath, FileMode.Create, FileAccess.Write, FileShare.None, BufferSize);
        output.Write(aes.IV);

        using var crypto = new CryptoStream(output, aes.CreateEncryptor(), CryptoStreamMode.Write);
        input.CopyTo(crypto, BufferSize);
        // crypto is disposed first (declared last) -> FlushFinalBlock -> then output closes.
    }

    public static void DecryptFile(string inputPath, string outputPath, byte[] key)
    {
        using var input = new FileStream(inputPath, FileMode.Open, FileAccess.Read, FileShare.Read, BufferSize);
        var iv = new byte[AesCbcCipher.IvSizeBytes];
        input.ReadExactly(iv);

        using var aes = CreateAes(key);
        aes.IV = iv;

        using var output = new FileStream(outputPath, FileMode.Create, FileAccess.Write, FileShare.None, BufferSize);
        using var crypto = new CryptoStream(input, aes.CreateDecryptor(), CryptoStreamMode.Read);
        crypto.CopyTo(output, BufferSize);
    }

    private static Aes CreateAes(byte[] key)
    {
        if (key.Length != AesCbcCipher.KeySizeBytes)
            throw new ArgumentException($"Key must be {AesCbcCipher.KeySizeBytes} bytes (AES-256).", nameof(key));

        var aes = Aes.Create();
        aes.Key = key;
        aes.Mode = CipherMode.CBC;
        aes.Padding = PaddingMode.PKCS7;
        return aes;
    }
}
