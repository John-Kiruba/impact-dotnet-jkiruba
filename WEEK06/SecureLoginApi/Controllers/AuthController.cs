using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SecureLoginApi.Dtos;
using SecureLoginApi.Services;

namespace SecureLoginApi.Controllers;

[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class AuthController : ControllerBase
{
    private readonly IAuthService _auth;
    private readonly ILogger<AuthController> _logger;

    public AuthController(IAuthService auth, ILogger<AuthController> logger)
    {
        _auth = auth;
        _logger = logger;
    }

    /// <summary>Verifies a username/password against the stored PBKDF2 hash and issues a JWT with a role claim.</summary>
    /// <response code="200">A bearer token. Send it as <c>Authorization: Bearer &lt;token&gt;</c>.</response>
    /// <response code="401">Invalid username or password (deliberately not saying which).</response>
    [HttpPost("login")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(LoginResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public ActionResult<LoginResponse> Login(LoginRequest request)
    {
        var response = _auth.Login(request.Username, request.Password);
        if (response is null)
        {
            _logger.LogWarning("Failed login attempt");
            return Unauthorized();
        }

        _logger.LogInformation("Issued token with role {Role}", response.Role);
        return Ok(response);
    }

    /// <summary>Echoes who the server thinks you are, read from the validated token.</summary>
    /// <response code="200">Your username and role.</response>
    /// <response code="401">No token, or an invalid or expired one.</response>
    [HttpGet("me")]
    [Authorize]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public IActionResult Me() => Ok(new
    {
        username = User.FindFirst(AuthClaims.Name)?.Value,
        role = User.FindFirst(AuthClaims.Role)?.Value,
    });
}
