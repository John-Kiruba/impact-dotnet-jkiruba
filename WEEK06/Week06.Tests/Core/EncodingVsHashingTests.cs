using SecureFileVault.Core.Fundamentals;

namespace Week06.Tests.Core;

public class EncodingVsHashingTests
{
    [Fact]
    public void Base64_RoundTrips_WithoutAnyKey()
    {
        const string text = "Hello, Week 6! ✓";

        Assert.Equal(text, EncodingVsHashing.FromBase64(EncodingVsHashing.ToBase64(text)));
    }

    [Theory]
    [InlineData("")]
    [InlineData("a")]
    [InlineData("a much, much longer input string than the other two")]
    public void Sha256_IsFixedLength_RegardlessOfInput(string text)
    {
        Assert.Equal(64, EncodingVsHashing.Sha256Hex(text).Length);
    }

    [Fact]
    public void Sha256_IsDeterministic_AndSensitiveToEveryChange()
    {
        Assert.Equal(EncodingVsHashing.Sha256Hex("abc"), EncodingVsHashing.Sha256Hex("abc"));
        Assert.NotEqual(EncodingVsHashing.Sha256Hex("abc"), EncodingVsHashing.Sha256Hex("abd"));
        // Known-answer test (FIPS 180-2 "abc" vector).
        Assert.Equal("BA7816BF8F01CFEA414140DE5DAE2223B00361A396177A9CB410FF61F20015AD", EncodingVsHashing.Sha256Hex("abc"));
    }
}
