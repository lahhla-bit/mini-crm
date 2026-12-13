using System.ComponentModel;
using Microsoft.AspNetCore.Mvc;
using MiniCrm.Application.Dashboard;

namespace MiniCrm.Api.Controllers;

[ApiController]
[Tags("Dashboard")]
[Route("api/dashboard")]
public sealed class DashboardController : ControllerBase
{
    [HttpGet]
    [EndpointSummary("Get the dashboard summary")]
    [EndpointDescription("Returns the totals of clients and documents. Administrators also receive the latest activity.")]
    [ProducesResponseType<DashboardSummary>(StatusCodes.Status200OK, Description = "The summary.")]
    public Task<DashboardSummary> Get([FromServices] GetDashboardSummary getSummary, CancellationToken ct) =>
        getSummary.HandleAsync(ct);
}
