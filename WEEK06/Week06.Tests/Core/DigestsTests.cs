using System.Security.Cryptography;
using System.Text;
using SecureFileVault.Core.Crypto;

namespace Week06.Tests.Core;

public class DigestsTests
{
    private static MemoryStream Data(string s) => new(Encoding.UTF8.GetBytes(s));

    [Fact]
    public void Sha256AndSha512_AreStableAndCorrectLength()
    {
        Assert.Equal(Digests.Sha256(Data("abc")), Digests.Sha256(Data("abc")));
        Assert.Equal(32, Digests.Sha256(Data("abc")).Length);
        Assert.Equal(64, Digests.Sha512(Data("abc")).Length);
        Assert.Equal(Digests.Sha512(Data("abc")), Digests.Sha512(Data("abc")));
    }

    [Fact]
    public void Hmac_ChangesWhenTheKeyChanges_ButNotForTheSameKey()
    {
        var k1 = RandomNumberGenerator.GetBytes(32);
        var k2 = RandomNumberGenerator.GetBytes(32);

        Assert.Equal(Digests.HmacSha256(k1, Data("same data")), Digests.HmacSha256(k1, Data("same data")));
        Assert.NotEqual(Digests.HmacSha256(k1, Data("same data")), Digests.HmacSha256(k2, Data("same data")));
        Assert.NotEqual(Digests.Sha256(Data("same data")), Digests.HmacSha256(k1, Data("same data")));
    }

    [Fact]
    public void FileVariants_MatchStreamVariants()
    {
        using var dir = new TempDir();
        var path = dir.File("f.txt");
        File.WriteAllText(path, "integrity matters");
        var key = RandomNumberGenerator.GetBytes(32);

        Assert.Equal(Digests.Sha256(Data("integrity matters")), Digests.Sha256File(path));
        Assert.Equal(Digests.Sha512(Data("integrity matters")), Digests.Sha512File(path));
        Assert.Equal(Digests.HmacSha256(key, Data("integrity matters")), Digests.HmacSha256File(key, path));
    }

    [Fact]
    public void DigestsMatch_ReturnsTheRightBoolean()
    {
        var a = SHA256.HashData("abc"u8);
        var b = SHA256.HashData("abc"u8);
        var c = SHA256.HashData("abd"u8);

        Assert.False(ReferenceEquals(a, b));      // == would say "different"
        Assert.True(Digests.DigestsMatch(a, b));
        Assert.False(Digests.DigestsMatch(a, c));
        Assert.False(Digests.DigestsMatch(a, a[..31])); // length mismatch
    }
}
