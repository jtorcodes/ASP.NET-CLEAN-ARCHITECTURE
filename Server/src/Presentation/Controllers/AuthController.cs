using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Server.Application.Features.Auth.Commands.Login;
using Server.Application.Features.Auth.Commands.Logout;
using Server.Application.Features.Auth.Commands.RefreshSession;
using Server.Application.Features.Auth.Commands.Register;
using Server.Application.Interfaces;
using Server.Presentation.Extensions;

namespace Server.Presentation.Controllers;

[Route("api/[controller]")]
[ApiController]
public class AuthController : ControllerBase
{
    private const string RefreshTokenCookieName = "server.refresh";
    private const string DeviceIdCookieName = "server.device";
    private readonly IRequestDispatcher _dispatcher;

    public AuthController(IRequestDispatcher dispatcher)
    {
        _dispatcher = dispatcher;
    }

    [AllowAnonymous]
    [HttpPost("register")]
    public async Task<IActionResult> Register(RegisterCommand request, CancellationToken token)
    {
        var deviceId = EnsureDeviceIdCookie();
        var requestWithDevice = request with
        {
            DeviceId = deviceId,
            DeviceName = GetDeviceName(),
            UserAgent = GetUserAgent(),
            IpAddress = GetIpAddress()
        };

        var result = await _dispatcher.Dispatch(requestWithDevice, token);
        if (result.IsSuccess && result.Value is not null)
        {
            AppendDeviceIdCookie(deviceId);
            AppendRefreshTokenCookie(result.Value.RefreshToken, result.Value.RefreshTokenExpiresAt);
        }

        return result.ToActionResult();
    }

    [AllowAnonymous]
    [HttpPost("login")]
    public async Task<IActionResult> Login(LoginCommand request, CancellationToken token)
    {
        var deviceId = EnsureDeviceIdCookie();
        var requestWithDevice = request with
        {
            DeviceId = deviceId,
            DeviceName = GetDeviceName(),
            UserAgent = GetUserAgent(),
            IpAddress = GetIpAddress()
        };

        var result = await _dispatcher.Dispatch(requestWithDevice, token);
        if (result.IsSuccess && result.Value is not null)
        {
            AppendDeviceIdCookie(deviceId);
            AppendRefreshTokenCookie(result.Value.RefreshToken, result.Value.RefreshTokenExpiresAt);
        }

        return result.ToActionResult();
    }

    [AllowAnonymous]
    [HttpPost("refresh")]
    public async Task<IActionResult> Refresh(CancellationToken token)
    {
        var refreshToken = Request.Cookies[RefreshTokenCookieName];
        var deviceId = Request.Cookies[DeviceIdCookieName];
        if (string.IsNullOrWhiteSpace(refreshToken) || string.IsNullOrWhiteSpace(deviceId))
        {
            return Unauthorized();
        }

        var result = await _dispatcher.Dispatch(new RefreshSessionCommand(refreshToken, deviceId), token);
        if (result.IsSuccess && result.Value is not null)
        {
            AppendDeviceIdCookie(deviceId);
            AppendRefreshTokenCookie(result.Value.RefreshToken, result.Value.RefreshTokenExpiresAt);
        }

        return result.ToActionResult();
    }

    [AllowAnonymous]
    [HttpPost("logout")]
    public async Task<IActionResult> Logout(CancellationToken token)
    {
        var refreshToken = Request.Cookies[RefreshTokenCookieName];
        var deviceId = Request.Cookies[DeviceIdCookieName];
        if (!string.IsNullOrWhiteSpace(refreshToken) && !string.IsNullOrWhiteSpace(deviceId))
        {
            await _dispatcher.Dispatch(new LogoutCommand(refreshToken, deviceId), token);
        }

        ClearRefreshTokenCookie();
        return Ok();
    }

    private string EnsureDeviceIdCookie()
    {
        var deviceId = Request.Cookies[DeviceIdCookieName];
        if (!string.IsNullOrWhiteSpace(deviceId))
        {
            return deviceId;
        }

        deviceId = Guid.NewGuid().ToString("N");
        AppendDeviceIdCookie(deviceId);
        return deviceId;
    }

    private void AppendDeviceIdCookie(string deviceId)
    {
        Response.Cookies.Append(DeviceIdCookieName, deviceId, new CookieOptions
        {
            HttpOnly = true,
            Secure = Request.IsHttps,
            SameSite = SameSiteMode.Lax,
            Expires = DateTimeOffset.UtcNow.AddDays(365).UtcDateTime,
            IsEssential = true,
            Path = "/api/auth"
        });
    }

    private void AppendRefreshTokenCookie(string refreshToken, DateTimeOffset expiresAt)
    {
        Response.Cookies.Append(RefreshTokenCookieName, refreshToken, new CookieOptions
        {
            HttpOnly = true,
            Secure = Request.IsHttps,
            SameSite = SameSiteMode.Lax,
            Expires = expiresAt.UtcDateTime,
            IsEssential = true,
            Path = "/api/auth"
        });
    }

    private string? GetDeviceName()
        => Request.Headers["X-Device-Name"].ToString();

    private string? GetUserAgent()
        => Request.Headers["User-Agent"].ToString();

    private string? GetIpAddress()
        => HttpContext.Connection.RemoteIpAddress?.ToString();

    private void ClearRefreshTokenCookie()
    {
        Response.Cookies.Delete(RefreshTokenCookieName, new CookieOptions
        {
            HttpOnly = true,
            Secure = Request.IsHttps,
            SameSite = SameSiteMode.Lax,
            Path = "/api/auth"
        });
    }
}