using System.ComponentModel;
using MiniCrm.Application.Abstractions;
using MiniCrm.Application.Common;
using MiniCrm.Domain.Auditing;

namespace MiniCrm.Application.Auditing;

[Description("A recorded action.")]
public sealed record AuditEntryDto(
    [property: Description("Audit entry identifier.")] Guid Id,
    [property: Description("When the action happened, in UTC.")] DateTime OccurredAt,
    [property: Description("What was done.")] AuditAction Action,
    [property: Description("E-mail of the user, or the one typed in a failed sign-in.")] string UserEmail,
    [property: Description("Identifier of the affected client or document. Null for sign-in and sign-out.")] Guid? EntityId)
{
    public static AuditEntryDto From(AuditEntry entry) =>
        new(entry.Id, entry.OccurredAt, entry.Action, entry.UserEmail, entry.EntityId);
}

public sealed class SearchAuditEntries(IAuditRepository repository)
{
    public async Task<PagedResult<AuditEntryDto>> HandleAsync(AuditAction? action, int page, int pageSize, CancellationToken ct)
    {
        (page, pageSize) = Paging.Normalize(page, pageSize);
        var entries = await repository.ListAsync(action, page, pageSize, ct);
        return entries.Map(AuditEntryDto.From);
    }
}
