using MiniCrm.Application.Abstractions;
using MiniCrm.Application.Common;
using MiniCrm.Domain.Clients;

namespace MiniCrm.Application.Clients;

public sealed class ClientDuplicateCheck(IClientRepository repository)
{
    public async Task<Error?> FindAsync(ClientDetails details, Guid? exceptId, CancellationToken ct)
    {
        if (details.Email is not null && await repository.EmailInUseAsync(details.Email, exceptId, ct))
            return ClientErrors.EmailInUse;

        if (details.TaxId is not null && await repository.TaxIdInUseAsync(details.TaxId, exceptId, ct))
            return ClientErrors.TaxIdInUse;

        return null;
    }
}
