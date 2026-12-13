using FluentValidation;
using Microsoft.Extensions.DependencyInjection;
using MiniCrm.Application.Auditing;
using MiniCrm.Application.Auth;
using MiniCrm.Application.Clients;
using MiniCrm.Application.Dashboard;
using MiniCrm.Application.Documents;

namespace MiniCrm.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddValidatorsFromAssemblyContaining<LoginRequestValidator>();
        services.AddSingleton(TimeProvider.System);

        return services
            .AddScoped<AuditTrail>()
            .AddScoped<SearchAuditEntries>()
            .AddScoped<Login>()
            .AddScoped<Logout>()
            .AddScoped<ClientDuplicateCheck>()
            .AddScoped<CreateClient>()
            .AddScoped<UpdateClient>()
            .AddScoped<DeleteClient>()
            .AddScoped<GetClient>()
            .AddScoped<SearchClients>()
            .AddScoped<UploadDocument>()
            .AddScoped<ListDocuments>()
            .AddScoped<GetDocumentDownloadLink>()
            .AddScoped<DeleteDocument>()
            .AddScoped<GetDashboardSummary>();
    }
}
