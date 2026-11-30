using SecureLoginApi.Models;

namespace SecureLoginApi.Services;

// In-memory users (no database this week). Seeded from the "SeedUsers"
// configuration section, which holds PBKDF2 HASHES only - generate one with
// `dotnet run --project SecureFileVault -- hash-password`.
public class InMemoryUserStore : IUserStore
{
    private readonly Dictionary<string, User> _users;

    public InMemoryUserStore(IEnumerable<User> users)
    {
        _users = users.ToDictionary(u => u.Username, StringComparer.OrdinalIgnoreCase);
    }

    public User? FindByUsername(string username) => _users.GetValueOrDefault(username);
}
