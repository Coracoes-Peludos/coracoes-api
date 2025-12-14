using CoracoesPeludos.Classes.Email;
using CoracoesPeludos.Classes.Phone;
using CoracoesPeludos.Configs;

using Microsoft.EntityFrameworkCore;

namespace CoracoesPeludos.Classes.User;

public class UserRepository(
    CoracoesPeludosDbContext context,
    IConfiguration configuration,
    IEmailService emailService
) : IUserRepository
{
    public async Task<(List<UserClass> Items, int totalCount)> GetPaginatedAsync(
        int pageNumber,
        int pageSize,
        string? searchTerm = "",
        List<string>? permissions = null,
        List<Guid>? ongIds = null,
        bool? isActive = null,
        List<string>? emailDomains = null,
        string sortBy = "CreatedAt",
        bool sortDescending = true)
    {
        var query = context.Users
            .Include(u => u.Permissions)
            .Include(u => u.Phone)
            .Include(u => u.Ong)
            .ThenInclude(u => u.ProfilePicture)
            .AsQueryable();

        // Filtro por termo de busca
        if (!string.IsNullOrWhiteSpace(searchTerm))
        {
            searchTerm = searchTerm.ToLower();
            query = query.Where(u =>
                (u.Name != null && u.Name.ToLower().Contains(searchTerm)) ||
                (u.Email != null && u.Email.ToLower().Contains(searchTerm)) ||
                (u.Ong != null && u.Ong.Name != null && u.Ong.Name.ToLower().Contains(searchTerm)) ||
                (u.Phone != null && u.Phone.Number != null && u.Phone.Number.Contains(searchTerm)));
        }

        // Filtro por permissões
        if (permissions is { Count: > 0 })
        {
            query = query.Where(u => u.Permissions.Any(p => permissions.Contains(p.Permission.ToString())));
        }
        else
        {
            query = query.Where(u => u.Permissions.Any(p =>
                p.Permission.ToString() == "USUARIO_COMUM" ||
                p.Permission.ToString() == "ADMIN"));
        }

        // Filtro por ONG
        if (ongIds is { Count: > 0 })
        {
            query = query.Where(u => u.OngId.HasValue && ongIds.Contains(u.OngId.Value));
        }

        // Filtro por status ativo/inativo
        if (isActive.HasValue)
        {
            query = query.Where(u => u.isActive == isActive.Value);
        }

        // Filtro por domínio de email
        if (emailDomains is { Count: > 0 })
        {
            query = query.Where(u => emailDomains.Any(domain => u.Email.EndsWith("@" + domain)));
        }

        // Ordenação
        query = sortBy?.ToLower() switch
        {
            "name" => sortDescending
                ? query.OrderByDescending(u => u.Name)
                : query.OrderBy(u => u.Name),
            "email" => sortDescending
                ? query.OrderByDescending(u => u.Email)
                : query.OrderBy(u => u.Email),
            "createdat" => sortDescending
                ? query.OrderByDescending(u => u.Created)
                : query.OrderBy(u => u.Created),
            "updatedat" => sortDescending
                ? query.OrderByDescending(u => u.Updated)
                : query.OrderBy(u => u.Updated),
            _ => sortDescending
                ? query.OrderByDescending(u => u.Created)
                : query.OrderBy(u => u.Created)
        };

        var totalCount = await query.CountAsync();

        var items = await query
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        return (items, totalCount);
    }


    public async Task<UserClass> CreateAsync(UserClass obj)
    {
        context.Users.Add(obj);
        await context.SaveChangesAsync();
        return obj;
    }

    public async Task<UserClass?> GetByIdAsync(Guid id)
    {
        return await context.Users.FirstOrDefaultAsync(x => x.Id == id);
    }

    public async Task<UserClass?> GetByEmail(string email)
    {
        return await context.Users
            .Include(u => u.Permissions)
            .Include(u => u.Phone)
            .FirstOrDefaultAsync(x => x.Email == email);
    }

    public async Task<bool> AnyUserExists()
    {
        return await context.Users.AnyAsync();
    }

    public async Task<List<UserClass>> GetAllAsync()
    {
        return await context.Users
            .Include(u => u.Permissions)
            .Include(u => u.Phone)
            .ToListAsync();
    }


    public async Task<UserClass?> UpdateAsync(UserClass obj)
    {
        var existing = await context.Users
            .Include(u => u.Permissions)
            .Include(u => u.Phone)
            .FirstOrDefaultAsync(x => x.Id == obj.Id);

        if (existing == null)
        {
            return null;
        }

        existing.Name = obj.Name;
        existing.Email = obj.Email;
        existing.Password = obj.Password;
        existing.OngId = obj.OngId;
        existing.FirstAccessCode = obj.FirstAccessCode;
        existing.isActive = obj.isActive;

        if (obj.Phone != null)
        {
            if (existing.Phone == null)
            {
                existing.Phone = new PhoneClass
                {
                    Number = obj.Phone.Number,
                    Label = obj.Phone.Label,
                    IsWhatsapp = obj.Phone.IsWhatsapp
                };
            }
            else
            {
                existing.Phone.Number = obj.Phone.Number;
                existing.Phone.Label = obj.Phone.Label;
                existing.Phone.IsWhatsapp = obj.Phone.IsWhatsapp;
            }
        }

        if (obj.Permissions?.Count > 0)
        {
            // Evita recriar se forem as mesmas
            var newPerms = obj.Permissions
                .Select(p => p.Permission)
                .ToHashSet();

            var existingPerms = existing.Permissions
                .Select(p => p.Permission)
                .ToHashSet();

            if (!newPerms.SetEquals(existingPerms))
            {
                existing.Permissions.Clear();

                foreach (var perm in newPerms)
                {
                    existing.Permissions.Add(new UserPermission
                    {
                        UserId = existing.Id,
                        Permission = perm
                    });
                }
            }
        }

        await context.SaveChangesAsync();

        return existing;
    }

    public async Task<UserClass?> GetByPasswordResetToken(string token)
    {
        return await context.Users
            .FirstOrDefaultAsync(x =>
                x.PasswordResetToken == token &&
                x.PasswordResetTokenExpires > DateTime.UtcNow);
    }

    public async Task<bool> UpdatePasswordResetToken(Guid userId, string token, DateTime expires)
    {
        var user = await context.Users.FirstOrDefaultAsync(x => x.Id == userId);
        if (user == null)
        {
            return false;
        }

        user.PasswordResetToken = token;
        user.PasswordResetTokenExpires = expires;
        await context.SaveChangesAsync();

        // Construir URL de reset
        var baseUrl = configuration["Urls:FrontendUrl"];
        var resetLink =
            $"{baseUrl}/reset-password?token={Uri.EscapeDataString(token)}&email={Uri.EscapeDataString(user.Email)}";

        // Enviar email
        await emailService.SendPasswordResetEmailAsync(
            to: user.Email!,
            nome: user.Name!,
            resetToken: token,
            resetLink: resetLink
        );
        return true;
    }

    public async Task<bool> ResetPassword(Guid userId, string newPassword)
    {
        var user = await context.Users.FirstOrDefaultAsync(x => x.Id == userId);
        if (user == null)
        {
            return false;
        }

        user.Password = BCrypt.Net.BCrypt.HashPassword(newPassword);
        user.PasswordResetToken = null;
        user.PasswordResetTokenExpires = null;

        await context.SaveChangesAsync();
        return true;
    }
}
