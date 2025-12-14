using CoracoesPeludos.Classes.Adopter;
using CoracoesPeludos.Classes.Animal;
using CoracoesPeludos.Classes.Ong;
using CoracoesPeludos.Classes.User;
using CoracoesPeludos.Configs;
using CoracoesPeludos.Enums;
using CoracoesPeludos.Shared.Commands;

namespace CoracoesPeludos.Classes.Dashboard;

public class DashboardService(
    CoracoesPeludosDbContext context,
    IOngRepository ongRepository,
    IUserRepository userRepository,
    IAnimalRepository animalRepository,
    IAdopterRepository adopterRepository,
    ILostFoundAnimalRepository lostFoundAnimalRepository) : IDashboardService
{
    public async Task<ICommandResult> GetAdminStats()
    {
        try
        {
            var stats = new AdminDashboardStats
            {
                Organizations = await GetOrganizationStats(),
                Users = await GetUserStats(),
                Animals = await GetAnimalStats(),
                Adoptions = await GetAdoptionStats(),
                LostFound = await GetLostFoundStats()
            };

            return new CommandResult(true, "Estatísticas carregadas com sucesso", stats);
        }
        catch (Exception ex)
        {
            return new CommandResult(false, "Erro ao carregar estatísticas:" + ex.Message, null);
        }
    }

    private async Task<OrganizationStats> GetOrganizationStats()
    {
        var ongs = await ongRepository.GetAllAsync();

        return new OrganizationStats
        {
            Total = ongs.Count,
            Pending = ongs.Count(o => o.Ong.Status == StatusCadastroOng.PENDENTE),
            Active = ongs.Count(o =>
                o.Ong.Status is StatusCadastroOng.APROVADO or StatusCadastroOng.ATIVO),
            Inactive = ongs.Count(o => o.Ong.Status is StatusCadastroOng.RECUSADO or StatusCadastroOng.INATIVO)
        };
    }

    private async Task<UserStats> GetUserStats()
    {
        var users = await userRepository.GetAllAsync();

        return new UserStats
        {
            Total = users.Count(u => u.Permissions.Any(p =>
                p.Permission is UserPermissions.ADMIN or UserPermissions.USUARIO_COMUM)),
            Admins = users.Count(u => u.Permissions.Any(p => p.Permission == UserPermissions.ADMIN)),
            Active = users.Count(u => u.isActive == true)
        };
    }

    // No DashboardService.cs, adicione este método:
    public async Task<ICommandResult> GetOngStats(Guid ongId)
    {
        try
        {
            var ong = await ongRepository.GetByIdAsync(ongId);
            if (ong == null)
            {
                return new CommandResult(false, "ONG não encontrada", null);
            }

            var stats = new OngDashboardStats
            {
                Animals = await GetOngAnimalStats(ongId),
                Adoptions = await GetOngAdoptionStats(ongId),
            };

            return new CommandResult(true, "Estatísticas da ONG carregadas com sucesso", stats);
        }
        catch (Exception ex)
        {
            return new CommandResult(false, "Erro ao carregar estatísticas da ONG: " + ex.Message, null);
        }
    }

    private async Task<AnimalStats> GetOngAnimalStats(Guid ongId)
    {
        return await animalRepository.GetAnimalStatsByOngAsync(ongId);
    }

    private async Task<AdoptionStats> GetOngAdoptionStats(Guid ongId)
    {
        return await adopterRepository.GetAdoptionStatsByOngIdAsync(ongId);
    }

    private async Task<AnimalStats> GetAnimalStats()
    {
        return await animalRepository.GetAnimalStatsAsync();
    }

    private async Task<AdoptionStats> GetAdoptionStats()
    {
        return await adopterRepository.GetAdoptionStatsAsync();
    }

    private async Task<LostFoundStats> GetLostFoundStats()
    {
        return await lostFoundAnimalRepository.GetLostFoundStats();
    }
}
