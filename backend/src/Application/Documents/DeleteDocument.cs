using MiniCrm.Application.Abstractions;
using MiniCrm.Application.Auditing;
using MiniCrm.Application.Common;
using MiniCrm.Domain.Auditing;

namespace MiniCrm.Application.Documents;

public sealed class DeleteDocument(
    IDocumentRepository documents,
    ICurrentUser currentUser,
    AuditTrail audit,
    IUnitOfWork unitOfWork,
    TimeProvider clock)
{
    public async Task<Result> HandleAsync(Guid clientId, Guid id, CancellationToken ct)
    {
        var document = await documents.GetAsync(clientId, id, ct);

        if (document is null)
            return DocumentErrors.NotFound;

        if (!document.CanBeDeletedBy(currentUser.Id, currentUser.IsAdmin))
            return DocumentErrors.DeleteForbidden;

        document.Delete(clock.GetUtcNow().UtcDateTime);
        audit.Record(AuditAction.DocumentDeleted, document.Id);
        await unitOfWork.SaveChangesAsync(ct);

        return Result.Success();
    }
}
