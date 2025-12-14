using CoracoesPeludos.Classes.Email;
using CoracoesPeludos.Classes.Ong.Commands;
using CoracoesPeludos.Classes.Ong.Dtos;
using CoracoesPeludos.Configs;
using CoracoesPeludos.Enums;

using Microsoft.EntityFrameworkCore;

namespace CoracoesPeludos.Classes.Ong;

public class OngRepository(CoracoesPeludosDbContext context, IEmailService emailService) : IOngRepository
{
    public async Task<OngClass?> GetByIdAsync(Guid id)
    {
        return await context.Organizations
            .Include(o => o.Coordenador)
            .ThenInclude(c => c.Phone)
            .Include(o => o.Phones)
            .Include(o => o.Addresses)
            .Include(o => o.Socials)
            .Include(o => o.ProfilePicture)
            .Include(o => o.Branches)
            .ThenInclude(b => b.Addresses)
            .Include(o => o.Branches)
            .ThenInclude(b => b.Phones)
            .Include(o => o.Branches)
            .ThenInclude(b => b.Socials)
            .FirstOrDefaultAsync(o => o.Id == id);
    }

    public async Task<OngClass?> GetOngWithUser(Guid id)
    {
        return await context.Organizations
            .Include(o => o.Coordenador)
            .ThenInclude(c => c.Phone)
            .Include(o => o.Phones)
            .Include(o => o.Addresses)
            .Include(o => o.Socials)
            .Include(o => o.Files)
            .Include(o => o.User)
            .FirstOrDefaultAsync(o => o.Id == id);
    }

    public async Task<(List<OngClass> Items, int TotalCount)> GetPaginatedAsync(
        int pageNumber,
        int pageSize,
        StatusCadastroOng? status,
        string searchTerm = "",
        string sortBy = "Name",
        bool sortDescending = false)
    {
        var query = context.Organizations
            .Include(o => o.Coordenador)
            .Include(o => o.Phones)
            .Include(o => o.Addresses)
            .Include(o => o.Socials)
            .Include(o => o.Files)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(searchTerm))
        {
            searchTerm = searchTerm.ToLower();
            query = query.Where(o =>
                o.Name.ToLower().Contains(searchTerm));
        }

        if (status != null)
        {
            query = query.Where(o =>
                o.Status == status);
        }

        query = sortBy.ToLower() switch
        {
            "name" => sortDescending ? query.OrderByDescending(o => o.Name) : query.OrderBy(o => o.Name),
            "email" => sortDescending ? query.OrderByDescending(o => o.Email) : query.OrderBy(o => o.Email),
            "coordenadorname" => sortDescending
                ? query.OrderByDescending(o => o.Coordenador.Name)
                : query.OrderBy(o => o.Coordenador.Name),
            "created" => sortDescending
                ? query.OrderByDescending(o => o.DateCreated)
                : query.OrderBy(o => o.DateCreated),
            "status" => sortDescending ? query.OrderByDescending(o => o.Status) : query.OrderBy(o => o.Status),
            _ => sortDescending ? query.OrderByDescending(o => o.Name) : query.OrderBy(o => o.Name)
        };

        var totalCount = await query.CountAsync();

        var items = await query
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        return (items, totalCount);
    }

    public async Task<List<OngClass>> GetActiveOngsWithAvailablePetsAsync()
    {
        return await context.Organizations
            .Where(o => o.Status == StatusCadastroOng.ATIVO)
            .Where(o => context.Animals
                .Any(a => a.OngId == o.Id &&
                          (a.AdoptionStatus == StatusAdocao.DISPONIVEL ||
                           a.AdoptionStatus == StatusAdocao.EMPROCESSO) &&
                          !a.Excluded))
            .OrderBy(o => o.Name)
            .ToListAsync();
    }

    public async Task<List<OngDto>> GetAllAsync()
    {
        var ongListWithIncludes = await context.Organizations
            .Include(o => o.Coordenador)
            .Include(o => o.Phones)
            .Include(o => o.Addresses)
            .Include(o => o.Socials)
            .Include(o => o.Files)
            .ToListAsync();

        var ongDtos = ongListWithIncludes.Select(ong => new OngDto
        {
            Ong = ong,
            Phones = ong.Phones.ToList(),
            Files = ong.Files.ToList(),
            Addresses = ong.Addresses.ToList()
        }).ToList();

        return ongDtos;
    }

    public async Task<OngClass> CreateAsync(OngClass ongClass)
    {
        context.Organizations.Add(ongClass);
        await context.SaveChangesAsync();
        return ongClass;
    }

    public async Task<OngClass?> UpdateAsync(Guid id, OngDataCommand ongDto)
    {
        var ong = await context.Organizations
            .FirstOrDefaultAsync(o => o.Id == id);

        if (ong == null)
        {
            return null;
        }

        ong.Name = ongDto.Name;
        ong.Email = ongDto.Email;
        ong.Description = ongDto.Description;
        ong.Status = ongDto.StepProgress == 4 ? StatusCadastroOng.ATIVO : ongDto.Status;
        ong.CompletedCad = ongDto.CompletedCad;
        ong.StepProgress = ongDto.StepProgress;
        ong.HasBranches = ongDto.HasBranches;

        if (ongDto.ProfilePictureId != null)
        {
            ong.ProfilePictureId = ongDto.ProfilePictureId;
        }

        await context.SaveChangesAsync();
        return ong;
    }

    public async Task<OngClass?> UpdateStatusAsync(Guid id, StatusCadastroOng status, string? observation = null)
    {
        var ong = await context.Organizations.FindAsync(id);
        if (ong == null)
        {
            return null;
        }

        ong.Status = status;
        ong.Observation = observation;

        await context.SaveChangesAsync();
        return ong;
    }

    public async Task<OngClass?> RejectOngAsync(Guid id, string reason)
    {
        var ong = await context.Organizations.FindAsync(id);
        if (ong == null)
        {
            return null;
        }

        ong.Status = StatusCadastroOng.RECUSADO;
        ong.InactiveReason = reason;

        await context.SaveChangesAsync();
        return ong;
    }


    public async Task EnableDisableOngStatusAsync(OngClass ong, bool isActive)
    {
        context.Entry(ong).State = EntityState.Modified;
        await context.SaveChangesAsync();

        if (isActive)
        {
            await emailService.SendOngEnableEmailAsync(ong.Email, ong.Name);
        }
        else if (!string.IsNullOrWhiteSpace(ong.InactiveReason))
        {
            await emailService.SendOngDisableEmailAsync(ong.Email, ong.Name, ong.InactiveReason);
        }
    }

    public async Task<OngClass?> DeleteLogicalAsync(OngClass ong)
    {
        context.Organizations.Update(ong);
        await context.SaveChangesAsync();
        return ong;
    }

    public async Task<List<OngAddressDto>> GetAllOngAddressesAsync()
    {
        var ongAddresses = await context.Addresses
            .Where(a => a.Ong != null && a.Ong.Status == StatusCadastroOng.ATIVO)
            .Select(a => new OngAddressDto
            {
                Id = a.Id,
                Cep = a.Cep,
                Uf = a.Uf,
                NoNumero = a.NoNumero,
                City = a.City,
                Neighborhood = a.Neighborhood,
                Street = a.Street,
                Number = a.Number,
                Complement = a.Complement,
                Geo = a.Geo
            })
            .ToListAsync();

        return ongAddresses;
    }

    public async Task<List<OngAddressDto>> GetAllOngAddressesByOngIdAsync(Guid ongId)
    {
        var mainOngAddresses = context.Addresses
            .Where(a => a.OngId == ongId);
        var branchAddresses = context.OngBranches
            .Where(b => b.OngId == ongId && b.Active)
            .SelectMany(b => b.Addresses);
        var allAddressesQuery = mainOngAddresses
            .Union(branchAddresses)
            .Select(a => new OngAddressDto
            {
                Id = a.Id,
                Cep = a.Cep,
                Uf = a.Uf,
                NoNumero = a.NoNumero,
                City = a.City,
                Neighborhood = a.Neighborhood,
                Street = a.Street,
                Number = a.Number,
                Complement = a.Complement,
                Geo = a.Geo
            });

        return await allAddressesQuery.ToListAsync();
    }
}
