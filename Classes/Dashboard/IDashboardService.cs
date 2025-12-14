using CoracoesPeludos.Shared.Commands;

namespace CoracoesPeludos.Classes.Dashboard;

public interface IDashboardService
{
    Task<ICommandResult> GetAdminStats();
    Task<ICommandResult> GetOngStats(Guid ongId);
}
