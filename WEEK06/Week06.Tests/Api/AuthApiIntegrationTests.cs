using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using SecureFileVault.Core.Passwords;
using SecureLoginApi.Dtos;
using SecureLoginApi.Models;
using SecureLoginApi.Services;
using static Week06.Tests.TestConstants;

namespace Week06.Tests.Api;

// Spins the real API up in memory (real JWT middleware, real
// [Authorize(Roles)]), with test users swapped in.
public class SecureApiFactory : WebApplicationFactory<Program>
{
    public const string TeacherPassword = "teacher-test-pass";
    public const string StudentPassword = "student-test-pass";

    protected override void ConfigureWebHost(Microsoft.AspNetCore.Hosting.IWebHostBuilder builder)
    {
        builder.ConfigureTestServices(services =>
        {
            services.AddSingleton<IUserStore>(new InMemoryUserStore(new[]
            {
                new User { Username = "meera", Role = Roles.Teacher, PasswordHash = PasswordHasher.Hash(TeacherPassword, FastIterations) },
                new User { Username = "asha", Role = Roles.Student, PasswordHash = PasswordHasher.Hash(StudentPassword, FastIterations) },
            }));
        });
    }
}

public class AuthApiIntegrationTests : IClassFixture<SecureApiFactory>
{
    private readonly SecureApiFactory _factory;
    private readonly HttpClient _client;

    public AuthApiIntegrationTests(SecureApiFactory factory)
    {
        _factory = factory;
        _client = factory.CreateClient();
    }

    private async Task<string> LoginAsync(string username, string password)
    {
        var response = await _client.PostAsJsonAsync("/api/auth/login", new { username, password });
        response.EnsureSuccessStatusCode();
        return (await response.Content.ReadFromJsonAsync<LoginResponse>())!.Token;
    }

    private HttpRequestMessage Request(HttpMethod method, string url, string? token, object? body = null)
    {
        var request = new HttpRequestMessage(method, url);
        if (token is not null)
            request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
        if (body is not null)
            request.Content = JsonContent.Create(body);
        return request;
    }

    [Fact]
    public async Task Login_RightPassword_Returns200WithTokenAndRole()
    {
        var response = await _client.PostAsJsonAsync("/api/auth/login",
            new { username = "meera", password = SecureApiFactory.TeacherPassword });
        var body = await response.Content.ReadFromJsonAsync<LoginResponse>();

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal(Roles.Teacher, body!.Role);
        Assert.Equal(3, body.Token.Split('.').Length); // header.payload.signature
    }

    [Theory]
    [InlineData("meera", "wrong-password")]
    [InlineData("nobody", SecureApiFactory.TeacherPassword)]
    public async Task Login_BadCredentials_Returns401(string username, string password)
    {
        var response = await _client.PostAsJsonAsync("/api/auth/login", new { username, password });

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task Login_MissingFields_Returns400()
    {
        var response = await _client.PostAsJsonAsync("/api/auth/login", new { username = "meera" });

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task NoToken_Returns401()
    {
        Assert.Equal(HttpStatusCode.Unauthorized, (await _client.GetAsync("/api/students")).StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized,
            (await _client.SendAsync(Request(HttpMethod.Put, "/api/students/1/score", null, new { score = 90 }))).StatusCode);
    }

    [Fact]
    public async Task StudentToken_CanRead_Gets200()
    {
        var token = await LoginAsync("asha", SecureApiFactory.StudentPassword);

        var response = await _client.SendAsync(Request(HttpMethod.Get, "/api/students", token));

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    // The core 6.15 proof: same endpoint, same valid-token mechanism,
    // different role -> 403 vs 200, decided by the server.
    [Fact]
    public async Task StudentToken_OnTeacherOnlyWrite_Gets403()
    {
        var token = await LoginAsync("asha", SecureApiFactory.StudentPassword);

        var response = await _client.SendAsync(Request(HttpMethod.Put, "/api/students/1/score", token, new { score = 100 }));

        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
    }

    [Fact]
    public async Task TeacherToken_OnTeacherOnlyWrite_Gets200()
    {
        var token = await LoginAsync("meera", SecureApiFactory.TeacherPassword);

        var response = await _client.SendAsync(Request(HttpMethod.Put, "/api/students/2/score", token, new { score = 95 }));
        var record = await response.Content.ReadFromJsonAsync<StudentRecord>();

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal(95, record!.Score);
    }

    [Fact]
    public async Task TeacherToken_MissingStudentOrBadScore_Gets404Or400()
    {
        var token = await LoginAsync("meera", SecureApiFactory.TeacherPassword);

        Assert.Equal(HttpStatusCode.NotFound,
            (await _client.SendAsync(Request(HttpMethod.Put, "/api/students/999/score", token, new { score = 50 }))).StatusCode);
        Assert.Equal(HttpStatusCode.BadRequest,
            (await _client.SendAsync(Request(HttpMethod.Put, "/api/students/1/score", token, new { score = 150 }))).StatusCode);
    }

    [Fact]
    public async Task StudentEditingTheirOwnRoleClaim_Gets401()
    {
        // Rewrite the payload to say "Teacher" but keep the old signature.
        var token = await LoginAsync("asha", SecureApiFactory.StudentPassword);
        var parts = token.Split('.');
        var payload = Encoding.UTF8.GetString(Base64UrlDecode(parts[1])).Replace(Roles.Student, Roles.Teacher);
        var forged = $"{parts[0]}.{Base64UrlEncode(Encoding.UTF8.GetBytes(payload))}.{parts[2]}";

        var response = await _client.SendAsync(Request(HttpMethod.Put, "/api/students/1/score", forged, new { score = 100 }));

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task ExpiredToken_Gets401()
    {
        // Issue a token with the app's own key but a clock 2 hours in the past.
        var options = _factory.Services.GetRequiredService<IOptions<JwtOptions>>();
        var pastClock = new PastClock(DateTimeOffset.UtcNow.AddHours(-2));
        var expired = new JwtTokenService(options, pastClock).Issue(new User { Username = "meera", Role = Roles.Teacher });

        var response = await _client.SendAsync(Request(HttpMethod.Get, "/api/students", expired.Token));

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task Me_ReturnsIdentityFromTheToken()
    {
        var token = await LoginAsync("asha", SecureApiFactory.StudentPassword);

        var body = await (await _client.SendAsync(Request(HttpMethod.Get, "/api/auth/me", token))).Content.ReadAsStringAsync();

        Assert.Contains("\"username\":\"asha\"", body);
        Assert.Contains("\"role\":\"Student\"", body);
    }

    private sealed class PastClock(DateTimeOffset now) : TimeProvider
    {
        public override DateTimeOffset GetUtcNow() => now;
    }

    private static byte[] Base64UrlDecode(string s)
    {
        s = s.Replace('-', '+').Replace('_', '/');
        return Convert.FromBase64String(s.PadRight(s.Length + (4 - s.Length % 4) % 4, '='));
    }

    private static string Base64UrlEncode(byte[] bytes) =>
        Convert.ToBase64String(bytes).TrimEnd('=').Replace('+', '-').Replace('/', '_');
}
