using FluentValidation;
using MiniCrm.Application.Abstractions;
using MiniCrm.Application.Auditing;
using MiniCrm.Application.Common;
using MiniCrm.Domain.Auditing;
using MiniCrm.Domain.Clients;

namespace MiniCrm.Application.Clients;

public sealed class CreateClient(
    IValidator<ClientRequest> validator,
    ClientDuplicateCheck duplicates,
    IClientRepository repository,
    ICurrentUser currentUser,
    AuditTrail audit,
    IUnitOfWork unitOfWork,
    TimeProvider clock)
{
    public async Task<Result<ClientDto>> HandleAsync(ClientRequest request, CancellationToken ct)
    {
        if (await validator.CheckAsync(request, ct) is { } invalid)
            return invalid;

        var details = request.ToDetails();

        if (await duplicates.FindAsync(details, exceptId: null, ct) is { } duplicate)
            return duplicate;

        var client = Client.Create(details, currentUser.Id, clock.GetUtcNow().UtcDateTime);
        repository.Add(client);
        audit.Record(AuditAction.ClientCreated, client.Id);
        await unitOfWork.SaveChangesAsync(ct);

        return ClientDto.From(client);
    }
}
