using SecureLoginApi.Models;

namespace SecureLoginApi.Services;

public interface IUserStore
{
    User? FindByUsername(string username);
}
