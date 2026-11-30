using System.Security.Cryptography;
using System.Text;
using SecureFileVault.Core.Crypto;
using SecureFileVault.Core.Files;
using SecureFileVault.Core.Fundamentals;

namespace SecureFileVault.Demos;

// One runnable demo per task (6.1 - 6.13). Each prints the evidence its
// "Done when" asks for. 6.3 and 6.14 are written notes, in CRYPTO-NOTES.md.
internal static class DemoRunner
{
    private static readonly Dictionary<string, (string Title, Action Run)> Demos = new()
    {
        ["6.1"] = ("FileStream I/O + 4 KB chunked read", Task6_1),
        ["6.2"] = ("Encoding vs hashing vs encryption", Task6_2),
        ["6.4"] = ("AES-256-CBC round-trip via CryptoStream", Task6_4),
        ["6.5"] = ("Fresh IV -> different ciphertext", Task6_5),
        ["6.6"] = ("Wrong key under CBC", Task6_6),
        ["6.7"] = ("PBKDF2 key derivation", Task6_7),
        ["6.8"] = ("AES-GCM salt||nonce||tag||ciphertext", Task6_8),
        ["6.9"] = ("Single-byte tamper rejected by GCM", Task6_9),
        ["6.10"] = ("SHA-256 / SHA-512 / HMAC-SHA256 of a file", Task6_10),
        ["6.11"] = ("Constant-time digest comparison", Task6_11),
        ["6.12"] = ("Stream-encrypt a large file (CBC + CryptoStream)", Task6_12),
        ["6.13"] = ("RSA-2048 OAEP-SHA256 (concept)", Task6_13),
    };

    public static void Run(string which)
    {
        var selected = which == "all" ? Demos.Keys.ToList() : new List<string> { which };
        foreach (var key in selected)
        {
            if (!Demos.TryGetValue(key, out var demo))
                throw new ArgumentException($"Unknown demo '{key}'. Choose one of: {string.Join(", ", Demos.Keys)}, all");

            Console.WriteLine();
            Console.WriteLine($"==== Task {key} - {demo.Title} ====");
            demo.Run();
        }
    }

    private static string TempFile(string name) => Path.Combine(Path.GetTempPath(), $"sfv-demo-{name}");

    private static void Task6_1()
    {
        var path = TempFile("6_1.txt");
        var copy = TempFile("6_1-copy.txt");
        var chunked = TempFile("6_1-chunked.bin");
        var big = TempFile("6_1-big.bin");

        FileOperations.WriteText(path, "line 1\n");
        FileOperations.AppendText(path, "line 2 (appended)\n");
        FileOperations.StreamCopy(path, copy);
        Console.Write($"write + append + read:\n{FileOperations.ReadText(path)}");
        Console.WriteLine($"stream-copy matches: {FileOperations.ReadText(copy) == FileOperations.ReadText(path)}");

        FileOperations.GenerateRandomFile(big, 5 * 1024 * 1024 + 123); // deliberately not a multiple of 4 KB
        var chunks = 0;
        using (var source = new FileStream(big, FileMode.Open, FileAccess.Read))
            FileOperations.ReadInChunks(source, _ => chunks++);
        var copied = FileOperations.ChunkedCopy(big, chunked);
        var identical = Digests.DigestsMatch(Digests.Sha256File(big), Digests.Sha256File(chunked));
        Console.WriteLine($"read {copied:N0} bytes in {chunks:N0} x 4 KB chunks (no ReadAllBytes); copy byte-for-byte identical: {identical}");

        foreach (var f in new[] { path, copy, chunked, big })
            File.Delete(f);
    }

    private static void Task6_2()
    {
        const string text = "Hello, Week 6!";
        var encoded = EncodingVsHashing.ToBase64(text);
        Console.WriteLine($"Base64  : {encoded} -> round-trips to \"{EncodingVsHashing.FromBase64(encoded)}\" (no key needed - NOT secrecy)");
        Console.WriteLine($"SHA-256 : {EncodingVsHashing.Sha256Hex(text)} (64 hex chars)");
        Console.WriteLine($"SHA-256 of a 10,000-char string is still {EncodingVsHashing.Sha256Hex(new string('x', 10_000)).Length} hex chars - fixed length, one-way");
        Console.WriteLine("Encryption: reversible only WITH the key - see 6.4.");
    }

    private static void Task6_4()
    {
        var key = AesCbcCipher.GenerateKey();
        var blob = AesCbcCipher.Encrypt("Top secret: exam answers", key);
        Console.WriteLine($"key   : {key.Length * 8}-bit");
        Console.WriteLine($"IV    : {Convert.ToHexString(blob, 0, 16)} (random per run)");
        Console.WriteLine($"cipher: {Convert.ToHexString(blob, 16, blob.Length - 16)}");
        Console.WriteLine($"plain : {AesCbcCipher.Decrypt(blob, key)}");
    }

    private static void Task6_5()
    {
        var key = AesCbcCipher.GenerateKey();
        const string text = "same plaintext every time";
        var a = AesCbcCipher.Encrypt(text, key);
        var b = AesCbcCipher.Encrypt(text, key);
        Console.WriteLine($"run 1: {Convert.ToHexString(a)}");
        Console.WriteLine($"run 2: {Convert.ToHexString(b)}");
        Console.WriteLine($"ciphertexts differ: {!a.SequenceEqual(b)}; both decrypt: {AesCbcCipher.Decrypt(a, key) == text && AesCbcCipher.Decrypt(b, key) == text}");
    }

    private static void Task6_6()
    {
        var blob = AesCbcCipher.Encrypt("only the right key reads this", AesCbcCipher.GenerateKey());
        try
        {
            var garbage = AesCbcCipher.Decrypt(blob, AesCbcCipher.GenerateKey());
            Console.WriteLine($"No exception - padding happened to be valid. Got garbage: {garbage}");
            Console.WriteLine("This is the integrity gap: CBC gave no tamper signal at all.");
        }
        catch (CryptographicException ex)
        {
            Console.WriteLine($"Caught {ex.GetType().Name}: {ex.Message}");
            Console.WriteLine("Only the PADDING broke - CBC has no real tamper signal (~1 in 256 wrong keys decrypt to garbage silently).");
        }
    }

    private static void Task6_7()
    {
        var salt = KeyDerivation.NewSalt();
        var k1 = KeyDerivation.DeriveKey("correct horse", salt);
        var k2 = KeyDerivation.DeriveKey("correct horse", salt);
        var k3 = KeyDerivation.DeriveKey("correct horse", KeyDerivation.NewSalt());
        Console.WriteLine($"PBKDF2-SHA256, {KeyDerivation.DefaultIterations:N0} iterations, 16-byte salt, 32-byte key");
        Console.WriteLine($"same password + same salt -> same key     : {Digests.DigestsMatch(k1, k2)}");
        Console.WriteLine($"same password + different salt -> same key: {Digests.DigestsMatch(k1, k3)}");
    }

    private static void Task6_8()
    {
        var blob = AesGcmCipher.Encrypt("vault password", Encoding.UTF8.GetBytes("GCM protects this"));
        Console.WriteLine($"salt  : {Convert.ToHexString(blob, 0, 16)}");
        Console.WriteLine($"nonce : {Convert.ToHexString(blob, 16, 12)}");
        Console.WriteLine($"tag   : {Convert.ToHexString(blob, 28, 16)}");
        Console.WriteLine($"cipher: {Convert.ToHexString(blob, 44, blob.Length - 44)}");
        Console.WriteLine($"decrypt + tag verified: {Encoding.UTF8.GetString(AesGcmCipher.Decrypt("vault password", blob))}");
    }

    private static void Task6_9()
    {
        var blob = AesGcmCipher.Encrypt("vault password", Encoding.UTF8.GetBytes("do not touch"));
        foreach (var (label, offset) in new[] { ("ciphertext", blob.Length - 1), ("tag", 30) })
        {
            var tampered = (byte[])blob.Clone();
            tampered[offset] ^= 0x01;
            try
            {
                AesGcmCipher.Decrypt("vault password", tampered);
                Console.WriteLine($"{label}: !! accepted");
            }
            catch (AuthenticationTagMismatchException)
            {
                Console.WriteLine($"one bit flipped in {label}: AuthenticationTagMismatchException - rejected, no garbage returned");
            }
        }
        Console.WriteLine("Contrast 6.6: CBC could only fail by accident (padding); GCM detects ANY change.");
    }

    private static void Task6_10()
    {
        var path = TempFile("6_10.bin");
        FileOperations.WriteText(path, "integrity matters");
        var key1 = RandomNumberGenerator.GetBytes(32);
        var key2 = RandomNumberGenerator.GetBytes(32);
        Console.WriteLine($"SHA-256 run 1: {Convert.ToHexString(Digests.Sha256File(path))}");
        Console.WriteLine($"SHA-256 run 2: {Convert.ToHexString(Digests.Sha256File(path))}");
        Console.WriteLine($"SHA-512      : {Convert.ToHexString(Digests.Sha512File(path))[..64]}...");
        Console.WriteLine($"HMAC key A   : {Convert.ToHexString(Digests.HmacSha256File(key1, path))}");
        Console.WriteLine($"HMAC key B   : {Convert.ToHexString(Digests.HmacSha256File(key2, path))}");
        File.Delete(path);
    }

    private static void Task6_11()
    {
        var a = SHA256.HashData("abc"u8);
        var b = SHA256.HashData("abc"u8);
        var c = SHA256.HashData("abd"u8);
        Console.WriteLine($"a == b (reference compare!)  : {a == b}");
        Console.WriteLine($"FixedTimeEquals(a, b)        : {Digests.DigestsMatch(a, b)}");
        Console.WriteLine($"FixedTimeEquals(a, c)        : {Digests.DigestsMatch(a, c)}");
    }

    private static void Task6_12()
    {
        const long sizeMb = 100;
        var plain = TempFile("6_12.bin");
        var cipher = TempFile("6_12.cbc");
        var restored = TempFile("6_12-restored.bin");
        var key = AesCbcCipher.GenerateKey();

        FileOperations.GenerateRandomFile(plain, sizeMb * 1024 * 1024);
        CbcFileStreamer.EncryptFile(plain, cipher, key);
        CbcFileStreamer.DecryptFile(cipher, restored, key);

        var identical = Digests.DigestsMatch(Digests.Sha256File(plain), Digests.Sha256File(restored));
        var peak = System.Diagnostics.Process.GetCurrentProcess().PeakWorkingSet64 / (1024 * 1024);
        Console.WriteLine($"{new FileInfo(plain).Length:N0} bytes -> {new FileInfo(cipher).Length:N0} encrypted -> {new FileInfo(restored).Length:N0} restored");
        Console.WriteLine($"byte-identical: {identical}; peak working set {peak} MB (file never loaded whole)");
        Console.WriteLine("Vault equivalent with integrity: `SecureFileVault selftest`.");

        foreach (var f in new[] { plain, cipher, restored })
            File.Delete(f);
    }

    private static void Task6_13()
    {
        using var rsa = new RsaOaepDemo();
        var cipher = rsa.EncryptWithPublicKey("short secret");
        Console.WriteLine($"RSA-{rsa.KeySizeBits}, OAEP-SHA256: {cipher.Length}-byte ciphertext -> \"{rsa.DecryptWithPrivateKey(cipher)}\"");
        Console.WriteLine($"max plaintext: {rsa.MaxPlaintextBytes} bytes");
        try
        {
            rsa.EncryptWithPublicKey(new string('x', rsa.MaxPlaintextBytes + 1));
        }
        catch (CryptographicException)
        {
            Console.WriteLine($"{rsa.MaxPlaintextBytes + 1} bytes -> CryptographicException: RSA can't do bulk data (use hybrid RSA+AES).");
        }
    }
}
