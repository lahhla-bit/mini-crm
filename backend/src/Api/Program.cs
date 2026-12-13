using System.Text.Json.Serialization;
using Microsoft.EntityFrameworkCore;
using MiniCrm.Api.Auth;
using MiniCrm.Api.Errors;
using MiniCrm.Api.Setup;
using MiniCrm.Application;
using MiniCrm.Application.Abstractions;
using MiniCrm.Infrastructure;
using MiniCrm.Infrastructure.Persistence;
using Serilog;

var builder = WebApplication.CreateBuilder(args);

builder.Host.UseSerilog((context, logger) => logger
    .ReadFrom.Configuration(context.Configuration)
    .WriteTo.Console());

builder.WebHost.ConfigureKestrel(options => options.AddServerHeader = false);

builder.Services.AddTrustedProxy(builder.Configuration);

builder.Services
    .AddApplication()
    .AddInfrastructure(builder.Configuration)
    .AddCookieJwtAuthentication()
    .AddApiRateLimits(builder.Configuration)
    .AddHttpContextAccessor()
    .AddScoped<ICurrentUser, CurrentUser>()
    .AddExceptionHandler<ApiExceptionHandler>()
    .AddProblemDetails()
    .AddApiDocumentation();

builder.Services
    .AddControllers()
    .AddJsonOptions(options => options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter()));

var allowedOrigin = builder.Configuration["Cors:AllowedOrigin"]
    ?? throw new InvalidOperationException("Missing configuration value Cors:AllowedOrigin.");

builder.Services.AddCors(options => options.AddDefaultPolicy(policy => policy
    .WithOrigins(allowedOrigin)
    .AllowCredentials()
    .WithHeaders("Content-Type")
    .WithMethods("GET", "POST", "PUT", "DELETE")));

var app = builder.Build();

app.UseForwardedHeaders();
app.UseExceptionHandler();

if (!app.Environment.IsDevelopment())
{
    app.UseHsts();
    app.UseHttpsRedirection();
}

app.Use((context, next) =>
{
    context.Response.Headers.XContentTypeOptions = "nosniff";
    context.Response.Headers.XFrameOptions = "DENY";
    context.Response.Headers["Referrer-Policy"] = "no-referrer";
    context.Response.Headers.CacheControl = "no-store";
    return next(context);
});

app.UseCors();
app.UseRateLimiter();
app.UseOriginCheck(allowedOrigin);
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();

if (app.Environment.IsDevelopment())
    app.MapApiDocumentation();

await using (var scope = app.Services.CreateAsyncScope())
{
    if (app.Configuration.GetValue<bool>("Database:ApplyMigrations"))
        await scope.ServiceProvider.GetRequiredService<AppDbContext>().Database.MigrateAsync();

    if (app.Configuration.GetValue<bool>("Seed:Enabled"))
    {
        var seeder = scope.ServiceProvider.GetRequiredService<DatabaseSeeder>();
        await seeder.SeedUsersAsync();
        await seeder.SeedClientsAsync();
    }
}

await app.RunAsync();

public partial class Program;
