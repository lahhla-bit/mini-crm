using MiniCrm.Application.Abstractions;
using MiniCrm.Application.Auditing;
using MiniCrm.Domain.Auditing;

namespace MiniCrm.Application.Auth;

public sealed class Logout(IIdentityService identity, ICurrentUser currentUser, AuditTrail audit, IUnitOfWork unitOfWork)
{
    public async Task HandleAsync(CancellationToken ct)
    {
        await identity.EndSessionsAsync(currentUser.Id);
        audit.Record(AuditAction.Logout);
        await unitOfWork.SaveChangesAsync(ct);
    }
}
