using MiniCrm.Application.Abstractions;
using MiniCrm.Application.Auditing;
using MiniCrm.Application.Common;
using MiniCrm.Domain.Auditing;
using MiniCrm.Domain.Documents;

namespace MiniCrm.Application.Documents;

public sealed class UploadDocument(
    IClientRepository clients,
    IDocumentRepository documents,
    IDocumentStorage storage,
    ICurrentUser currentUser,
    AuditTrail audit,
    IUnitOfWork unitOfWork,
    TimeProvider clock)
{
    public async Task<Result<DocumentDto>> HandleAsync(
        Guid clientId, string fileName, Stream content, CancellationToken ct)
    {
        if (!await clients.ExistsAsync(clientId, ct))
            return DocumentErrors.ClientNotFound;

        var header = new byte[FileType.HeaderLength];
        var read = await content.ReadAtLeastAsync(header, header.Length, throwOnEndOfStream: false, ct);
        content.Position = 0;

        var document = Document.Create(
            clientId,
            fileName,
            content.Length,
            header.AsSpan(0, read),
            currentUser.Id,
            clock.GetUtcNow().UtcDateTime);

        await storage.UploadAsync(document.StorageKey, content, document.ContentType, ct);
        documents.Add(document);
        audit.Record(AuditAction.DocumentUploaded, document.Id);
        await unitOfWork.SaveChangesAsync(ct);

        return DocumentDto.From(document, canDelete: true);
    }
}
