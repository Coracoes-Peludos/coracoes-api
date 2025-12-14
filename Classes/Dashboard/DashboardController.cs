using CoracoesPeludos.Shared.Commands;

using Microsoft.AspNetCore.Mvc;

namespace CoracoesPeludos.Classes.Dashboard;

[ApiController]
[Route("api/dashboard")]
public class DashboardController(IDashboardService dashboardService) : ControllerBase
{
    [HttpGet("admin-stats")]
    public Task<ICommandResult> GetAdminStats()
        => dashboardService.GetAdminStats();

    [HttpGet("ong-stats/{ongId:guid}")]
    public Task<ICommandResult> GetOngStats(Guid ongId)
        => dashboardService.GetOngStats(ongId);
}
