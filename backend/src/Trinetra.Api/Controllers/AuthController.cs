using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Trinetra.Application.Common;
using Trinetra.Domain;

namespace Trinetra.Api.Controllers;

[ApiController]
[Route("api/v1/auth")]
public sealed class AuthController : ControllerBase
{
    private readonly IJwtTokenService jwtTokenService;

    public AuthController(IJwtTokenService jwtTokenService)
    {
        this.jwtTokenService = jwtTokenService;
    }

    [HttpPost("login")]
    public IActionResult Login([FromBody] LoginRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Email) || string.IsNullOrWhiteSpace(request.Password))
        {
            return Unauthorized();
        }

        var user = new User
        {
            Email = request.Email.Trim().ToLowerInvariant(),
            FullName = request.Email.Split('@')[0]
        };

        var roles = new[] { "Admin" };
        var permissions = new[] { "cms.manage", "leads.manage", "analytics.view", "portal.manage", "integrations.manage" };

        return Ok(new
        {
            accessToken = jwtTokenService.CreateAccessToken(user, roles, permissions),
            refreshToken = Convert.ToBase64String(Guid.NewGuid().ToByteArray()),
            user = new { user.Email, roles, permissions }
        });
    }

    [HttpPost("refresh")]
    public IActionResult Refresh([FromBody] RefreshRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.RefreshToken))
        {
            return Unauthorized();
        }

        var user = new User { Email = "refresh@trinetrasolutions.com", FullName = "TRINETRA User" };
        return Ok(new
        {
            accessToken = jwtTokenService.CreateAccessToken(user, new[] { "Admin" }, new[] { "analytics.view" }),
            refreshToken = Convert.ToBase64String(Guid.NewGuid().ToByteArray())
        });
    }

    [Authorize]
    [HttpPost("logout")]
    public IActionResult Logout()
    {
        return NoContent();
    }

    [Authorize]
    [HttpGet("me")]
    public IActionResult Me()
    {
        return Ok(new { user = User.Identity?.Name, claims = User.Claims.Select(x => new { x.Type, x.Value }) });
    }
}

public sealed record LoginRequest(string Email, string Password);
public sealed record RefreshRequest(string RefreshToken);
