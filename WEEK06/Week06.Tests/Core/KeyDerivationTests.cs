using SecureFileVault.Core.Crypto;
using static Week06.Tests.TestConstants;

namespace Week06.Tests.Core;

public class KeyDerivationTests
{
    [Fact]
    public void SamePasswordAndSalt_GiveTheSameKey()
    {
        var salt = KeyDerivation.NewSalt();

        var a = KeyDerivation.DeriveKey("correct horse", salt, FastIterations);
        var b = KeyDerivation.DeriveKey("correct horse", salt, FastIterations);

        Assert.Equal(32, a.Length);
        Assert.Equal(a, b);
    }

    [Fact]
    public void DifferentSalt_GivesADifferentKey()
    {
        var a = KeyDerivation.DeriveKey("correct horse", KeyDerivation.NewSalt(), FastIterations);
        var b = KeyDerivation.DeriveKey("correct horse", KeyDerivation.NewSalt(), FastIterations);

        Assert.NotEqual(a, b);
    }

    [Fact]
    public void DifferentPasswordOrIterations_GiveADifferentKey()
    {
        var salt = KeyDerivation.NewSalt();
        var baseline = KeyDerivation.DeriveKey("correct horse", salt, FastIterations);

        Assert.NotEqual(baseline, KeyDerivation.DeriveKey("correct horsE", salt, FastIterations));
        Assert.NotEqual(baseline, KeyDerivation.DeriveKey("correct horse", salt, FastIterations + 1));
    }

    [Fact]
    public void KnownAnswer_MatchesRfc2898()
    {
        // Same inputs through the instance API must agree with the static one.
        var salt = new byte[16];
        using var pbkdf2 = new System.Security.Cryptography.Rfc2898DeriveBytes(
            "pw", salt, FastIterations, System.Security.Cryptography.HashAlgorithmName.SHA256);

        Assert.Equal(pbkdf2.GetBytes(32), KeyDerivation.DeriveKey("pw", salt, FastIterations));
    }

    [Fact]
    public void NewSalt_Is16RandomBytes()
    {
        var a = KeyDerivation.NewSalt();

        Assert.Equal(16, a.Length);
        Assert.NotEqual(a, KeyDerivation.NewSalt());
    }

    [Theory]
    [InlineData(99_999)]
    [InlineData(0)]
    [InlineData(10_000_001)]
    public void IterationsOutsideBounds_AreRejected(int iterations)
    {
        Assert.Throws<ArgumentOutOfRangeException>(() =>
            KeyDerivation.DeriveKey("pw", KeyDerivation.NewSalt(), iterations));
    }

    [Fact]
    public void ShortOrNullSalt_IsRejected()
    {
        Assert.Throws<ArgumentException>(() => KeyDerivation.DeriveKey("pw", new byte[8], FastIterations));
        Assert.Throws<ArgumentNullException>(() => KeyDerivation.DeriveKey("pw", null!, FastIterations));
        Assert.Throws<ArgumentNullException>(() => KeyDerivation.DeriveKey(null!, KeyDerivation.NewSalt(), FastIterations));
    }
}
