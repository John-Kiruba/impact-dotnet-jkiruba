using SecureLoginApi.Dtos;
using SecureLoginApi.Models;

namespace SecureLoginApi.Services;

public interface ITokenService
{
    LoginResponse Issue(User user);
}
