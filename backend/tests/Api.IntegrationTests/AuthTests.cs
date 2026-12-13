using System.Net;
using System.Net.Http.Json;

namespace MiniCrm.Api.IntegrationTests;

public sealed class AuthTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    [Theory]
    [InlineData("/api/clients/00000000-0000-0000-0000-000000000001")]
    [InlineData("/api/dashboard")]
    [InlineData("/api/audit-entries")]
    [InlineData("/api/auth/me")]
    public async Task Rejects_anonymous_requests(string url)
    {
        var response = await factory.CreateApiClient().GetAsync(url);

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task Rejects_an_anonymous_client_search()
    {
        var response = await factory.CreateApiClient().PostAsJsonAsync("/api/clients/search", new { });

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task Login_stores_the_token_only_in_a_protected_cookie()
    {
        var response = await factory.CreateApiClient().PostAsJsonAsync(
            "/api/auth/login", new { email = "user@example.com", password = "User-Test-Passw0rd!" });

        var cookie = Assert.Single(response.Headers.GetValues("Set-Cookie")).ToLowerInvariant();
        Assert.Contains("httponly", cookie);
        Assert.Contains("secure", cookie);
        Assert.Contains("samesite=strict", cookie);
        Assert.DoesNotContain("token", await response.Content.ReadAsStringAsync());
    }

    [Fact]
    public async Task Wrong_password_is_rejected_and_audited()
    {
        var response = await factory.CreateApiClient().PostAsJsonAsync(
            "/api/auth/login", new { email = "user@example.com", password = "wrong" });

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);

        var admin = await factory.CreateAdminAsync();
        var audit = await admin.GetStringAsync("/api/audit-entries?action=LoginFailed");
        Assert.Contains("user@example.com", audit);
    }

    [Fact]
    public async Task Null_characters_in_the_email_are_rejected()
    {
        var response = await factory.CreateApiClient().PostAsJsonAsync(
            "/api/auth/login", new { email = "user\0@example.com", password = "wrong" });

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task Logout_invalidates_the_issued_token()
    {
        var client = factory.CreateApiClient();
        var login = await client.PostAsJsonAsync(
            "/api/auth/login", new { email = "admin@example.com", password = "Admin-Test-Passw0rd!" });
        var cookie = login.Headers.GetValues("Set-Cookie").Single().Split(';')[0];

        (await client.PostAsync("/api/auth/logout", null)).EnsureSuccessStatusCode();

        var replay = factory.CreateApiClient();
        replay.DefaultRequestHeaders.Add("Cookie", cookie);

        Assert.Equal(HttpStatusCode.Unauthorized, (await replay.GetAsync("/api/auth/me")).StatusCode);
    }

    [Fact]
    public async Task Audit_is_restricted_to_administrators()
    {
        var user = await factory.CreateUserAsync();

        Assert.Equal(HttpStatusCode.Forbidden, (await user.GetAsync("/api/audit-entries")).StatusCode);
    }
}

public sealed class LoginRateLimitTests(LoginRateLimitTests.StrictFactory factory)
    : IClassFixture<LoginRateLimitTests.StrictFactory>
{
    public sealed class StrictFactory : ApiFactory
    {
        protected override int LoginsPerMinute => 2;
    }

    [Fact]
    public async Task Blocks_repeated_login_attempts()
    {
        var client = factory.CreateApiClient();
        var body = new { email = "user@example.com", password = "wrong" };

        await client.PostAsJsonAsync("/api/auth/login", body);
        await client.PostAsJsonAsync("/api/auth/login", body);
        var third = await client.PostAsJsonAsync("/api/auth/login", body);

        Assert.Equal(HttpStatusCode.TooManyRequests, third.StatusCode);
    }
}
