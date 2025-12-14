using CoracoesPeludos.Classes.Dashboard;
using CoracoesPeludos.Enums;

namespace CoracoesPeludos.Classes;

public interface ILostFoundAnimalRepository
{
    Task<(List<LostFoundAnimalClass> Items, int totalCount)> GetPaginatedAsync(
        int pageNumber,
        int pageSize,
        Guid? userId,
        string? searchTerm = "",
        List<string>? species = null,
        List<string>? statuses = null,
        List<string>? ages = null,
        List<string>? sizes = null,
        List<string>? genders = null,
        List<string>? colors = null
    );

    Task<LostFoundAnimalClass?> GetByIdAsync(Guid id);
    Task<LostFoundAnimalClass?> CreateAsync(LostFoundAnimalClass entity);
    Task ChangeStatusAsync(Guid id, StatusAdocao status);
    Task<LostFoundAnimalClass?> UpdateAsync(Guid? id, LostFoundAnimalClass entity);
    Task<LostFoundAnimalClass?> DeleteLogicalAsync(Guid id);
    Task<LostFoundStats> GetLostFoundStats();
}
