using System.Security.Cryptography;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;
using SecureLoginApi.Models;
using SecureLoginApi.Services;

namespace Week06.Tests.Api;

public class JwtTokenServiceTests
{
    private sealed class FixedClock(DateTimeOffset now) : TimeProvider
    {
        public override DateTimeOffset GetUtcNow() => now;
    }

    private static readonly SymmetricSecurityKey Key = new(RandomNumberGenerator.GetBytes(32));

    private static JwtTokenService Create(DateTimeOffset now) =>
        new(Options.Create(new JwtOptions { Issuer = "iss", Audience = "aud", ExpiryMinutes = 30, Key = Key }), new FixedClock(now));

    private static TokenValidationParameters Validation(SecurityKey key) => new()
    {
        ValidIssuer = "iss",
        ValidAudience = "aud",
        IssuerSigningKey = key,
        ClockSkew = TimeSpan.Zero,
    };

    [Fact]
    public async Task IssuedToken_ValidatesAndCarriesTheRoleClaim()
    {
        var response = Create(DateTimeOffset.UtcNow).Issue(new User { Username = "asha", Role = Roles.Student });

        var result = await new JsonWebTokenHandler().ValidateTokenAsync(response.Token, Validation(Key));

        Assert.True(result.IsValid);
        Assert.Equal(Roles.Student, result.Claims[AuthClaims.Role]);
        Assert.Equal("asha", result.Claims[AuthClaims.Name]);
        Assert.Equal(Roles.Student, response.Role);
    }

    [Fact]
    public void Expiry_ComesFromTheClockPlusConfiguredMinutes()
    {
        var now = new DateTimeOffset(2026, 11, 30, 10, 0, 0, TimeSpan.Zero);

        var response = Create(now).Issue(new User { Username = "asha", Role = Roles.Student });

        Assert.Equal(now.UtcDateTime.AddMinutes(30), response.ExpiresAtUtc);
    }

    [Fact]
    public async Task TokenSignedWithAnotherKey_FailsValidation()
    {
        var response = Create(DateTimeOffset.UtcNow).Issue(new User { Username = "asha", Role = Roles.Student });
        var otherKey = new SymmetricSecurityKey(RandomNumberGenerator.GetBytes(32));

        var result = await new JsonWebTokenHandler().ValidateTokenAsync(response.Token, Validation(otherKey));

        Assert.False(result.IsValid);
    }
}
