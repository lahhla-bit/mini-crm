using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;

namespace MiniCrm.Api.IntegrationTests;

public sealed class ClientTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private static object Body(string name, string? email, string? phone = null, string? taxId = null, int? version = null) =>
        new { name, email, phone, taxId, status = "Active", notes = (string?)null, version };

    private static async Task<JsonElement> JsonAsync(HttpResponseMessage response)
    {
        Assert.True(response.IsSuccessStatusCode, await response.Content.ReadAsStringAsync());
        return await response.Content.ReadFromJsonAsync<JsonElement>();
    }

    private static async Task<string> CreateAsync(HttpClient http, string name, string email) =>
        (await JsonAsync(await http.PostAsJsonAsync("/api/clients", Body(name, email)))).GetProperty("id").GetString()!;

    private static MultipartFormDataContent File(string name, byte[] bytes)
    {
        var content = new ByteArrayContent(bytes);
        content.Headers.ContentType = new MediaTypeHeaderValue("application/octet-stream");
        return new MultipartFormDataContent { { content, "file", name } };
    }

    [Fact]
    public async Task Creates_searches_and_updates_a_client()
    {
        var http = await factory.CreateUserAsync();
        var created = await JsonAsync(await http.PostAsJsonAsync(
            "/api/clients", Body("Bruno Lima", "Bruno@Example.com", "(11) 98888-7777", "529.982.247-25")));
        var id = created.GetProperty("id").GetString();

        foreach (var term in new[] { "bruno l", "BRUNO@", "529982" })
        {
            var found = await JsonAsync(await http.PostAsJsonAsync("/api/clients/search", new { search = term }));
            Assert.Equal(1, found.GetProperty("totalCount").GetInt32());
        }

        var updated = await JsonAsync(await http.PutAsJsonAsync(
            $"/api/clients/{id}", Body("Bruno Lima", "new@example.com", version: created.GetProperty("version").GetInt32())));
        Assert.Equal("new@example.com", updated.GetProperty("email").GetString());

        var reloaded = await http.GetFromJsonAsync<JsonElement>($"/api/clients/{id}");
        Assert.Equal("new@example.com", reloaded.GetProperty("email").GetString());
        Assert.Equal(JsonValueKind.Null, reloaded.GetProperty("phone").ValueKind);
    }

    [Fact]
    public async Task Duplicate_email_is_a_conflict_until_the_original_is_deleted()
    {
        var admin = await factory.CreateAdminAsync();
        var id = await CreateAsync(admin, "Carla Dias", "carla@example.com");

        var duplicate = await admin.PostAsJsonAsync("/api/clients", Body("Carla", "CARLA@example.com"));
        Assert.Equal(HttpStatusCode.Conflict, duplicate.StatusCode);

        Assert.Equal(HttpStatusCode.NoContent, (await admin.DeleteAsync($"/api/clients/{id}")).StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, (await admin.GetAsync($"/api/clients/{id}")).StatusCode);

        await CreateAsync(admin, "Carla Dias", "carla@example.com");
    }

    [Fact]
    public async Task Stores_the_phone_country()
    {
        var http = await factory.CreateUserAsync();
        var body = new { name = "Fiona Hart", phone = "(415) 555-0132", phoneCountry = "UnitedStates", status = "Lead" };

        var created = await JsonAsync(await http.PostAsJsonAsync("/api/clients", body));
        var reloaded = await http.GetFromJsonAsync<JsonElement>($"/api/clients/{created.GetProperty("id").GetString()}");

        Assert.Equal("UnitedStates", reloaded.GetProperty("phoneCountry").GetString());
        Assert.Equal("4155550132", reloaded.GetProperty("phone").GetString());
    }

    [Fact]
    public async Task Invalid_input_returns_field_errors()
    {
        var http = await factory.CreateUserAsync();

        var response = await http.PostAsJsonAsync("/api/clients", Body("", "invalid"));

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        var problem = await response.Content.ReadFromJsonAsync<JsonElement>();
        Assert.True(problem.GetProperty("errors").TryGetProperty("Name", out _));
    }

    [Theory]
    [InlineData(null, int.MaxValue)]
    [InlineData("\0no-match", 1)]
    public async Task Extreme_searches_return_an_empty_page(string? search, int page)
    {
        var http = await factory.CreateUserAsync();

        var result = await JsonAsync(await http.PostAsJsonAsync("/api/clients/search", new { search, page, pageSize = 100 }));

        Assert.Empty(result.GetProperty("items").EnumerateArray());
    }

    [Fact]
    public async Task Extreme_audit_page_is_empty()
    {
        var http = await factory.CreateAdminAsync();

        var result = await JsonAsync(await http.GetAsync("/api/audit-entries?page=2147483647&pageSize=100"));

        Assert.Empty(result.GetProperty("items").EnumerateArray());
    }

    [Fact]
    public async Task Search_filters_by_status_and_limits_the_page()
    {
        var http = await factory.CreateUserAsync();
        await CreateAsync(http, "Filter One", "filter1@example.com");
        await CreateAsync(http, "Filter Two", "filter2@example.com");

        var active = await JsonAsync(await http.PostAsJsonAsync(
            "/api/clients/search", new { search = "filter", status = "Active", page = 2, pageSize = 1 }));
        var inactive = await JsonAsync(await http.PostAsJsonAsync(
            "/api/clients/search", new { search = "filter", status = "Inactive" }));

        Assert.Equal(2, active.GetProperty("totalCount").GetInt32());
        Assert.Equal("Filter Two", Assert.Single(active.GetProperty("items").EnumerateArray()).GetProperty("name").GetString());
        Assert.Equal(0, inactive.GetProperty("totalCount").GetInt32());
    }

    [Fact]
    public async Task Search_is_not_available_in_the_url()
    {
        var http = await factory.CreateUserAsync();

        var response = await http.GetAsync("/api/clients?search=ana");

        Assert.Equal(HttpStatusCode.MethodNotAllowed, response.StatusCode);
    }

    [Theory]
    [InlineData("An\0a", "ana@example.com", "Name")]
    [InlineData("Ana", "an\0a@example.com", "Email")]
    public async Task Null_characters_are_rejected(string name, string email, string field)
    {
        var http = await factory.CreateUserAsync();

        var response = await http.PostAsJsonAsync("/api/clients", Body(name, email));

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        var problem = await response.Content.ReadFromJsonAsync<JsonElement>();
        Assert.True(problem.GetProperty("errors").TryGetProperty(field, out _));
    }

    [Fact]
    public async Task Outdated_update_is_a_conflict()
    {
        var http = await factory.CreateUserAsync();
        var created = await JsonAsync(await http.PostAsJsonAsync("/api/clients", Body("Gina Reis", "gina@example.com")));
        var url = $"/api/clients/{created.GetProperty("id").GetString()}";
        var version = created.GetProperty("version").GetInt32();

        await JsonAsync(await http.PutAsJsonAsync(url, Body("First", "gina@example.com", version: version)));
        var outdated = await http.PutAsJsonAsync(url, Body("Second", "gina@example.com", version: version));
        var missing = await http.PutAsJsonAsync(url, Body("Third", "gina@example.com"));

        Assert.Equal(HttpStatusCode.Conflict, outdated.StatusCode);
        Assert.Equal(HttpStatusCode.BadRequest, missing.StatusCode);
        Assert.Equal("First", (await http.GetFromJsonAsync<JsonElement>(url)).GetProperty("name").GetString());
    }

    [Fact]
    public async Task Simultaneous_updates_keep_only_one()
    {
        var http = await factory.CreateUserAsync();
        var created = await JsonAsync(await http.PostAsJsonAsync("/api/clients", Body("Hugo Paz", "hugo@example.com")));
        var url = $"/api/clients/{created.GetProperty("id").GetString()}";
        var version = created.GetProperty("version").GetInt32();

        var responses = await Task.WhenAll(Enumerable.Range(0, 8).Select(i =>
            http.PutAsJsonAsync(url, Body($"Hugo {i}", $"hugo{i}@example.com", version: version))));

        Assert.Single(responses, r => r.StatusCode == HttpStatusCode.OK);
        Assert.Equal(7, responses.Count(r => r.StatusCode == HttpStatusCode.Conflict));
    }

    [Fact]
    public async Task Regular_users_cannot_delete_clients()
    {
        var user = await factory.CreateUserAsync();
        var id = await CreateAsync(user, "Diego Alves", "diego@example.com");

        Assert.Equal(HttpStatusCode.Forbidden, (await user.DeleteAsync($"/api/clients/{id}")).StatusCode);
    }

    [Fact]
    public async Task Handles_the_document_lifecycle_and_permissions()
    {
        var admin = await factory.CreateAdminAsync();
        var user = await factory.CreateUserAsync();
        var url = $"/api/clients/{await CreateAsync(admin, "Elisa Rocha", "elisa@example.com")}/documents";

        var fake = await admin.PostAsync(url, File("fake.pdf", "not a pdf"u8.ToArray()));
        Assert.Equal(HttpStatusCode.BadRequest, fake.StatusCode);

        var uploaded = await JsonAsync(await admin.PostAsync(url, File("contract.pdf", "%PDF-1.7 test"u8.ToArray())));
        var id = uploaded.GetProperty("id").GetString();

        var list = await user.GetFromJsonAsync<JsonElement>(url);
        Assert.False(Assert.Single(list.EnumerateArray()).GetProperty("canDelete").GetBoolean());

        var link = await JsonAsync(await user.PostAsync($"{url}/{id}/download-link", null));
        using var storage = new HttpClient();
        Assert.Equal("%PDF-1.7 test", await storage.GetStringAsync(link.GetProperty("url").GetString()));

        Assert.Equal(HttpStatusCode.Forbidden, (await user.DeleteAsync($"{url}/{id}")).StatusCode);
        Assert.Equal(HttpStatusCode.NoContent, (await admin.DeleteAsync($"{url}/{id}")).StatusCode);
        Assert.Empty((await admin.GetFromJsonAsync<JsonElement>(url)).EnumerateArray());

        var dashboard = await admin.GetFromJsonAsync<JsonElement>("/api/dashboard");
        Assert.NotEmpty(dashboard.GetProperty("recentActivity").EnumerateArray());
    }
}
