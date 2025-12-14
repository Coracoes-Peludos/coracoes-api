using CoracoesPeludos.Classes.Animal;
using CoracoesPeludos.Classes.Dashboard;
using CoracoesPeludos.Configs;
using CoracoesPeludos.Enums;

using Microsoft.EntityFrameworkCore;

namespace CoracoesPeludos.Classes.Adopter;

public class AdopterRepository(CoracoesPeludosDbContext context) : IAdopterRepository
{
    public async Task<(List<AdopterClass> Items, int TotalCount)> GetPaginatedAsync(
        int pageNumber,
        int pageSize,
        AdopterStatus? status,
        string searchTerm = "")
    {
        var query = context.Adopters
            .Include(x => x.Animal)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(searchTerm))
        {
            searchTerm = searchTerm.ToLower();
            query = query.Where(x =>
                x.Name.ToLower().Contains(searchTerm));
        }

        if (status != null)
        {
            query = query.Where(x =>
                x.Status == status);
        }

        query = query.OrderBy(x => x.Name);

        var totalCount = await query.CountAsync();

        var items = await query
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        return (items, totalCount);
    }

    public async Task<AdopterClass?> GetByIdAsync(Guid id)
    {
        return await context.Adopters
            .Include(x => x.Animal)
            .FirstOrDefaultAsync(a => a.Id == id);
    }

    public async Task<AdopterClass?> GetAdopterByIdAsync(Guid id)
    {
        return await context.Adopters
            .FirstOrDefaultAsync(x => x.Id == id && !x.Excluded);
    }

    public async Task<AdopterClass?> CreateAsync(Guid animalId, AdopterClass obj)
    {
        var animal = await context.Animals.FindAsync(animalId);

        if (animal == null)
        {
            return null;
        }

        obj.AnimalId = animalId;
        await context.Adopters.AddAsync(obj);
        await context.SaveChangesAsync();
        return obj;
    }

    public async Task<AdoptionStats> GetAdoptionStatsByOngIdAsync(Guid ongId)
    {
        var query = context.Adopters
            .Include(a => a.Animal)
            .Where(a => a.Animal != null && a.Animal.OngId == ongId && a.Excluded == false);

        return new AdoptionStats
        {
            Total = await query.CountAsync(),
            Pending = await query.CountAsync(a => a.Status == AdopterStatus.PENDENTE),
            Approved = await query.CountAsync(a => a.Status == AdopterStatus.APROVADO),
            Rejected = await query.CountAsync(a => a.Status == AdopterStatus.CANCELADO)
        };
    }

    public async Task<AdopterClass?> DeleteLogicalAsync(Guid id)
    {
        var existingAdopter = await context.Adopters.FindAsync(id);
        if (existingAdopter == null)
        {
            return null;
        }

        existingAdopter.Excluded = true;

        await context.SaveChangesAsync();
        return existingAdopter;
    }

    public async Task UpdateStatusAsync(AnimalClass animal, AdopterClass adopter)
    {
        context.Animals.Update(animal);
        context.Adopters.Update(adopter);

        await context.SaveChangesAsync();
    }

    public async Task<AdopterClass?> GetAdopterByAnimalId(Guid animalId)
    {
        return await context.Adopters
            .FirstOrDefaultAsync(x => x.AnimalId == animalId);
    }

    public async Task<AdopterClass?> UpdateAsync(AdopterClass adopter)
    {
        context.Adopters.Update(adopter);
        await context.SaveChangesAsync();
        return adopter;
    }

    public async Task<AdoptionStats> GetAdoptionStatsAsync()
    {
        var query = context.Adopters.AsQueryable();

        return new AdoptionStats
        {
            Total = await query.CountAsync(),
            Pending = await query.CountAsync(a => a.Status == AdopterStatus.PENDENTE),
            Approved = await query.CountAsync(a => a.Status == AdopterStatus.APROVADO),
            Rejected = await query.CountAsync(a => a.Status == AdopterStatus.CANCELADO)
        };
    }
}
