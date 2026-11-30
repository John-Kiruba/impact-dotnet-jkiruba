using System.Security.Cryptography;
using SecureFileVault.Core.Crypto;

namespace Week06.Tests.Core;

public class RsaOaepDemoTests
{
    [Fact]
    public void ShortMessage_RoundTrips_PublicEncryptPrivateDecrypt()
    {
        using var rsa = new RsaOaepDemo();

        var cipher = rsa.EncryptWithPublicKey("short secret");

        Assert.Equal(2048, rsa.KeySizeBits);
        Assert.Equal(256, cipher.Length);
        Assert.Equal("short secret", rsa.DecryptWithPrivateKey(cipher));
    }

    [Fact]
    public void MessageOverTheOaepLimit_IsRejected()
    {
        using var rsa = new RsaOaepDemo();

        Assert.Equal(190, rsa.MaxPlaintextBytes);
        rsa.EncryptWithPublicKey(new string('x', 190)); // exactly at the limit is fine
        Assert.ThrowsAny<CryptographicException>(() => rsa.EncryptWithPublicKey(new string('x', 191)));
    }
}
