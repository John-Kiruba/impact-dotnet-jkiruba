using System.Security.Cryptography;
using System.Text;

namespace SecureFileVault.Core.Crypto;

// Tasks 6.4-6.6 - AES-256 in CBC mode through CryptoStream over a
// MemoryStream.
//
// Output layout: IV (16 bytes) ‖ ciphertext. The IV is NOT secret - it only
// has to be unpredictable and never reused under the same key - so it is
// stored in the clear right next to the ciphertext it belongs to.
//
// INTEGRITY GAP (Task 6.6): CBC provides confidentiality only. Decrypting
// with the wrong key, or after an attacker flips a bit, is only "noticed"
// if the garbage happens to break the PKCS#7 padding - then CryptoStream
// throws CryptographicException. Roughly 1 time in 256 the garbage still
// ends in valid padding and you get wrong plaintext with NO error at all.
// Broken padding is an accident, not a tamper signal - and leaking "bad
// padding" vs "bad data" to a caller is exactly the padding-oracle attack.
// That's why the vault uses AES-GCM (see AesGcmCipher), or CBC must be
// paired with an HMAC (encrypt-then-MAC).
public static class AesCbcCipher
{
    public const int KeySizeBytes = 32; // AES-256
    public const int IvSizeBytes = 16;  // AES block size

    public static byte[] GenerateKey() => RandomNumberGenerator.GetBytes(KeySizeBytes);

    public static byte[] Encrypt(string plaintext, byte[] key)
    {
        using var aes = Aes.Create();
        aes.GenerateIV(); // fresh random IV on every call
        return Encrypt(plaintext, key, aes.IV);
    }

    // Overload with an explicit IV so tests can pin the inputs; callers in
    // the app always use the random-IV overload above.
    public static byte[] Encrypt(string plaintext, byte[] key, byte[] iv)
    {
        ValidateKey(key);
        if (iv.Length != IvSizeBytes)
            throw new ArgumentException($"IV must be {IvSizeBytes} bytes.", nameof(iv));

        using var aes = Aes.Create();
        aes.Key = key;
        aes.IV = iv;
        aes.Mode = CipherMode.CBC;
        aes.Padding = PaddingMode.PKCS7;

        using var output = new MemoryStream();
        output.Write(iv); // IV stored alongside the ciphertext

        // CryptoStream must be disposed (which calls FlushFinalBlock and
        // writes the padded last block) BEFORE we read the MemoryStream.
        using (var crypto = new CryptoStream(output, aes.CreateEncryptor(), CryptoStreamMode.Write, leaveOpen: true))
        {
            crypto.Write(Encoding.UTF8.GetBytes(plaintext));
        }

        return output.ToArray();
    }

    // Throws CryptographicException when the padding is invalid (usually,
    // but not always, the case for a wrong key - see the class comment).
    public static string Decrypt(byte[] ivAndCiphertext, byte[] key)
    {
        ValidateKey(key);
        if (ivAndCiphertext.Length < IvSizeBytes)
            throw new CryptographicException("Input is too short to contain an IV.");

        using var aes = Aes.Create();
        aes.Key = key;
        aes.IV = ivAndCiphertext[..IvSizeBytes];
        aes.Mode = CipherMode.CBC;
        aes.Padding = PaddingMode.PKCS7;

        using var input = new MemoryStream(ivAndCiphertext, IvSizeBytes, ivAndCiphertext.Length - IvSizeBytes);
        using var crypto = new CryptoStream(input, aes.CreateDecryptor(), CryptoStreamMode.Read);
        using var reader = new StreamReader(crypto, Encoding.UTF8);
        return reader.ReadToEnd();
    }

    private static void ValidateKey(byte[] key)
    {
        if (key.Length != KeySizeBytes)
            throw new ArgumentException($"Key must be {KeySizeBytes} bytes (AES-256).", nameof(key));
    }
}
