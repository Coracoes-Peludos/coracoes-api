using CoracoesPeludos.Classes.Ong.Commands;
using CoracoesPeludos.Classes.Ong.Dtos;
using CoracoesPeludos.Enums;

namespace CoracoesPeludos.Classes.Ong;

public interface IOngRepository
{
    Task<OngClass?> GetByIdAsync(Guid id);
    Task<OngClass?> GetOngWithUser(Guid id);
    Task<OngClass> CreateAsync(OngClass ong);
    Task<OngClass?> UpdateAsync(Guid id, OngDataCommand ong);
    Task EnableDisableOngStatusAsync(OngClass ong, bool isActive);
    Task<OngClass?> DeleteLogicalAsync(OngClass ong);
    Task<List<OngDto>> GetAllAsync();

    Task<(List<OngClass> Items, int TotalCount)> GetPaginatedAsync(
        int pageNumber,
        int pageSize,
        StatusCadastroOng? status,
        string searchTerm = "",
        string sortBy = "Name",
        bool sortDescending = false
    );

    Task<List<OngAddressDto>> GetAllOngAddressesAsync();
    Task<List<OngAddressDto>> GetAllOngAddressesByOngIdAsync(Guid ongId);
    Task<List<OngClass>> GetActiveOngsWithAvailablePetsAsync();
    Task<OngClass?> UpdateStatusAsync(Guid id, StatusCadastroOng status, string? observation = null);
    Task<OngClass?> RejectOngAsync(Guid id, string reason);
}
