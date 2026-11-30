using System.Security.Cryptography;
using SecureFileVault.Core.Crypto;
using SecureFileVault.Core.Files;

namespace Week06.Tests.Core;

public class CbcFileStreamerTests
{
    [Theory]
    [InlineData(0)]
    [InlineData(16)]
    [InlineData(1_048_579)]
    public void StreamEncryptDecrypt_IsByteIdentical(int size)
    {
        using var dir = new TempDir();
        var key = AesCbcCipher.GenerateKey();
        FileOperations.GenerateRandomFile(dir.File("p.bin"), size);

        CbcFileStreamer.EncryptFile(dir.File("p.bin"), dir.File("c.bin"), key);
        CbcFileStreamer.DecryptFile(dir.File("c.bin"), dir.File("r.bin"), key);

        // IV + plaintext padded up to the next full 16-byte block.
        Assert.Equal(16 + (size / 16 + 1) * 16, new FileInfo(dir.File("c.bin")).Length);
        Assert.True(Digests.DigestsMatch(Digests.Sha256File(dir.File("p.bin")), Digests.Sha256File(dir.File("r.bin"))));
    }

    [Fact]
    public void WrongKeyLength_Throws()
    {
        using var dir = new TempDir();
        File.WriteAllText(dir.File("p.bin"), "x");

        Assert.Throws<ArgumentException>(() => CbcFileStreamer.EncryptFile(dir.File("p.bin"), dir.File("c.bin"), new byte[16]));
    }

    [Fact]
    public void WrongKey_DoesNotReproduceThePlaintext()
    {
        using var dir = new TempDir();
        FileOperations.GenerateRandomFile(dir.File("p.bin"), 1000);
        CbcFileStreamer.EncryptFile(dir.File("p.bin"), dir.File("c.bin"), AesCbcCipher.GenerateKey());

        try
        {
            CbcFileStreamer.DecryptFile(dir.File("c.bin"), dir.File("r.bin"), AesCbcCipher.GenerateKey());
            Assert.False(Digests.DigestsMatch(Digests.Sha256File(dir.File("p.bin")), Digests.Sha256File(dir.File("r.bin"))));
        }
        catch (CryptographicException)
        {
            // Bad padding - the usual (but not guaranteed) outcome under CBC.
        }
    }
}
