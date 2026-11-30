using System.Security.Cryptography;

namespace SecureFileVault.Core.Crypto;

// Tasks 6.10 & 6.11 - hashing, HMAC and constant-time comparison.
//
// HASH vs HMAC: SHA-256/512 proves WHAT the bytes are - anyone can
// recompute it, so an attacker who swaps the file can just swap the hash
// too. HMAC-SHA256 mixes in a secret key, so a matching tag also proves WHO
// produced it (someone holding the key). Change the key and the HMAC
// changes completely, even for identical data.
//
// All of these read the stream incrementally - files are never loaded whole.
public static class Digests
{
    public static byte[] Sha256(Stream data) => SHA256.HashData(data);

    public static byte[] Sha512(Stream data) => SHA512.HashData(data);

    public static byte[] HmacSha256(byte[] key, Stream data) => HMACSHA256.HashData(key, data);

    public static byte[] Sha256File(string path)
    {
        using var stream = OpenRead(path);
        return Sha256(stream);
    }

    public static byte[] Sha512File(string path)
    {
        using var stream = OpenRead(path);
        return Sha512(stream);
    }

    public static byte[] HmacSha256File(byte[] key, string path)
    {
        using var stream = OpenRead(path);
        return HmacSha256(key, stream);
    }

    // Task 6.11. `a == b` on byte[] compares REFERENCES, so it's simply
    // wrong. SequenceEqual compares contents but returns at the FIRST
    // differing byte - so how long it takes reveals how many leading bytes
    // of a guess were right. An attacker who can time many requests can use
    // that to recover a secret MAC/hash one byte at a time (a timing side
    // channel). FixedTimeEquals always inspects every byte, so the time
    // depends only on the length, never on where the first mismatch is.
    public static bool DigestsMatch(ReadOnlySpan<byte> expected, ReadOnlySpan<byte> actual) =>
        CryptographicOperations.FixedTimeEquals(expected, actual);

    private static FileStream OpenRead(string path) =>
        new(path, FileMode.Open, FileAccess.Read, FileShare.Read, 1 << 16);
}
