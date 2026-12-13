using System.Data.Common;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using MiniCrm.Application.Abstractions;
using MiniCrm.Application.Common;
using MiniCrm.Domain.Auditing;

namespace MiniCrm.Infrastructure.Persistence;

internal sealed class UnitOfWork(AppDbContext db, ILogger<UnitOfWork> logger) : IUnitOfWork
{
    private const string UniqueViolation = "23505";

    public async Task SaveChangesAsync(CancellationToken ct)
    {
        var audited = db.ChangeTracker.Entries<AuditEntry>()
            .Where(e => e.State == EntityState.Added)
            .Select(e => e.Entity)
            .ToList();

        try
        {
            await db.SaveChangesAsync(ct);
        }
        catch (DbUpdateConcurrencyException ex)
        {
            throw new ConcurrentChangeException(ex);
        }
        catch (DbUpdateException ex) when (ex.InnerException is DbException { SqlState: UniqueViolation })
        {
            throw new DuplicateRecordException(ex);
        }

        foreach (var entry in audited)
        {
            logger.LogInformation(
                "Audit {Action} by {UserEmail} ({UserId}) on {EntityId} at {OccurredAt:o}",
                entry.Action, entry.UserEmail, entry.UserId, entry.EntityId, entry.OccurredAt);
        }
    }
}
