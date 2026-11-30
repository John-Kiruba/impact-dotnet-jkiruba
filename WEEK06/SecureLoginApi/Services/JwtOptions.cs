using Microsoft.IdentityModel.Tokens;

namespace SecureLoginApi.Services;

public class JwtOptions
{
    public const string SectionName = "Jwt";

    public string Issuer { get; set; } = "SecureLoginApi";
    public string Audience { get; set; } = "SecureLoginApi";
    public int ExpiryMinutes { get; set; } = 30;

    // Base64, at least 32 bytes (HMAC-SHA256). Never committed: supply it
    // via user-secrets or an environment variable (Jwt__SigningKey). If it's
    // missing, Program.cs generates a random key per process, which simply
    // means tokens stop working after a restart.
    public string? SigningKey { get; set; }

    // Resolved once at startup and shared by token issuing and validation.
    public SymmetricSecurityKey Key { get; set; } = null!;
}
