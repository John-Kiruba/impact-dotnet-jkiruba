using SecureFileVault.Core.Passwords;
using SecureLoginApi.Dtos;

namespace SecureLoginApi.Services;

public interface IAuthService
{
    // Null means "invalid username or password". The caller can't tell
    // which, on purpose.
    LoginResponse? Login(string username, string password);
}

// Authentication: checks WHO you are by verifying the password against
// the stored PBKDF2 hash (reused from SecureFileVault.Core), then issues a
// token carrying your role. Authorization happens later, per request, in
// [Authorize(Roles = ...)].
public class AuthService : IAuthService
{
    // Verified when the username doesn't exist, so a missing user costs the
    // same PBKDF2 time as a wrong password. Otherwise the response time
    // would reveal which usernames exist (user enumeration).
    private static readonly Lazy<string> DummyHash = new(() => PasswordHasher.Hash(Guid.NewGuid().ToString()));

    private readonly IUserStore _users;
    private readonly ITokenService _tokens;

    public AuthService(IUserStore users, ITokenService tokens)
    {
        _users = users;
        _tokens = tokens;
    }

    public LoginResponse? Login(string username, string password)
    {
        var user = _users.FindByUsername(username);
        if (user is null)
        {
            PasswordHasher.Verify(password, DummyHash.Value);
            return null;
        }

        return PasswordHasher.Verify(password, user.PasswordHash) ? _tokens.Issue(user) : null;
    }
}
