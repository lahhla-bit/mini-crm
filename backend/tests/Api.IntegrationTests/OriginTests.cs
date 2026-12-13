using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using MiniCrm.Api.Auth;

namespace MiniCrm.Api.IntegrationTests;

public sealed class OriginTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private static HttpRequestMessage Request(HttpMethod method, string url, string origin)
    {
        var request = new HttpRequestMessage(method, url);
        request.Headers.Add("Origin", origin);
        return request;
    }

    [Theory]
    [InlineData("https://attacker.example")]
    [InlineData("https://blog.localhost")]
    [InlineData("https://localhost:8443")]
    [InlineData("http://localhost")]
    [InlineData("null")]
    public async Task Writes_from_other_origins_are_rejected(string origin)
    {
        var user = await factory.CreateUserAsync();

        var response = await user.SendAsync(Request(HttpMethod.Post, "/api/auth/logout", origin));

        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
        var problem = await response.Content.ReadFromJsonAsync<JsonElement>();
        Assert.Equal("request.origin.forbidden", problem.GetProperty("code").GetString());
        Assert.Equal(HttpStatusCode.OK, (await user.GetAsync("/api/auth/me")).StatusCode);
    }

    [Fact]
    public async Task Sign_in_from_another_origin_is_rejected()
    {
        var request = Request(HttpMethod.Post, "/api/auth/login", "https://attacker.example");
        request.Content = JsonContent.Create(new { email = "user@example.com", password = "wrong" });

        var response = await factory.CreateApiClient().SendAsync(request);

        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
    }

    [Theory]
    [InlineData("https://localhost")]
    [InlineData("http://localhost:5173")]
    public async Task Writes_from_the_application_are_accepted(string origin)
    {
        var user = await factory.CreateUserAsync();
        var request = Request(HttpMethod.Post, "/api/clients/search", origin);
        request.Content = JsonContent.Create(new { });

        Assert.Equal(HttpStatusCode.OK, (await user.SendAsync(request)).StatusCode);
    }

    [Fact]
    public async Task Session_cookie_is_locked_to_the_host()
    {
        var response = await factory.CreateApiClient().PostAsJsonAsync(
            "/api/auth/login", new { email = "user@example.com", password = "User-Test-Passw0rd!" });

        var cookie = Assert.Single(response.Headers.GetValues("Set-Cookie"));
        Assert.StartsWith("__Host-minicrm.auth=", cookie);
        Assert.Contains("path=/;", cookie);
        Assert.Contains("secure", cookie);
        Assert.DoesNotContain("domain=", cookie);
    }

    [Fact]
    public async Task Session_cookie_without_the_prefix_is_ignored()
    {
        var login = await factory.CreateApiClient().PostAsJsonAsync(
            "/api/auth/login", new { email = "admin@example.com", password = "Admin-Test-Passw0rd!" });
        var cookie = login.Headers.GetValues("Set-Cookie").Single().Split(';')[0];

        var client = factory.CreateApiClient();
        client.DefaultRequestHeaders.Add("Cookie", cookie.Replace("__Host-", string.Empty));

        Assert.Equal(HttpStatusCode.Unauthorized, (await client.GetAsync("/api/auth/me")).StatusCode);
    }

    [Fact]
    public void Prefix_is_only_used_with_secure_cookies()
    {
        Assert.Equal("__Host-minicrm.auth", AuthCookie.Name(secure: true));
        Assert.Equal("minicrm.auth", AuthCookie.Name(secure: false));
    }
}
