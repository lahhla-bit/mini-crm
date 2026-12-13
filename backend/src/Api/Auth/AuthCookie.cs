namespace MiniCrm.Api.Auth;

public static class AuthCookie
{
    public static string Name(bool secure) => secure ? "__Host-minicrm.auth" : "minicrm.auth";

    public static CookieOptions Options(bool secure, DateTime? expiresAt = null) => new()
    {
        HttpOnly = true,
        Secure = secure,
        SameSite = SameSiteMode.Strict,
        Path = "/",
        IsEssential = true,
        Expires = expiresAt,
    };

    public static bool IsSecure(IConfiguration configuration) =>
        configuration.GetValue("Auth:SecureCookie", true);
}
