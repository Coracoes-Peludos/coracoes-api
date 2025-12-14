using CoracoesPeludos.Classes.Phone.Commands;
using CoracoesPeludos.Configs;
using CoracoesPeludos.Enums;

using Microsoft.EntityFrameworkCore;

namespace CoracoesPeludos.Classes.Phone;

public class PhoneRepository(CoracoesPeludosDbContext context) : IPhoneRepository
{
    public async Task<PhoneClass?> CreateAsync(PhoneClass obj)
    {
        context.Phones.Add(obj);
        await context.SaveChangesAsync();
        return obj;
    }

    public async Task<PhoneClass?> CreateWithEntityAsync(Guid? entityId, PhoneClass obj)
    {
        var entity = await context.Organizations.FirstOrDefaultAsync(e => e.Id == entityId);
        if (entity == null)
        {
            return null;
        }

        await context.Phones.AddAsync(obj);
        await context.SaveChangesAsync();
        return obj;
    }

    public async Task<PhoneClass?> GetByIdAsync(Guid id)
    {
        return await context.Phones
            .FirstOrDefaultAsync(x => x.Id == id);
    }

    public async Task<PhoneClass?> UpdateAsync(Guid? id, PhoneClass obj)
    {
        var existingPhone = await context.Phones.FindAsync(id);
        if (existingPhone == null)
        {
            return null;
        }

        context.Entry(existingPhone).CurrentValues.SetValues(obj);
        await context.SaveChangesAsync();

        return existingPhone;
    }

    public async Task<PhoneClass> DeleteLogicalAsync(Guid id, string updatedBy = "")
    {
        var existingPhone = await context.Phones.FindAsync(id);
        if (existingPhone == null)
        {
            return null!;
        }

        existingPhone.Excluded = true;
        existingPhone.Updated = DateTime.Now;
        existingPhone.UpdateBy = updatedBy;

        await context.SaveChangesAsync();
        return existingPhone;
    }

    public async Task CreateOrUpdateByCommand(List<PhoneCommand> cmdPhones, Guid entityId, EntityTypeEnum entityType)
    {
        var existingPhones = await context.Phones
            .Where(x =>
                (entityType == EntityTypeEnum.ONG && x.OngId == entityId) ||
                (entityType == EntityTypeEnum.FILIAL_ONG && x.OngBranchesId == entityId) ||
                (entityType == EntityTypeEnum.ADOTANTE && x.AdopterId == entityId))
            .ToListAsync();
        foreach (var cmd in cmdPhones)
        {
            var existing = cmd.Id != null ? existingPhones.FirstOrDefault(x => x.Id == cmd.Id) : null;

            if (existing != null)
            {
                existing.Number = cmd.Number;
                existing.Label = entityType;
                existing.IsWhatsapp = cmd.IsWhatsapp;
            }
            else
            {
                var phone = new PhoneClass
                {
                    OngId = entityType == EntityTypeEnum.ONG ? entityId : (Guid?)null,
                    AdopterId = entityType == EntityTypeEnum.ADOTANTE ? entityId : (Guid?)null,
                    OngBranchesId = entityType == EntityTypeEnum.FILIAL_ONG ? entityId : (Guid?)null,
                    Number = cmd.Number,
                    Label = cmd.Label,
                    IsWhatsapp = cmd.IsWhatsapp,
                };
                await context.Phones.AddAsync(phone);
            }
        }

        var toRemove = existingPhones
            .Where(ep => cmdPhones.All(cp => cp.Id != ep.Id))
            .ToList();

        foreach (var phone in toRemove)
        {
            phone.Excluded = true;
        }

        await context.SaveChangesAsync();
    }
}
