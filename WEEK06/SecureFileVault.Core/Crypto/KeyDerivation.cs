using System.Security.Cryptography;

namespace SecureFileVault.Core.Crypto;

// Task 6.7 - password -> AES key with PBKDF2 (Rfc2898DeriveBytes).
//
// Why a SALT: without one, the same password always yields the same key,
// so an attacker can precompute keys for common passwords once (rainbow
// tables) and spot users who share a password. A random 16-byte salt per
// file/user makes every derivation unique, so each guess has to be redone
// per target.
//
// Why ITERATIONS: a password has far less entropy than a random key. Making
// each derivation cost hundreds of thousands of HMAC-SHA256 rounds is cheap
// once for the real user, but multiplies the cost of every brute-force
// guess by the same factor. The iteration count is stored with the output
// so it can be raised later without breaking old files/hashes.
public static class KeyDerivation
{
    public const int SaltSizeBytes = 16;
    public const int KeySizeBytes = 32;

    // OWASP's current PBKDF2-HMAC-SHA256 recommendation; the course floor is
    // 100,000. Anything below the floor is rejected outright.
    public const int DefaultIterations = 600_000;
    public const int MinimumIterations = 100_000;

    // Upper bound when READING an iteration count from an untrusted file
    // header, so a crafted file can't make us spin for hours.
    public const int MaximumIterations = 10_000_000;

    public static byte[] NewSalt() => RandomNumberGenerator.GetBytes(SaltSizeBytes);

    public static byte[] DeriveKey(string password, byte[] salt, int iterations = DefaultIterations, int keySizeBytes = KeySizeBytes)
    {
        ArgumentNullException.ThrowIfNull(password);
        ArgumentNullException.ThrowIfNull(salt);
        if (salt.Length < SaltSizeBytes)
            throw new ArgumentException($"Salt must be at least {SaltSizeBytes} bytes.", nameof(salt));
        if (iterations < MinimumIterations || iterations > MaximumIterations)
            throw new ArgumentOutOfRangeException(nameof(iterations), iterations,
                $"Iterations must be between {MinimumIterations:N0} and {MaximumIterations:N0}.");

        return Rfc2898DeriveBytes.Pbkdf2(password, salt, iterations, HashAlgorithmName.SHA256, keySizeBytes);
    }
}
