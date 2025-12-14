using CoracoesPeludos.Classes.Adopter;
using CoracoesPeludos.Classes.Dashboard;
using CoracoesPeludos.Enums;

namespace CoracoesPeludos.Classes.Animal;

public interface IAnimalRepository
{
    Task<AnimalClass?> GetByIdAsync(Guid id);
    Task<AnimalClass?> CreateAsync(Guid? ondId, AnimalClass animalClass);
    Task<AnimalClass?> UpdateAsync(Guid? id, AnimalClass animalClass);
    Task<AnimalClass?> DeleteLogicalAsync(Guid id);
    Task ChangeStatusAsync(Guid? id, StatusAdocao adoptionStatus);
    Task<AnimalStats> GetAnimalStatsByOngAsync(Guid? ongId);
    Task<AnimalStats> GetAnimalStatsAsync();
    Task<(List<AnimalClass> Items, int totalCount)> GetPaginatedAsync(
        int pageNumber,
        int pageSize,
        List<Guid>? ongIds,
        string? searchTerm = "",
        List<string>? species = null,
        List<string>? statuses = null,
        List<string>? ages = null,
        List<string>? sizes = null,
        List<string>? genders = null,
        List<string>? colors = null);
}
