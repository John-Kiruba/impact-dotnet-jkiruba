using System.Security.Cryptography;
using System.Text;

namespace SecureFileVault.Core.Fundamentals;

// Task 6.2 - the three-way difference, one line each:
//
//   Encoding   (Base64): reversible by ANYONE, no secret involved - it only
//              changes representation. Wrong tool for hiding anything.
//   Hashing    (SHA-256): one-way, fixed-length fingerprint - you can never
//              get the input back. Wrong tool when you need the data back,
//              and a plain fast hash is the wrong tool for passwords (use
//              a slow salted KDF like PBKDF2 instead).
//   Encryption (AES): reversible ONLY with the key. Wrong tool when you just
//              need to check integrity/equality (hash) or make bytes
//              text-safe (encode).
public static class EncodingVsHashing
{
    public static string ToBase64(string text) => Convert.ToBase64String(Encoding.UTF8.GetBytes(text));

    public static string FromBase64(string base64) => Encoding.UTF8.GetString(Convert.FromBase64String(base64));

    // Always 32 bytes (64 hex chars), whatever the input length.
    public static string Sha256Hex(string text) => Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(text)));
}
