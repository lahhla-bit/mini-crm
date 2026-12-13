using MiniCrm.Application.Common;
using MiniCrm.Domain.Auditing;
using MiniCrm.Domain.Clients;
using MiniCrm.Domain.Documents;

namespace MiniCrm.Application.Abstractions;

public interface IClientRepository
{
    void Add(Client client);
    Task<Client?> GetAsync(Guid id, CancellationToken ct);
    Task<bool> ExistsAsync(Guid id, CancellationToken ct);
    Task<bool> EmailInUseAsync(Email email, Guid? exceptId, CancellationToken ct);
    Task<bool> TaxIdInUseAsync(TaxId taxId, Guid? exceptId, CancellationToken ct);
    Task<PagedResult<Client>> SearchAsync(string? term, ClientStatus? status, int page, int pageSize, CancellationToken ct);
    Task<IReadOnlyDictionary<ClientStatus, int>> CountByStatusAsync(CancellationToken ct);
}

public interface IDocumentRepository
{
    void Add(Document document);
    Task<Document?> GetAsync(Guid clientId, Guid id, CancellationToken ct);
    Task<IReadOnlyList<Document>> ListByClientAsync(Guid clientId, CancellationToken ct);
    Task<int> CountAsync(CancellationToken ct);
}

public interface IAuditRepository
{
    void Add(AuditEntry entry);
    Task<PagedResult<AuditEntry>> ListAsync(AuditAction? action, int page, int pageSize, CancellationToken ct);
}

public interface IUnitOfWork
{
    Task SaveChangesAsync(CancellationToken ct);
}
