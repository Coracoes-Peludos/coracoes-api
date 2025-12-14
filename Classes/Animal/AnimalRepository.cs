using CoracoesPeludos.Classes.Dashboard;
using CoracoesPeludos.Configs;
using CoracoesPeludos.Enums;

using Microsoft.EntityFrameworkCore;

namespace CoracoesPeludos.Classes.Animal;

public class AnimalRepository(CoracoesPeludosDbContext context) : IAnimalRepository
{
    public async Task<(List<AnimalClass> Items, int totalCount)> GetPaginatedAsync(
        int pageNumber,
        int pageSize,
        List<Guid>? ongIds,
        string? searchTerm = "",
        List<string>? species = null,
        List<string>? statuses = null,
        List<string>? ages = null,
        List<string>? sizes = null,
        List<string>? genders = null,
        List<string>? colors = null)
    {
        var query = context.Animals
            .Include(a => a.Files)
            .Include(a => a.Adopters)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(searchTerm))
        {
            searchTerm = searchTerm.ToLower();
            query = query.Where(a =>
                a.Name != null && a.Name.ToLower().Contains(searchTerm));
        }

        if (ongIds != null && ongIds.Count != 0)
        {
            query = query.Where(a => ongIds.Contains(a.OngId));
        }

        if (species != null && species.Count != 0)
        {
            query = query.Where(a => species.Contains(a.Species));
        }

        if (statuses != null && statuses.Count != 0)
        {
            query = query.Where(a => statuses.Contains(a.AdoptionStatus.ToString()));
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

        query = query.OrderBy(a => a.AdmissionDate);


        var totalCount = await query.CountAsync();

        var items = await query
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        return (items, totalCount);
    }

    public async Task<AnimalStats> GetAnimalStatsByOngAsync(Guid? ongId)
    {
        var query = context.Animals.AsQueryable();

        if (ongId != null)
        {
            query = query.Where(a => a.OngId == ongId);
        }

        return new AnimalStats
        {
            Total = await query.CountAsync(),
            Available = await query.CountAsync(a => a.AdoptionStatus == StatusAdocao.DISPONIVEL),
            Adopted = await query.CountAsync(a => a.AdoptionStatus == StatusAdocao.ADOTADO)
        };
    }

    public async Task<AnimalStats> GetAnimalStatsAsync()
    {
        var query = context.Animals.AsQueryable();

        return new AnimalStats
        {
            Total = await query.CountAsync(),
            Available = await query.CountAsync(a => a.AdoptionStatus == StatusAdocao.DISPONIVEL),
            Adopted = await query.CountAsync(a => a.AdoptionStatus == StatusAdocao.ADOTADO)
        };
    }

    public async Task<AnimalClass?> GetByIdAsync(Guid id)
    {
        var animal = await context.Animals
            .Include(a => a.Files)
            .Include(a => a.OngClass).ThenInclude(o => o.Phones)
            .Include(a => a.OngClass).ThenInclude(o => o.Socials)
            .Include(a => a.OngClass).ThenInclude(o => o.ProfilePicture)
            .Include(a => a.Adopters)
            .FirstOrDefaultAsync(a => a.Id == id);

        if (animal != null)
        {
            animal.Address = await context.Addresses
                .IgnoreQueryFilters()
                .FirstOrDefaultAsync(x => x.Id == animal.AddressId);
        }

        return animal;
    }

    public async Task<AnimalClass?> CreateAsync(Guid? ongId, AnimalClass animalClass)
    {
        var existingOng = await context.Organizations.FirstOrDefaultAsync(a => a.Id == ongId);
        if (existingOng == null)
        {
            return null;
        }

        animalClass.OngId = existingOng.Id;
        context.Animals.Add(animalClass);
        await context.SaveChangesAsync();
        return animalClass;
    }

    public async Task ChangeStatusAsync(Guid? id, StatusAdocao adoptionStatus)
    {
        if (id == null || id == Guid.Empty)
        {
            return;
        }

        var existingAnimal = await context.Animals.FindAsync(id);
        if (existingAnimal == null)
        {
            return;
        }

        existingAnimal.AdoptionStatus = adoptionStatus;

        await context.SaveChangesAsync();
    }


    public async Task<AnimalClass?> UpdateAsync(Guid? id, AnimalClass animalClass)
    {
        var existingAnimal = await context.Animals.FindAsync(id);

        if (existingAnimal == null)
        {
            return null;
        }

        existingAnimal.AddressId = animalClass.AddressId;
        existingAnimal.AdoptionStatus = animalClass.AdoptionStatus;
        existingAnimal.Name = animalClass.Name;
        existingAnimal.Breed = animalClass.Breed;
        existingAnimal.Species = animalClass.Species;
        existingAnimal.Gender = animalClass.Gender;
        existingAnimal.Size = animalClass.Size;
        existingAnimal.ApproximateAge = animalClass.ApproximateAge;
        existingAnimal.MainColor = animalClass.MainColor;
        existingAnimal.Neutered = animalClass.Neutered;
        existingAnimal.SpecialNeeds = animalClass.SpecialNeeds;
        existingAnimal.Description = animalClass.Description;
        existingAnimal.RabiesVaccination = animalClass.RabiesVaccination;
        existingAnimal.Deworming = animalClass.Deworming;
        existingAnimal.AdmissionDate = animalClass.AdmissionDate;
        existingAnimal.AdoptedDate = animalClass.AdoptedDate;

        await context.SaveChangesAsync();

        return existingAnimal;
    }

    public async Task<AnimalClass?> DeleteLogicalAsync(Guid id)
    {
        var existingAnimal = await context.Animals.FindAsync(id);
        if (existingAnimal == null)
        {
            return null;
        }

        existingAnimal.Excluded = true;

        await context.SaveChangesAsync();
        return existingAnimal;
    }
}
