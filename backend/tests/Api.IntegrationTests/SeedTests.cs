using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.Extensions.DependencyInjection;
using MiniCrm.Infrastructure.Persistence;

namespace MiniCrm.Api.IntegrationTests;

public sealed class SeedTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    [Fact]
    public async Task Demo_clients_are_created_only_once()
    {
        for (var run = 0; run < 2; run++)
        {
            await using var scope = factory.Services.CreateAsyncScope();
            await scope.ServiceProvider.GetRequiredService<DatabaseSeeder>().SeedClientsAsync();
        }

        var http = await factory.CreateUserAsync();
        var response = await http.PostAsJsonAsync("/api/clients/search", new { });
        var page = await response.Content.ReadFromJsonAsync<JsonElement>();

        Assert.Equal(15, page.GetProperty("totalCount").GetInt32());
    }
}
