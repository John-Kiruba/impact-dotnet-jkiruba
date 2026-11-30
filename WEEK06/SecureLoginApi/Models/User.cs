namespace SecureLoginApi.Models;

// A user holds a PBKDF2 hash string, never the password itself.
public class User
{
    public string Username { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;
    public string Role { get; set; } = string.Empty;
}
