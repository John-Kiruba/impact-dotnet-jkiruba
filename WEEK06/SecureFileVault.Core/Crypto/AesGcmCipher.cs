using System.Security.Cryptography;

namespace SecureFileVault.Core.Crypto;

// Tasks 6.8 & 6.9 - password-based authenticated encryption of one
// in-memory message with AES-256-GCM.
//
// Output layout: salt (16) ‖ nonce (12) ‖ tag (16) ‖ ciphertext (n)
//
// GCM produces an authentication TAG over the ciphertext. Decrypt
// recomputes it and, if even one bit of salt/nonce/tag/ciphertext was
// changed, throws AuthenticationTagMismatchException and returns nothing -
// never garbage. That is the integrity guarantee CBC (Task 6.6) could not
// give: CBC only "fails" when padding happens to break.
//
// Nonce rule: a GCM nonce must NEVER repeat under the same key - reuse
// leaks the XOR of the plaintexts and lets an attacker forge tags. Here a
// fresh random salt gives a fresh key per message AND the nonce is random,
// so a repeat is doubly ruled out.
public static class AesGcmCipher
{
    public const int NonceSizeBytes = 12; // AesGcm.NonceByteSizes.MaxSize
    public const int TagSizeBytes = 16;   // AesGcm.TagByteSizes.MaxSize
    public const int HeaderSizeBytes = KeyDerivation.SaltSizeBytes + NonceSizeBytes + TagSizeBytes;

    public static byte[] Encrypt(string password, ReadOnlySpan<byte> plaintext, int iterations = KeyDerivation.DefaultIterations)
    {
        var salt = KeyDerivation.NewSalt();
        var key = KeyDerivation.DeriveKey(password, salt, iterations);
        try
        {
            var output = new byte[HeaderSizeBytes + plaintext.Length];
            var nonce = output.AsSpan(KeyDerivation.SaltSizeBytes, NonceSizeBytes);
            var tag = output.AsSpan(KeyDerivation.SaltSizeBytes + NonceSizeBytes, TagSizeBytes);
            var ciphertext = output.AsSpan(HeaderSizeBytes);

            salt.CopyTo(output, 0);
            RandomNumberGenerator.Fill(nonce);

            using var aes = new AesGcm(key, TagSizeBytes);
            aes.Encrypt(nonce, plaintext, ciphertext, tag);
            return output;
        }
        finally
        {
            CryptographicOperations.ZeroMemory(key);
        }
    }

    // Throws AuthenticationTagMismatchException (a CryptographicException)
    // on a wrong password or ANY tampering.
    public static byte[] Decrypt(string password, ReadOnlySpan<byte> blob, int iterations = KeyDerivation.DefaultIterations)
    {
        if (blob.Length < HeaderSizeBytes)
            throw new CryptographicException("Input is too short to be an AES-GCM message.");

        var salt = blob[..KeyDerivation.SaltSizeBytes].ToArray();
        var nonce = blob.Slice(KeyDerivation.SaltSizeBytes, NonceSizeBytes);
        var tag = blob.Slice(KeyDerivation.SaltSizeBytes + NonceSizeBytes, TagSizeBytes);
        var ciphertext = blob[HeaderSizeBytes..];

        var key = KeyDerivation.DeriveKey(password, salt, iterations);
        try
        {
            var plaintext = new byte[ciphertext.Length];
            using var aes = new AesGcm(key, TagSizeBytes);
            aes.Decrypt(nonce, ciphertext, tag, plaintext);
            return plaintext;
        }
        finally
        {
            CryptographicOperations.ZeroMemory(key);
        }
    }
}
