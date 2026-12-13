using System.ComponentModel;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MiniCrm.Application.Auditing;
using MiniCrm.Application.Common;
using MiniCrm.Domain.Auditing;
using MiniCrm.Infrastructure.Identity;

namespace MiniCrm.Api.Controllers;

[ApiController]
[Tags("Audit")]
[Route("api/audit-entries")]
[Authorize(Roles = Roles.Admin)]
public sealed class AuditController : ControllerBase
{
    [HttpGet]
    [EndpointSummary("Search audit entries")]
    [EndpointDescription("Returns a page of audit entries, newest first. Restricted to administrators.")]
    [ProducesResponseType<PagedResult<AuditEntryDto>>(StatusCodes.Status200OK, Description = "A page of audit entries.")]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest, Description = "A query parameter is invalid.")]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status403Forbidden, Description = "The current user is not an administrator.")]
    public Task<PagedResult<AuditEntryDto>> Search(
        [FromServices] SearchAuditEntries searchEntries,
        CancellationToken ct,
        [Description("Returns only entries of this action.")] [FromQuery] AuditAction? action = null,
        [Description("Page number, starting at 1.")] [FromQuery] int page = 1,
        [Description("Items per page, from 1 to 100.")] [FromQuery] int pageSize = 20) =>
        searchEntries.HandleAsync(action, page, pageSize, ct);
}
