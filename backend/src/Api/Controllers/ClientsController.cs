using System.ComponentModel;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MiniCrm.Api.Errors;
using MiniCrm.Application.Clients;
using MiniCrm.Application.Common;
using MiniCrm.Infrastructure.Identity;

namespace MiniCrm.Api.Controllers;

[ApiController]
[Tags("Clients")]
[Route("api/clients")]
public sealed class ClientsController : ControllerBase
{
    [HttpPost("search")]
    [EndpointSummary("Search clients")]
    [EndpointDescription("Returns a page of clients ordered by name, without changing any data. The filters go in the body to keep personal data out of URLs and access logs.")]
    [ProducesResponseType<PagedResult<ClientDto>>(StatusCodes.Status200OK, Description = "A page of clients. It is empty when nothing matches.")]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest, Description = "The request is invalid.")]
    public Task<PagedResult<ClientDto>> Search(
        ClientSearchRequest request, [FromServices] SearchClients searchClients, CancellationToken ct) =>
        searchClients.HandleAsync(request, ct);

    [HttpGet("{id:guid}")]
    [EndpointSummary("Get a client")]
    [EndpointDescription("Returns one client by its identifier.")]
    [ProducesResponseType<ClientDto>(StatusCodes.Status200OK, Description = "The client.")]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound, Description = "The client does not exist.")]
    public async Task<ActionResult<ClientDto>> Get([Description("Client identifier.")] Guid id, [FromServices] GetClient getClient, CancellationToken ct)
    {
        var result = await getClient.HandleAsync(id, ct);
        return result.IsSuccess ? result.Value : result.Error!.ToProblem();
    }

    [HttpPost]
    [EndpointSummary("Create a client")]
    [EndpointDescription("Creates a client. At least an e-mail or a phone number is required.")]
    [ProducesResponseType<ClientDto>(StatusCodes.Status201Created, Description = "The client was created.")]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest, Description = "One or more fields are invalid.")]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict, Description = "Another client already uses the e-mail or tax ID.")]
    public async Task<ActionResult<ClientDto>> Create(
        ClientRequest request, [FromServices] CreateClient createClient, CancellationToken ct)
    {
        var result = await createClient.HandleAsync(request, ct);

        return result.IsSuccess
            ? CreatedAtAction(nameof(Get), new { id = result.Value.Id }, result.Value)
            : result.Error!.ToProblem();
    }

    [HttpPut("{id:guid}")]
    [EndpointSummary("Update a client")]
    [EndpointDescription("Replaces all data of a client. Send the version received when reading the client, so that changes made by another user are not overwritten.")]
    [ProducesResponseType<ClientDto>(StatusCodes.Status200OK, Description = "The updated client, with its new version.")]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest, Description = "One or more fields are invalid.")]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound, Description = "The client does not exist.")]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict, Description = "The e-mail or tax ID is already in use, or the client was changed by another user.")]
    public async Task<ActionResult<ClientDto>> Update(
        [Description("Client identifier.")] Guid id, ClientRequest request, [FromServices] UpdateClient updateClient, CancellationToken ct)
    {
        var result = await updateClient.HandleAsync(id, request, ct);
        return result.IsSuccess ? result.Value : result.Error!.ToProblem();
    }

    [HttpDelete("{id:guid}")]
    [Authorize(Roles = Roles.Admin)]
    [EndpointSummary("Delete a client")]
    [EndpointDescription("Soft deletes a client and all of its documents. Restricted to administrators.")]
    [ProducesResponseType(StatusCodes.Status204NoContent, Description = "The client was deleted.")]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status403Forbidden, Description = "The current user is not an administrator.")]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound, Description = "The client does not exist.")]
    public async Task<ActionResult> Delete([Description("Client identifier.")] Guid id, [FromServices] DeleteClient deleteClient, CancellationToken ct)
    {
        var result = await deleteClient.HandleAsync(id, ct);
        return result.IsSuccess ? NoContent() : result.Error!.ToProblem();
    }
}
