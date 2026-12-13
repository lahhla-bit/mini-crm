using System.Net;
using System.Net.Http.Json;
using System.Text.Json;

namespace MiniCrm.Api.IntegrationTests;

public sealed class ApiDocumentationTests(ApiDocumentationTests.DevelopmentFactory factory)
    : IClassFixture<ApiDocumentationTests.DevelopmentFactory>
{
    public sealed class DevelopmentFactory : ApiFactory
    {
        protected override string EnvironmentName => "Development";
    }

    private Task<JsonElement> DocumentAsync() =>
        factory.CreateApiClient().GetFromJsonAsync<JsonElement>("/openapi/v1.json");

    private static bool HasText(JsonElement element, string name) =>
        element.TryGetProperty(name, out var value) && !string.IsNullOrWhiteSpace(value.GetString());

    [Fact]
    public async Task Reference_page_is_available_in_development()
    {
        var response = await factory.CreateApiClient().GetAsync("/scalar/");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal("text/html", response.Content.Headers.ContentType?.MediaType);
    }

    [Fact]
    public async Task Every_operation_and_parameter_is_described()
    {
        var operations = (await DocumentAsync()).GetProperty("paths").EnumerateObject()
            .SelectMany(path => path.Value.EnumerateObject().Select(o => (Name: $"{o.Name} {path.Name}", o.Value)))
            .ToList();

        Assert.Equal(14, operations.Count);

        Assert.All(operations, operation =>
        {
            Assert.True(HasText(operation.Value, "summary"), operation.Name);
            Assert.True(HasText(operation.Value, "description"), operation.Name);

            if (operation.Value.TryGetProperty("parameters", out var parameters))
                Assert.All(parameters.EnumerateArray(), p => Assert.True(HasText(p, "description"), $"{operation.Name} {p}"));
        });
    }

    [Fact]
    public async Task Every_model_and_property_is_described()
    {
        var schemas = (await DocumentAsync()).GetProperty("components").GetProperty("schemas").EnumerateObject();

        Assert.All(schemas, schema =>
        {
            Assert.True(HasText(schema.Value, "description"), schema.Name);

            if (schema.Value.TryGetProperty("properties", out var properties))
                Assert.All(properties.EnumerateObject(), p => Assert.True(HasText(p.Value, "description"), $"{schema.Name}.{p.Name}"));
        });
    }
}

public sealed class HiddenDocumentationTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    [Theory]
    [InlineData("/scalar/")]
    [InlineData("/openapi/v1.json")]
    public async Task Documentation_is_not_exposed_outside_development(string url)
    {
        var admin = await factory.CreateAdminAsync();

        Assert.Equal(HttpStatusCode.NotFound, (await admin.GetAsync(url)).StatusCode);
    }
}
