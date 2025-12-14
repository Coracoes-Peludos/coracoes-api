using CoracoesPeludos.Classes.Adopter.Dtos;
using CoracoesPeludos.Classes.Animal;
using CoracoesPeludos.Classes.Dashboard;
using CoracoesPeludos.Enums;

namespace CoracoesPeludos.Classes.Adopter;

public interface IAdopterRepository
{
    Task<(List<AdopterClass> Items, int TotalCount)> GetPaginatedAsync(
        int pageNumber,
        int pageSize,
        AdopterStatus? status,
        string searchTerm = "");
    Task<AdopterClass?> CreateAsync(Guid animalId, AdopterClass obj);
    Task<AdopterClass?> GetByIdAsync(Guid id);
    Task<AdopterClass?> DeleteLogicalAsync(Guid id);
    Task<AdopterClass?> GetAdopterByIdAsync(Guid id);
    Task UpdateStatusAsync(AnimalClass animal, AdopterClass adopter);
    Task<AdopterClass?> GetAdopterByAnimalId(Guid animalId);
    Task<AdopterClass?> UpdateAsync(AdopterClass adopter);
    Task<AdoptionStats> GetAdoptionStatsAsync();
    Task<AdoptionStats> GetAdoptionStatsByOngIdAsync(Guid ongId);
}
