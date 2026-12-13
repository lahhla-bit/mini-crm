using System.ComponentModel;
using MiniCrm.Application.Abstractions;
using MiniCrm.Application.Common;
using MiniCrm.Domain.Clients;

namespace MiniCrm.Application.Clients;

[Description("Filters and page of a client search.")]
public sealed record ClientSearchRequest(
    [property: Description("Text to find in the name, e-mail or tax ID.")] string? Search = null,
    [property: Description("Returns only clients in this status.")] ClientStatus? Status = null,
    [property: Description("Page number, starting at 1.")] int Page = 1,
    [property: Description("Items per page, from 1 to 100.")] int PageSize = 20);

public sealed class SearchClients(IClientRepository repository)
{
    private const int TermMaxLength = 100;

    public async Task<PagedResult<ClientDto>> HandleAsync(ClientSearchRequest request, CancellationToken ct)
    {
        var (page, pageSize) = Paging.Normalize(request.Page, request.PageSize);
        var term = request.Search?.Replace("\0", string.Empty).Trim();

        if (term?.Length > TermMaxLength)
            term = term[..TermMaxLength];

        var clients = await repository.SearchAsync(term, request.Status, page, pageSize, ct);
        return clients.Map(ClientDto.From);
    }
}
