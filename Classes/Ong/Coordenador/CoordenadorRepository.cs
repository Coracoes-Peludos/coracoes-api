using CoracoesPeludos.Classes.Ong.Commands;
using CoracoesPeludos.Classes.Phone;
using CoracoesPeludos.Configs;
using CoracoesPeludos.Enums;

using Microsoft.EntityFrameworkCore;

namespace CoracoesPeludos.Classes.Ong.Coordenador;

public class CoordenadorRepository(
    CoracoesPeludosDbContext context,
    IPhoneRepository phoneRepository
) : ICoordenadorRepository
{
    public async Task<CoordenadorClass?> GetByIdAsync(Guid id)
    {
        return await context.Coordenadores
            .Include(c => c.Phone)
            .Include(c => c.Ong)
            .FirstOrDefaultAsync(c => c.Id == id);
    }

    public async Task<IEnumerable<CoordenadorClass>> GetAllAsync()
    {
        return await context.Coordenadores
            .Include(c => c.Phone)
            .Include(c => c.Ong)
            .ToListAsync();
    }

    public async Task<CoordenadorClass> CreateByCommand(CoordenadorCommand coordenador, OngClass ong)
    {
        var coordenadorEntity = new CoordenadorClass
        {
            Name = coordenador.Name,
            Email = coordenador.Email,
            Ong = ong,
            OngId = ong.Id,
            Phone = new PhoneClass
            {
                Number = coordenador.Tel,
                IsWhatsapp = coordenador.IsWhatsapp,
                Label = EntityTypeEnum.COORDENADOR
            }
        };
        await CreateAsync(coordenadorEntity);
        return coordenadorEntity;
    }

    public async Task<CoordenadorClass> UpdateByCommand(CoordenadorCommand coordenador)
    {
        var existing = await context.Coordenadores
            .Include(c => c.Phone)
            .FirstOrDefaultAsync(c => c.Id == coordenador.Id);

        if (existing == null)
        {
            throw new InvalidOperationException($"Nenhum coordenador encontrado!");
        }

        existing.Name = coordenador.Name;
        existing.Email = coordenador.Email;

        if (existing.Phone == null)
        {
            existing.Phone = new PhoneClass
            {
                Number = coordenador.Tel,
                IsWhatsapp = coordenador.IsWhatsapp,
                Label = EntityTypeEnum.COORDENADOR
            };
        }
        else
        {
            existing.Phone.Number = coordenador.Tel;
            existing.Phone.IsWhatsapp = coordenador.IsWhatsapp;
        }

        await UpdateAsync(existing);
        return existing;
    }

    public async Task CreateAsync(CoordenadorClass coordenador)
    {
        await context.Coordenadores.AddAsync(coordenador);
        await context.SaveChangesAsync();
    }


    public async Task UpdateAsync(CoordenadorClass coordenador)
    {
        context.Coordenadores.Update(coordenador);
        await context.SaveChangesAsync();
    }

    public async Task DeleteAsync(Guid id)
    {
        var coordenador = await GetByIdAsync(id);
        if (coordenador != null)
        {
            coordenador.Excluded = true;
            context.Coordenadores.Update(coordenador);
            await context.SaveChangesAsync();
        }
    }
}
