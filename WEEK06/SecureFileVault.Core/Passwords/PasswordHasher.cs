using System.Globalization;
using System.Security.Cryptography;
using SecureFileVault.Core.Crypto;

namespace SecureFileVault.Core.Passwords;

// Task 6.15 (password storage) - reuses the Task 6.7 PBKDF2 derivation.
// A password is NEVER stored; only a salted, slow hash in a self-describing
// string:
//
//   PBKDF2-SHA256$<iterations>$<base64 salt>$<base64 hash>
//
// Storing the iteration count lets it be raised later: old hashes still
// verify with their own count. Verify compares in constant time.
public static class PasswordHasher
{
    private const string Prefix = "PBKDF2-SHA256";
    private const int HashSizeBytes = 32;

    public static string Hash(string password, int iterations = KeyDerivation.DefaultIterations)
    {
        var salt = KeyDerivation.NewSalt();
        var hash = KeyDerivation.DeriveKey(password, salt, iterations, HashSizeBytes);
        return string.Join('$', Prefix, iterations.ToString(CultureInfo.InvariantCulture),
            Convert.ToBase64String(salt), Convert.ToBase64String(hash));
    }

    // Returns false (never throws) for a wrong password or a malformed hash.
    public static bool Verify(string password, string storedHash)
    {
        if (password is null || string.IsNullOrEmpty(storedHash))
            return false;

        var parts = storedHash.Split('$');
        if (parts.Length != 4 || parts[0] != Prefix)
            return false;

        if (!int.TryParse(parts[1], NumberStyles.None, CultureInfo.InvariantCulture, out var iterations)
            || iterations < KeyDerivation.MinimumIterations || iterations > KeyDerivation.MaximumIterations)
            return false;

        byte[] salt, expected;
        try
        {
            salt = Convert.FromBase64String(parts[2]);
            expected = Convert.FromBase64String(parts[3]);
        }
        catch (FormatException)
        {
            return false;
        }

        if (salt.Length < KeyDerivation.SaltSizeBytes || expected.Length != HashSizeBytes)
            return false;

        var actual = KeyDerivation.DeriveKey(password, salt, iterations, HashSizeBytes);
        return CryptographicOperations.FixedTimeEquals(expected, actual);
    }
}
