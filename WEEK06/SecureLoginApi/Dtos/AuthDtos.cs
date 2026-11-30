using System.ComponentModel.DataAnnotations;

namespace SecureLoginApi.Dtos;

public class LoginRequest
{
    [Required]
    public string Username { get; set; } = string.Empty;

    [Required]
    public string Password { get; set; } = string.Empty;
}

public class LoginResponse
{
    public string Token { get; set; } = string.Empty;
    public DateTime ExpiresAtUtc { get; set; }
    public string Role { get; set; } = string.Empty;
}

public class ScoreUpdateDto
{
    [Range(0, 100)]
    public int Score { get; set; }
}
