using CoracoesPeludos.Classes.Dashboard;
using CoracoesPeludos.Configs;
using CoracoesPeludos.Enums;

using Microsoft.EntityFrameworkCore;

namespace CoracoesPeludos.Classes;

public class LostFoundAnimalRepository(CoracoesPeludosDbContext context) : ILostFoundAnimalRepository
{
    public async Task<(List<LostFoundAnimalClass> Items, int totalCount)> GetPaginatedAsync(
        int pageNumber,
        int pageSize,
        Guid? userId,
        string? searchTerm = "",
        List<string>? species = null,
        List<string>? statuses = null,
        List<string>? ages = null,
        List<string>? sizes = null,
        List<string>? genders = null,
        List<string>? colors = null)
    {
        var query = context.Set<LostFoundAnimalClass>()
            .Include(a => a.Photos)
            .Include(a => a.Address)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(searchTerm))
        {
            searchTerm = searchTerm.ToLower();
            query = query.Where(a =>
                a.Name != null && a.Name.ToLower().Contains(searchTerm));
        }

        if (userId != null)
        {
            query = query.Where(a => a.UserId == userId);
        }

        if (species != null && species.Count != 0)
        {
            query = query.Where(a => species.Contains(a.Species));
        }

        if (statuses != null && statuses.Count != 0)
        {
            query = query.Where(a => statuses.Contains(a.Status.ToString()));
        }

        if (ages != null && ages.Count != 0)
        {
            query = query.Where(a => ages.Contains(a.ApproximateAge));
        }

        if (sizes != null && sizes.Count != 0)
        {
            query = query.Where(a => sizes.Contains(a.Size));
        }

        if (genders != null && genders.Count != 0)
        {
            query = query.Where(a => genders.Contains(a.Gender.ToString()));
        }

        if (colors != null && colors.Count != 0)
        {
            query = query.Where(a => colors.Contains(a.MainColor));
        }


        var total = await query.CountAsync();

        var items = await query
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        return (items, total);
    }

    public async Task<LostFoundStats> GetLostFoundStats()
    {
        var query = context.LostFoundAnimals.AsQueryable();
        return new LostFoundStats
        {
            Total = await query.CountAsync(),

            Pending = await query.CountAsync(lf =>
                lf.Status == StatusAdocao.PERDIDO ||
                lf.Status == StatusAdocao.ENCONTRADO
            ),

            Resolved = await query.CountAsync(lf =>
                lf.Status == StatusAdocao.REUNIDO
            )
        };
    }

    public async Task<LostFoundAnimalClass?> GetByIdAsync(Guid id)
    {
        return await context.Set<LostFoundAnimalClass>()
            .Include(a => a.Address)
            .Include(a => a.Photos)
            .FirstOrDefaultAsync(a => a.Id == id);
    }

    public async Task<LostFoundAnimalClass?> CreateAsync(LostFoundAnimalClass entity)
    {
        context.Set<LostFoundAnimalClass>().Add(entity);
        await context.SaveChangesAsync();
        return entity;
    }

    public async Task ChangeStatusAsync(Guid id, StatusAdocao status)
    {
        var existing = await context.Set<LostFoundAnimalClass>().FindAsync(id);
        if (existing == null)
        {
            return;
        }

        existing.Status = status;
        if (status == StatusAdocao.ENCONTRADO)
        {
            existing.FoundDate = DateOnly.FromDateTime(DateTime.UtcNow);
        }

        await context.SaveChangesAsync();
    }

    public async Task<LostFoundAnimalClass?> UpdateAsync(Guid? id, LostFoundAnimalClass entity)
    {
        if (id == null || id == Guid.Empty)
        {
            return null;
        }

        var existing = await context.Set<LostFoundAnimalClass>().FindAsync(id);
        if (existing == null)
        {
            return null;
        }

        existing.Name = entity.Name ?? existing.Name;
        existing.Breed = entity.Breed ?? existing.Breed;
        existing.Species = entity.Species ?? existing.Species;
        existing.Gender = entity.Gender;
        existing.Size = entity.Size ?? existing.Size;
        existing.ApproximateAge = entity.ApproximateAge ?? existing.ApproximateAge;
        existing.MainColor = entity.MainColor ?? existing.MainColor;
        existing.Description = entity.Description ?? existing.Description;
        existing.LastSeenDate = entity.LastSeenDate;
        existing.AddressId = entity.AddressId;
        existing.ReporterName = entity.ReporterName ?? existing.ReporterName;
        existing.ReporterEmail = entity.ReporterEmail ?? existing.ReporterEmail;
        existing.ReporterPhone = entity.ReporterPhone ?? existing.ReporterPhone;
        existing.Status = entity.Status;
        existing.FoundDate = entity.FoundDate;

        await context.SaveChangesAsync();
        return existing;
    }

    public async Task<LostFoundAnimalClass?> DeleteLogicalAsync(Guid id)
    {
        var existing = await context.Set<LostFoundAnimalClass>().FindAsync(id);
        if (existing == null)
        {
            return null;
        }

        existing.Excluded = true;
        await context.SaveChangesAsync();
        return existing;
    }
}
