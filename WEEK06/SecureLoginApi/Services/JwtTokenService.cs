using System.Security.Claims;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;
using SecureLoginApi.Dtos;
using SecureLoginApi.Models;

namespace SecureLoginApi.Services;

// Issues a minimal HMAC-SHA256 signed JWT: who you are (sub/name) and what
// you're allowed to do (role). The signature is what stops a Student from
// editing their own token to say "Teacher": any change breaks it, and the
// server rejects it with 401.
public class JwtTokenService : ITokenService
{
    private readonly JwtOptions _options;
    private readonly TimeProvider _clock;

    public JwtTokenService(IOptions<JwtOptions> options, TimeProvider clock)
    {
        _options = options.Value;
        _clock = clock;
    }

    public LoginResponse Issue(User user)
    {
        var now = _clock.GetUtcNow().UtcDateTime;
        var expires = now.AddMinutes(_options.ExpiryMinutes);

        var descriptor = new SecurityTokenDescriptor
        {
            Issuer = _options.Issuer,
            Audience = _options.Audience,
            IssuedAt = now,
            NotBefore = now,
            Expires = expires,
            Subject = new ClaimsIdentity(new[]
            {
                new Claim(JwtRegisteredClaimNames.Sub, user.Username),
                new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString("N")),
                new Claim(AuthClaims.Role, user.Role),
            }),
            SigningCredentials = new SigningCredentials(_options.Key, SecurityAlgorithms.HmacSha256),
        };

        return new LoginResponse
        {
            Token = new JsonWebTokenHandler().CreateToken(descriptor),
            ExpiresAtUtc = expires,
            Role = user.Role,
        };
    }
}

public static class AuthClaims
{
    // Short JWT claim names, kept as-is (MapInboundClaims = false) so the
    // role check reads exactly the claim we issued.
    public const string Role = "role";
    public const string Name = JwtRegisteredClaimNames.Sub;
}
