using System.Security.Claims;
using Microsoft.AspNetCore.Http;

namespace ReactAdmin.Modules.Auth.Infrastructure;

public static class AuthHttpExtensions
{
    public const string RefreshTokenCookieName = "refresh_token";

    public static void SetRefreshTokenCookie(this IResponseCookies cookies, string refreshToken, DateTime expiresAt, bool isDevelopment = false)
    {
        cookies.Append(RefreshTokenCookieName, refreshToken, new CookieOptions
        {
            HttpOnly = true,
            Secure = !isDevelopment,
            SameSite = SameSiteMode.Strict,
            Expires = expiresAt,
            Path = "/api/auth"
        });
    }

    public static void DeleteRefreshTokenCookie(this IResponseCookies cookies)
    {
        cookies.Delete(RefreshTokenCookieName, new CookieOptions { Path = "/api/auth" });
    }

    public static string? GetRefreshTokenFromCookie(this HttpRequest request) =>
        request.Cookies.TryGetValue(RefreshTokenCookieName, out var token) ? token : null;

    public static Guid? GetUserId(this ClaimsPrincipal user)
    {
        var sub = user.FindFirstValue(ClaimTypes.NameIdentifier) ??
                  user.FindFirstValue("sub");

        return Guid.TryParse(sub, out var userId) ? userId : null;
    }

    public static IReadOnlyList<string> GetPermissions(this ClaimsPrincipal user) =>
        user.FindAll("permission").Select(c => c.Value).Distinct(StringComparer.OrdinalIgnoreCase).ToList();
}
