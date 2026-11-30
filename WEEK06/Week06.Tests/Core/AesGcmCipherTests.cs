using System.Security.Cryptography;
using System.Text;
using SecureFileVault.Core.Crypto;
using static Week06.Tests.TestConstants;

namespace Week06.Tests.Core;

public class AesGcmCipherTests
{
    private const string Password = "vault password";

    private static byte[] Seal(string text) =>
        AesGcmCipher.Encrypt(Password, Encoding.UTF8.GetBytes(text), FastIterations);

    [Theory]
    [InlineData("")]
    [InlineData("GCM protects this")]
    public void RoundTrip_SucceedsAndTagVerifies(string text)
    {
        var blob = Seal(text);

        Assert.Equal(AesGcmCipher.HeaderSizeBytes + Encoding.UTF8.GetByteCount(text), blob.Length);
        Assert.Equal(text, Encoding.UTF8.GetString(AesGcmCipher.Decrypt(Password, blob, FastIterations)));
    }

    [Fact]
    public void SamePlaintextTwice_FreshSaltAndNonce_DifferentOutput()
    {
        var a = Seal("same");
        var b = Seal("same");

        Assert.NotEqual(a[..16], b[..16]);   // salt
        Assert.NotEqual(a[16..28], b[16..28]); // nonce
        Assert.NotEqual(a, b);
    }

    // Task 6.9: one flipped bit ANYWHERE - salt, nonce, tag or ciphertext -
    // is rejected with an exception, never garbage.
    [Theory]
    [InlineData(0)]   // salt
    [InlineData(20)]  // nonce
    [InlineData(30)]  // tag
    [InlineData(44)]  // first ciphertext byte
    [InlineData(-1)]  // last ciphertext byte
    public void SingleByteTamper_IsRejected(int offset)
    {
        var blob = Seal("do not touch");
        blob[offset < 0 ? blob.Length - 1 : offset] ^= 0x01;

        Assert.ThrowsAny<CryptographicException>(() => AesGcmCipher.Decrypt(Password, blob, FastIterations));
    }

    [Fact]
    public void CiphertextTamper_ThrowsTagMismatchSpecifically()
    {
        var blob = Seal("do not touch");
        blob[^1] ^= 0x80;

        Assert.Throws<AuthenticationTagMismatchException>(() => AesGcmCipher.Decrypt(Password, blob, FastIterations));
    }

    [Fact]
    public void WrongPassword_IsRejected()
    {
        var blob = Seal("secret");

        Assert.Throws<AuthenticationTagMismatchException>(() => AesGcmCipher.Decrypt("wrong", blob, FastIterations));
    }

    [Fact]
    public void TooShortInput_IsRejected()
    {
        Assert.Throws<CryptographicException>(() => AesGcmCipher.Decrypt(Password, new byte[10], FastIterations));
    }
}
