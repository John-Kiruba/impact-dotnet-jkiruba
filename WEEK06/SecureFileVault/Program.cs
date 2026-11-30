using System.Diagnostics;
using System.Security.Cryptography;
using SecureFileVault;
using SecureFileVault.Core.Crypto;
using SecureFileVault.Core.Files;
using SecureFileVault.Core.Passwords;
using SecureFileVault.Demos;

// SecureFileVault - password -> PBKDF2 -> AES-256-GCM streaming
// encrypt/decrypt with tamper rejection. The crypto lives in
// SecureFileVault.Core; this file only parses arguments and prints.
return args.FirstOrDefault()?.ToLowerInvariant() switch
{
    "encrypt" when args.Length == 3 => Run(() => Encrypt(args[1], args[2])),
    "decrypt" when args.Length == 3 => Run(() => Decrypt(args[1], args[2])),
    "generate" when args.Length == 3 => Run(() => Generate(args[1], long.Parse(args[2]))),
    "hash" when args.Length == 2 => Run(() => Hash(args[1])),
    "compare" when args.Length == 3 => Run(() => Compare(args[1], args[2])),
    "tamper" when args.Length >= 2 => Run(() => Tamper(args[1], args.Length > 2 ? long.Parse(args[2]) : -1)),
    "hash-password" => Run(HashPassword),
    "selftest" => Run(() => SelfTest(args.Length > 1 ? long.Parse(args[1]) : 100)),
    "demo" => Run(() => DemoRunner.Run(args.Length > 1 ? args[1] : "all")),
    _ => Usage(),
};

static int Run(Action action)
{
    try
    {
        action();
        return 0;
    }
    catch (CryptographicException ex)
    {
        Console.ForegroundColor = ConsoleColor.Red;
        Console.WriteLine($"REJECTED: {ex.GetType().Name}: {ex.Message}");
        Console.ResetColor();
        return 2;
    }
    catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or ArgumentException or FormatException)
    {
        Console.WriteLine($"Error: {ex.Message}");
        return 1;
    }
}

static int Usage()
{
    Console.WriteLine("""
        SecureFileVault - AES-256-GCM file vault (PBKDF2-SHA256 key derivation)

          encrypt  <input> <output.vault>   encrypt a file (prompts for a password)
          decrypt  <input.vault> <output>   decrypt + verify (fails on any tampering)
          generate <path> <sizeMB>          write a file of random bytes, streamed
          hash     <path>                   SHA-256 and SHA-512 of a file
          compare  <a> <b>                  constant-time SHA-256 comparison of two files
          tamper   <path> [offset]          flip one byte in place (default: middle of file)
          hash-password                     print a PBKDF2 hash for SecureLoginApi seed users
          selftest [sizeMB]                 generate -> encrypt -> decrypt -> compare -> tamper (default 100)
          demo     [6.1 ... 6.13 | all]     run the per-task demos
        """);
    return 1;
}

static void Encrypt(string input, string output)
{
    var password = PasswordPrompt.Read("Password: ");
    var confirm = PasswordPrompt.Read("Confirm:  ");
    if (password != confirm)
        throw new ArgumentException("Passwords do not match.");
    if (password.Length == 0)
        throw new ArgumentException("Password cannot be empty.");

    var sw = Stopwatch.StartNew();
    GcmStreamVault.EncryptFile(input, output, password);
    Console.WriteLine($"Encrypted {Describe(input)} -> {output} in {sw.Elapsed.TotalSeconds:0.0}s");
}

static void Decrypt(string input, string output)
{
    var password = PasswordPrompt.Read("Password: ");
    var sw = Stopwatch.StartNew();
    GcmStreamVault.DecryptFile(input, output, password);
    Console.WriteLine($"Decrypted and verified {input} -> {Describe(output)} in {sw.Elapsed.TotalSeconds:0.0}s");
}

static void Generate(string path, long sizeMb)
{
    FileOperations.GenerateRandomFile(path, sizeMb * 1024 * 1024);
    Console.WriteLine($"Generated {Describe(path)}");
}

static void Hash(string path)
{
    Console.WriteLine($"SHA-256: {Convert.ToHexString(Digests.Sha256File(path))}");
    Console.WriteLine($"SHA-512: {Convert.ToHexString(Digests.Sha512File(path))}");
}

static void Compare(string a, string b)
{
    var hashA = Digests.Sha256File(a);
    var hashB = Digests.Sha256File(b);
    Console.WriteLine($"{a}: {Convert.ToHexString(hashA)}");
    Console.WriteLine($"{b}: {Convert.ToHexString(hashB)}");
    Console.WriteLine(Digests.DigestsMatch(hashA, hashB) ? "IDENTICAL (FixedTimeEquals)" : "DIFFERENT (FixedTimeEquals)");
}

static void Tamper(string path, long offset)
{
    using var stream = new FileStream(path, FileMode.Open, FileAccess.ReadWrite);
    if (offset < 0)
        offset = stream.Length / 2;
    stream.Position = offset;
    var original = stream.ReadByte();
    stream.Position = offset;
    stream.WriteByte((byte)(original ^ 0x01));
    Console.WriteLine($"Flipped one bit of byte {offset:N0} in {path} (0x{original:X2} -> 0x{original ^ 0x01:X2})");
}

static void HashPassword()
{
    var password = PasswordPrompt.Read("Password to hash: ");
    Console.WriteLine(PasswordHasher.Hash(password));
}

// End-to-end evidence run for the weekly deliverable: a 100 MB+ file
// encrypted and decrypted to a byte-identical copy without loading it into
// memory, then a single-byte tamper rejected.
static void SelfTest(long sizeMb)
{
    var dir = Path.Combine(Path.GetTempPath(), "SecureFileVault-selftest");
    Directory.CreateDirectory(dir);
    var plain = Path.Combine(dir, "plain.bin");
    var vault = Path.Combine(dir, "plain.bin.vault");
    var restored = Path.Combine(dir, "restored.bin");
    var password = Convert.ToBase64String(RandomNumberGenerator.GetBytes(18)); // throwaway for this run

    try
    {
        Step($"1. Generate {sizeMb} MB of random data", () => FileOperations.GenerateRandomFile(plain, sizeMb * 1024 * 1024));
        Step("2. Encrypt (PBKDF2 600k -> AES-256-GCM, 64 KB chunks)", () => GcmStreamVault.EncryptFile(plain, vault, password));
        Step("3. Decrypt + verify every chunk tag", () => GcmStreamVault.DecryptFile(vault, restored, password));
        Console.WriteLine($"   original : {Describe(plain)}");
        Console.WriteLine($"   vault    : {Describe(vault)}");
        Console.WriteLine($"   restored : {Describe(restored)}");

        var same = Digests.DigestsMatch(Digests.Sha256File(plain), Digests.Sha256File(restored));
        Console.WriteLine($"4. SHA-256(original) == SHA-256(restored): {(same ? "YES - byte-identical" : "NO")}");

        var process = Process.GetCurrentProcess();
        process.Refresh();
        Console.WriteLine($"   peak working set: {process.PeakWorkingSet64 / (1024 * 1024)} MB for a {sizeMb} MB file (never loaded whole)");

        Console.WriteLine("5. Flip ONE bit in the middle of the vault file and decrypt again:");
        Tamper(vault, -1);
        try
        {
            GcmStreamVault.DecryptFile(vault, restored + ".tampered", password);
            Console.WriteLine("   !! tampered file decrypted - this should never happen");
        }
        catch (CryptographicException ex)
        {
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine($"   REJECTED as expected: {ex.GetType().Name}");
            Console.ResetColor();
            Console.WriteLine($"   partial output left behind: {File.Exists(restored + ".tampered") || File.Exists(restored + ".tampered.partial")}");
        }
    }
    finally
    {
        foreach (var file in Directory.GetFiles(dir))
            File.Delete(file);
    }
}

static void Step(string label, Action action)
{
    Console.Write($"{label} ... ");
    var sw = Stopwatch.StartNew();
    action();
    Console.WriteLine($"done in {sw.Elapsed.TotalSeconds:0.0}s");
}

static string Describe(string path) => $"{path} ({new FileInfo(path).Length:N0} bytes)";
