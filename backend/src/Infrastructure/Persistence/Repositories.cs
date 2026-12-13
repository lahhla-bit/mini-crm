using Microsoft.EntityFrameworkCore;
using MiniCrm.Application.Abstractions;
using MiniCrm.Application.Common;
using MiniCrm.Domain.Auditing;
using MiniCrm.Domain.Clients;
using MiniCrm.Domain.Documents;

namespace MiniCrm.Infrastructure.Persistence;

internal sealed class ClientRepository(AppDbContext db) : IClientRepository
{
    public void Add(Client client) => db.Clients.Add(client);

    public Task<Client?> GetAsync(Guid id, CancellationToken ct) =>
        db.Clients.SingleOrDefaultAsync(c => c.Id == id, ct);

    public Task<bool> ExistsAsync(Guid id, CancellationToken ct) => db.Clients.AnyAsync(c => c.Id == id, ct);

    public Task<bool> EmailInUseAsync(Email email, Guid? exceptId, CancellationToken ct) =>
        db.Clients.AnyAsync(c => c.Email!.Value == email.Value && c.Id != exceptId, ct);

    public Task<bool> TaxIdInUseAsync(TaxId taxId, Guid? exceptId, CancellationToken ct) =>
        db.Clients.AnyAsync(c => c.TaxId!.Value == taxId.Value && c.Id != exceptId, ct);

    public async Task<PagedResult<Client>> SearchAsync(
        string? term, ClientStatus? status, int page, int pageSize, CancellationToken ct)
    {
        var query = db.Clients.AsNoTracking();

        if (status is not null)
            query = query.Where(c => c.Status == status);

        if (!string.IsNullOrEmpty(term))
        {
            var lower = term.ToLowerInvariant();
            var upper = term.ToUpperInvariant();

            query = query.Where(c =>
                c.Name.ToLower().Contains(lower)
                || c.Email!.Value.Contains(lower)
                || c.TaxId!.Value.Contains(upper));
        }

        var total = await query.CountAsync(ct);
        var items = await query
            .OrderBy(c => c.Name)
            .ThenBy(c => c.Id)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(ct);

        return new PagedResult<Client>(items, page, pageSize, total);
    }

    public async Task<IReadOnlyDictionary<ClientStatus, int>> CountByStatusAsync(CancellationToken ct) =>
        await db.Clients
            .GroupBy(c => c.Status)
            .Select(g => new { Status = g.Key, Count = g.Count() })
            .ToDictionaryAsync(g => g.Status, g => g.Count, ct);
}

internal sealed class DocumentRepository(AppDbContext db) : IDocumentRepository
{
    public void Add(Document document) => db.Documents.Add(document);

    public Task<Document?> GetAsync(Guid clientId, Guid id, CancellationToken ct) =>
        db.Documents.SingleOrDefaultAsync(d => d.ClientId == clientId && d.Id == id, ct);

    public async Task<IReadOnlyList<Document>> ListByClientAsync(Guid clientId, CancellationToken ct) =>
        await db.Documents
            .Where(d => d.ClientId == clientId)
            .OrderByDescending(d => d.UploadedAt)
            .ToListAsync(ct);

    public Task<int> CountAsync(CancellationToken ct) => db.Documents.CountAsync(ct);
}

internal sealed class AuditRepository(AppDbContext db) : IAuditRepository
{
    public void Add(AuditEntry entry) => db.AuditEntries.Add(entry);

    public async Task<PagedResult<AuditEntry>> ListAsync(
        AuditAction? action, int page, int pageSize, CancellationToken ct)
    {
        var query = db.AuditEntries.AsNoTracking();

        if (action is not null)
            query = query.Where(a => a.Action == action);

        var total = await query.CountAsync(ct);
        var items = await query
            .OrderByDescending(a => a.OccurredAt)
            .ThenByDescending(a => a.Id)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(ct);

        return new PagedResult<AuditEntry>(items, page, pageSize, total);
    }
}
