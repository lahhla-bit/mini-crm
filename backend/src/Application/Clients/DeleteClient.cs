using MiniCrm.Application.Abstractions;
using MiniCrm.Application.Auditing;
using MiniCrm.Application.Common;
using MiniCrm.Domain.Auditing;

namespace MiniCrm.Application.Clients;

public sealed class DeleteClient(
    IClientRepository repository,
    IDocumentRepository documents,
    AuditTrail audit,
    IUnitOfWork unitOfWork,
    TimeProvider clock)
{
    public async Task<Result> HandleAsync(Guid id, CancellationToken ct)
    {
        var client = await repository.GetAsync(id, ct);

        if (client is null)
            return ClientErrors.NotFound;

        var now = clock.GetUtcNow().UtcDateTime;

        foreach (var document in await documents.ListByClientAsync(id, ct))
        {
            document.Delete(now);
            audit.Record(AuditAction.DocumentDeleted, document.Id);
        }

        client.Delete(now);
        audit.Record(AuditAction.ClientDeleted, client.Id);
        await unitOfWork.SaveChangesAsync(ct);

        return Result.Success();
    }
}
