using CoracoesPeludos.Classes.Address.Commands;
using CoracoesPeludos.Configs;
using CoracoesPeludos.Enums;

using Microsoft.EntityFrameworkCore;

namespace CoracoesPeludos.Classes.Address;

public class AddressRepository(CoracoesPeludosDbContext context) : IAddressRepository
{
    public async Task<AddressClass?> GetByIdAsync(Guid id)
    {
        return await context.Addresses
            .FirstOrDefaultAsync(x => x.Id == id);
    }

    public async Task CreateOrUpdateByCommand(List<AddressCommand> cmdAddress, Guid entityId, EntityTypeEnum entityType)
    {
        var existingAddresses = await context.Addresses
            .Where(a =>
                (entityType == EntityTypeEnum.ONG && a.OngId == entityId) ||
                (entityType == EntityTypeEnum.ADOTANTE && a.AdopterId == entityId ||
                 entityType == EntityTypeEnum.FILIAL_ONG && a.OngBranchesId == entityId)
            )
            .ToListAsync();

        foreach (var cmd in cmdAddress)
        {
            var existing = existingAddresses.FirstOrDefault(a => a.Id == cmd.Id);

            if (existing != null)
            {
                existing.Cep = cmd.Cep;
                existing.Uf = cmd.Uf;
                existing.NoNumero = cmd.NoNumero;
                existing.City = cmd.Cidade;
                existing.Neighborhood = cmd.Bairro;
                existing.Street = cmd.Logradouro;
                existing.Number = cmd.NoNumero ? "S/N" : cmd.Numero ?? "";
                existing.Complement = cmd.Complemento;
                existing.Geo = cmd.Geo;
            }
            else
            {
                var newAddress = new AddressClass
                {
                    Id = Guid.NewGuid(),
                    Cep = cmd.Cep,
                    Uf = cmd.Uf,
                    NoNumero = cmd.NoNumero,
                    City = cmd.Cidade,
                    Neighborhood = cmd.Bairro,
                    Street = cmd.Logradouro,
                    Number = cmd.NoNumero ? "S/N" : cmd.Numero ?? "",
                    Complement = cmd.Complemento,
                    Geo = cmd.Geo,
                    OngId = entityType == EntityTypeEnum.ONG ? entityId : (Guid?)null,
                    AdopterId = entityType == EntityTypeEnum.ADOTANTE ? entityId : (Guid?)null,
                    OngBranchesId = entityType == EntityTypeEnum.FILIAL_ONG ? entityId : (Guid?)null
                };

                await context.Addresses.AddAsync(newAddress);
            }
        }

        var toRemove = existingAddresses
            .Where(a => cmdAddress.All(cmd => cmd.Id != a.Id))
            .ToList();

        if (toRemove.Count != 0)
        {
            context.Addresses.RemoveRange(toRemove);
        }

        await context.SaveChangesAsync();
    }


    public async Task<AddressClass> CreateByCommand(AddressCommand cmd, Guid entityId, EntityTypeEnum entityType)
    {
        var newAddress = new AddressClass
        {
            Id = Guid.NewGuid(),
            Cep = cmd.Cep,
            Uf = cmd.Uf,
            NoNumero = cmd.NoNumero,
            City = cmd.Cidade,
            Neighborhood = cmd.Bairro,
            Street = cmd.Logradouro,
            Number = cmd.NoNumero ? "S/N" : cmd.Numero ?? "",
            Complement = cmd.Complemento,
            Geo = cmd.Geo,
            OngId = entityType == EntityTypeEnum.ONG ? entityId : null,
            AdopterId = entityType == EntityTypeEnum.ADOTANTE ? entityId : null
        };

        await context.Addresses.AddAsync(newAddress);
        await context.SaveChangesAsync();

        return newAddress;
    }


    public async Task<AddressClass> CreateAsync(AddressClass obj)
    {
        context.Addresses.Add(obj);
        await context.SaveChangesAsync();
        return obj;
    }

    public async Task<AddressClass?> CreateWithEntityAsync(Guid? entityId, AddressClass obj)
    {
        var entity = await context.Organizations.FirstOrDefaultAsync(e => e.Id == entityId);
        if (entity == null)
        {
            return null;
        }

        await context.Addresses.AddAsync(obj);
        await context.SaveChangesAsync();
        return obj;
    }


    public async Task<AddressClass?> UpdateAsync(Guid? id, AddressClass obj)
    {
        var existingAddress = await context.Addresses.FindAsync(id);
        if (existingAddress == null)
        {
            return null;
        }

        context.Entry(existingAddress).CurrentValues.SetValues(obj);
        await context.SaveChangesAsync();

        return existingAddress;
    }

    public async Task<AddressClass?> DeleteLogicalAsync(Guid id, string updatedBy = "")
    {
        var existingAddress = await context.Addresses.FindAsync(id);
        if (existingAddress == null)
        {
            return null;
        }

        existingAddress.Excluded = true;
        existingAddress.Updated = DateTime.Now;
        existingAddress.UpdateBy = updatedBy;

        await context.SaveChangesAsync();
        return existingAddress;
    }
}
