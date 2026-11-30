using Moq;
using SecureFileVault.Core.Passwords;
using SecureLoginApi.Dtos;
using SecureLoginApi.Models;
using SecureLoginApi.Services;
using static Week06.Tests.TestConstants;

namespace Week06.Tests.Api;

public class AuthServiceTests
{
    private static readonly User Teacher = new()
    {
        Username = "meera",
        Role = Roles.Teacher,
        PasswordHash = PasswordHasher.Hash("teacher-pass", FastIterations),
    };

    private static (AuthService Service, Mock<ITokenService> Tokens) Create()
    {
        var users = new Mock<IUserStore>();
        users.Setup(u => u.FindByUsername("meera")).Returns(Teacher);
        var tokens = new Mock<ITokenService>();
        tokens.Setup(t => t.Issue(Teacher)).Returns(new LoginResponse { Token = "t", Role = Roles.Teacher });
        return (new AuthService(users.Object, tokens.Object), tokens);
    }

    [Fact]
    public void RightPassword_IssuesAToken()
    {
        var (service, tokens) = Create();

        var response = service.Login("meera", "teacher-pass");

        Assert.NotNull(response);
        Assert.Equal(Roles.Teacher, response!.Role);
        tokens.Verify(t => t.Issue(Teacher), Times.Once);
    }

    [Fact]
    public void WrongPassword_IsRejected_AndNoTokenIssued()
    {
        var (service, tokens) = Create();

        Assert.Null(service.Login("meera", "wrong"));
        tokens.Verify(t => t.Issue(It.IsAny<User>()), Times.Never);
    }

    [Fact]
    public void UnknownUser_IsRejected_AndNoTokenIssued()
    {
        var (service, tokens) = Create();

        Assert.Null(service.Login("nobody", "teacher-pass"));
        tokens.Verify(t => t.Issue(It.IsAny<User>()), Times.Never);
    }

    [Fact]
    public void UserStore_LookupIsCaseInsensitive()
    {
        var store = new InMemoryUserStore(new[] { Teacher });

        Assert.Same(Teacher, store.FindByUsername("MEERA"));
        Assert.Null(store.FindByUsername("asha"));
    }
}
