using MiniCrm.Application.Abstractions;
using MiniCrm.Application.Common;

namespace MiniCrm.Application.Clients;

public sealed class GetClient(IClientRepository repository)
{
    public async Task<Result<ClientDto>> HandleAsync(Guid id, CancellationToken ct)
    {
        var client = await repository.GetAsync(id, ct);
        return client is null ? ClientErrors.NotFound : ClientDto.From(client);
    }
}
