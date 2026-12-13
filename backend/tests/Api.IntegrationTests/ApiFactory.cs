using System.Net.Http.Json;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using MiniCrm.Infrastructure.Persistence;
using Testcontainers.Azurite;
using Testcontainers.PostgreSql;

namespace MiniCrm.Api.IntegrationTests;

public class ApiFactory : WebApplicationFactory<Program>, IAsyncLifetime
{
    private const string AdminPassword = "Admin-Test-Passw0rd!";
    private const string UserPassword = "User-Test-Passw0rd!";

    private readonly PostgreSqlContainer _database = new PostgreSqlBuilder("postgres:17-alpine").Build();

    private readonly AzuriteContainer _storage = new AzuriteBuilder("mcr.microsoft.com/azure-storage/azurite:latest")
        .WithCommand("--skipApiVersionCheck")
        .Build();

    protected virtual string EnvironmentName => "Testing";

    protected virtual int LoginsPerMinute => 1000;

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment(EnvironmentName);
        builder.UseSetting("ConnectionStrings:Database", _database.GetConnectionString());
        builder.UseSetting("Jwt:SigningKey", new string('k', 64));
        builder.UseSetting("Storage:ConnectionString", _storage.GetConnectionString());
        builder.UseSetting("Seed:AdminPassword", AdminPassword);
        builder.UseSetting("Seed:UserPassword", UserPassword);
        builder.UseSetting("RateLimits:LoginPerMinute", LoginsPerMinute.ToString());
    }

    public async Task InitializeAsync()
    {
        await Task.WhenAll(_database.StartAsync(), _storage.StartAsync());
        await using var scope = Services.CreateAsyncScope();
        await scope.ServiceProvider.GetRequiredService<AppDbContext>().Database.MigrateAsync();
        await scope.ServiceProvider.GetRequiredService<DatabaseSeeder>().SeedUsersAsync();
    }

    async Task IAsyncLifetime.DisposeAsync()
    {
        await base.DisposeAsync();
        await _database.DisposeAsync();
        await _storage.DisposeAsync();
    }

    public HttpClient CreateApiClient() =>
        CreateClient(new WebApplicationFactoryClientOptions { BaseAddress = new Uri("https://localhost") });

    public Task<HttpClient> CreateAdminAsync() => SignInAsync("admin@example.com", AdminPassword);

    public Task<HttpClient> CreateUserAsync() => SignInAsync("user@example.com", UserPassword);

    private async Task<HttpClient> SignInAsync(string email, string password)
    {
        var client = CreateApiClient();
        var response = await client.PostAsJsonAsync("/api/auth/login", new { email, password });
        response.EnsureSuccessStatusCode();
        return client;
    }
}
