using MiniCrm.Application.Abstractions;
using MiniCrm.Application.Common;

namespace MiniCrm.Application.Documents;

public sealed class ListDocuments(IClientRepository clients, IDocumentRepository documents, ICurrentUser currentUser)
{
    public async Task<Result<IReadOnlyList<DocumentDto>>> HandleAsync(Guid clientId, CancellationToken ct)
    {
        if (!await clients.ExistsAsync(clientId, ct))
            return DocumentErrors.ClientNotFound;

        var items = await documents.ListByClientAsync(clientId, ct);

        return items
            .Select(d => DocumentDto.From(d, d.CanBeDeletedBy(currentUser.Id, currentUser.IsAdmin)))
            .ToList();
    }
}
