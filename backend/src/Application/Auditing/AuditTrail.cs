using MiniCrm.Application.Abstractions;
using MiniCrm.Domain.Auditing;

namespace MiniCrm.Application.Auditing;

public sealed class AuditTrail(IAuditRepository repository, ICurrentUser currentUser, TimeProvider clock)
{
    public void Record(AuditAction action, Guid? entityId = null) =>
        RecordFor(action, currentUser.Id, currentUser.Email, entityId);

    public void RecordFor(AuditAction action, Guid? userId, string email, Guid? entityId = null) =>
        repository.Add(AuditEntry.Record(action, userId, email, entityId, clock.GetUtcNow().UtcDateTime));
}
