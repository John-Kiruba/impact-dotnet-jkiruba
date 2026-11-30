using SecureFileVault.Core.Passwords;
using static Week06.Tests.TestConstants;

namespace Week06.Tests.Core;

public class PasswordHasherTests
{
    private static readonly string Stored = PasswordHasher.Hash("right password", FastIterations);

    [Fact]
    public void Verify_AcceptsTheRightPassword()
    {
        Assert.True(PasswordHasher.Verify("right password", Stored));
    }

    [Theory]
    [InlineData("wrong password")]
    [InlineData("Right password")]
    [InlineData("right password ")]
    [InlineData("")]
    public void Verify_RejectsAnyOtherPassword(string attempt)
    {
        Assert.False(PasswordHasher.Verify(attempt, Stored));
    }

    [Fact]
    public void Hash_NeverContainsThePassword_AndIsSaltedPerCall()
    {
        var again = PasswordHasher.Hash("right password", FastIterations);

        Assert.DoesNotContain("right password", Stored);
        Assert.StartsWith("PBKDF2-SHA256$100000$", Stored);
        Assert.NotEqual(Stored, again);
        Assert.True(PasswordHasher.Verify("right password", again));
    }

    [Fact]
    public void Hash_UsesTheProductionIterationCountByDefault()
    {
        Assert.StartsWith("PBKDF2-SHA256$600000$", PasswordHasher.Hash("x"));
    }

    [Theory]
    [InlineData("")]
    [InlineData("not-a-hash")]
    [InlineData("MD5$100000$AAAAAAAAAAAAAAAAAAAAAA==$AAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAA=")]
    [InlineData("PBKDF2-SHA256$abc$AAAAAAAAAAAAAAAAAAAAAA==$AAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAA=")]
    [InlineData("PBKDF2-SHA256$1000$AAAAAAAAAAAAAAAAAAAAAA==$AAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAA=")]
    [InlineData("PBKDF2-SHA256$100000$!!notbase64!!$AAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAA=")]
    [InlineData("PBKDF2-SHA256$100000$AAAA$AAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAA=")]
    [InlineData("PBKDF2-SHA256$100000$AAAAAAAAAAAAAAAAAAAAAA==$AAAA")]
    public void Verify_MalformedHash_ReturnsFalseInsteadOfThrowing(string stored)
    {
        Assert.False(PasswordHasher.Verify("anything", stored));
    }

    [Fact]
    public void Verify_NullPassword_ReturnsFalse()
    {
        Assert.False(PasswordHasher.Verify(null!, Stored));
    }
}
