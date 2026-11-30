using System.Security.Cryptography;
using SecureFileVault.Core.Crypto;

namespace Week06.Tests.Core;

public class AesCbcCipherTests
{
    [Fact]
    public void RoundTrip_RecoversPlaintext()
    {
        var key = AesCbcCipher.GenerateKey();

        Assert.Equal(32, key.Length);
        Assert.Equal("exam answers", AesCbcCipher.Decrypt(AesCbcCipher.Encrypt("exam answers", key), key));
    }

    [Fact]
    public void SamePlaintextTwice_GivesDifferentCiphertext_BothDecrypt()
    {
        var key = AesCbcCipher.GenerateKey();

        var a = AesCbcCipher.Encrypt("same", key);
        var b = AesCbcCipher.Encrypt("same", key);

        Assert.NotEqual(a[..16], b[..16]); // fresh IV
        Assert.NotEqual(a, b);
        Assert.Equal("same", AesCbcCipher.Decrypt(a, key));
        Assert.Equal("same", AesCbcCipher.Decrypt(b, key));
    }

    [Fact]
    public void Output_StartsWithTheIvInTheClear()
    {
        var key = AesCbcCipher.GenerateKey();
        var iv = RandomNumberGenerator.GetBytes(16);

        var blob = AesCbcCipher.Encrypt("x", key, iv);

        Assert.Equal(iv, blob[..16]);
        Assert.Equal(32, blob.Length); // IV + one padded block
    }

    [Fact]
    public void WrongKey_NeverYieldsThePlaintext()
    {
        // The integrity gap in one test: across many wrong keys, CBC
        // usually throws (bad padding) but sometimes "succeeds" with
        // garbage. It NEVER reliably signals tampering.
        var key = AesCbcCipher.GenerateKey();
        var blob = AesCbcCipher.Encrypt("secret", key);
        int threw = 0, garbage = 0;

        for (var i = 0; i < 300; i++)
        {
            try
            {
                Assert.NotEqual("secret", AesCbcCipher.Decrypt(blob, AesCbcCipher.GenerateKey()));
                garbage++;
            }
            catch (CryptographicException)
            {
                threw++;
            }
        }

        Assert.True(threw > 0);
        Assert.Equal(300, threw + garbage);
    }

    [Fact]
    public void InvalidKeyOrIvLength_Throws()
    {
        Assert.Throws<ArgumentException>(() => AesCbcCipher.Encrypt("x", new byte[16]));
        Assert.Throws<ArgumentException>(() => AesCbcCipher.Encrypt("x", new byte[32], new byte[8]));
        Assert.Throws<ArgumentException>(() => AesCbcCipher.Decrypt(new byte[32], new byte[10]));
    }

    [Fact]
    public void Decrypt_TooShortInput_Throws()
    {
        Assert.Throws<CryptographicException>(() => AesCbcCipher.Decrypt(new byte[5], AesCbcCipher.GenerateKey()));
    }
}
