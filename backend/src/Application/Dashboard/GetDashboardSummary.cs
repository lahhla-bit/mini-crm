using System.ComponentModel;
using MiniCrm.Application.Abstractions;
using MiniCrm.Application.Auditing;
using MiniCrm.Domain.Clients;

namespace MiniCrm.Application.Dashboard;

[Description("Totals and latest activity.")]
public sealed record DashboardSummary(
    [property: Description("Number of clients.")] int TotalClients,
    [property: Description("Number of clients in each status. A status without clients is omitted.")] IReadOnlyDictionary<ClientStatus, int> ClientsByStatus,
    [property: Description("Number of documents.")] int TotalDocuments,
    [property: Description("The 10 latest audit entries. Empty for users who are not administrators.")] IReadOnlyList<AuditEntryDto> RecentActivity);

public sealed class GetDashboardSummary(
    IClientRepository clients,
    IDocumentRepository documents,
    IAuditRepository audit,
    ICurrentUser currentUser)
{
    private const int RecentCount = 10;

    public async Task<DashboardSummary> HandleAsync(CancellationToken ct)
    {
        var byStatus = await clients.CountByStatusAsync(ct);
        var documentCount = await documents.CountAsync(ct);
        IReadOnlyList<AuditEntryDto> recent = [];

        if (currentUser.IsAdmin)
        {
            var entries = await audit.ListAsync(action: null, page: 1, RecentCount, ct);
            recent = [.. entries.Items.Select(AuditEntryDto.From)];
        }

        return new DashboardSummary(byStatus.Values.Sum(), byStatus, documentCount, recent);
    }
}
