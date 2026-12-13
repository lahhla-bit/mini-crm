using FluentValidation;
using MiniCrm.Application.Abstractions;
using MiniCrm.Application.Auditing;
using MiniCrm.Application.Common;
using MiniCrm.Domain.Auditing;

namespace MiniCrm.Application.Clients;

public sealed class UpdateClient(
    IValidator<ClientRequest> validator,
    ClientDuplicateCheck duplicates,
    IClientRepository repository,
    AuditTrail audit,
    IUnitOfWork unitOfWork,
    TimeProvider clock)
{
    public async Task<Result<ClientDto>> HandleAsync(Guid id, ClientRequest request, CancellationToken ct)
    {
        if (await validator.CheckAsync(request, ct) is { } invalid)
            return invalid;

        if (request.Version is null)
            return ClientErrors.VersionRequired;

        var client = await repository.GetAsync(id, ct);

        if (client is null)
            return ClientErrors.NotFound;

        if (request.Version != client.Version)
            return ClientErrors.Changed;

        var details = request.ToDetails();

        if (await duplicates.FindAsync(details, id, ct) is { } duplicate)
            return duplicate;

        client.Update(details, clock.GetUtcNow().UtcDateTime);
        audit.Record(AuditAction.ClientUpdated, client.Id);
        await unitOfWork.SaveChangesAsync(ct);

        return ClientDto.From(client);
    }
}
