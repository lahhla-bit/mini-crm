using MiniCrm.Application.Abstractions;
using MiniCrm.Application.Auditing;
using MiniCrm.Application.Common;
using MiniCrm.Domain.Auditing;

namespace MiniCrm.Application.Documents;

public sealed class GetDocumentDownloadLink(
    IDocumentRepository documents,
    IDocumentStorage storage,
    AuditTrail audit,
    IUnitOfWork unitOfWork)
{
    public async Task<Result<DownloadLink>> HandleAsync(Guid clientId, Guid id, CancellationToken ct)
    {
        var document = await documents.GetAsync(clientId, id, ct);

        if (document is null)
            return DocumentErrors.NotFound;

        var link = await storage.CreateDownloadLinkAsync(document.StorageKey, document.FileName, ct);
        audit.Record(AuditAction.DocumentDownloadRequested, document.Id);
        await unitOfWork.SaveChangesAsync(ct);

        return link;
    }
}
