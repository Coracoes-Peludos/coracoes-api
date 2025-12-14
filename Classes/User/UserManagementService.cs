using CoracoesPeludos.Classes.Email;
using CoracoesPeludos.Classes.Ong;
using CoracoesPeludos.Classes.Phone;
using CoracoesPeludos.Classes.User.DTO;
using CoracoesPeludos.Configs;
using CoracoesPeludos.Enums;
using CoracoesPeludos.Shared.Commands;

using Microsoft.EntityFrameworkCore;

namespace CoracoesPeludos.Classes.User;

public interface IUserManagementService
{
    Task<ICommandResult> CreateUser(CreateUserDto dto);
    Task<ICommandResult> UpdateUser(UpdateUserDto dto);
    Task<ICommandResult> UpdatePermissions(UpdateUserPermissionsDto dto);
    Task<ICommandResult> ToggleUserStatus(ToggleUserStatusDto dto);
    Task<ICommandResult> DeleteUser(Guid userId);
    Task<ICommandResult> GetUserById(Guid userId);
    Task<ICommandResult> GetAllUsers(UserFilterDto filter);
    Task<ICommandResult> ResendWelcomeEmail(Guid userId);
}

public class UserManagementService(
    IUserRepository userRepository,
    IOngRepository ongRepository,
    IEmailService emailService,
    CoracoesPeludosDbContext context,
    ILogger<UserManagementService> logger)
    : IUserManagementService
{
    public async Task<ICommandResult> CreateUser(CreateUserDto dto)
    {
        try
        {
            // Verifica se email já existe
            var existingUser = await userRepository.GetByEmail(dto.Email!);
            if (existingUser != null)
            {
                return new CommandResult(false, "E-mail já está em uso.");
            }

            // Verifica ONG se fornecida
            if (dto.OngId.HasValue)
            {
                var ong = await ongRepository.GetByIdAsync(dto.OngId.Value);
                if (ong == null)
                {
                    return new CommandResult(false, "ONG não encontrada.");
                }
            }

            // Cria usuário
            var user = new UserClass
            {
                Id = Guid.NewGuid(),
                Name = dto.Name,
                Email = dto.Email,
                isActive = dto.IsActive,
                OngId = dto.OngId
            };

            // Define senha (se não for fornecida, gera código de primeiro acesso)
            if (!string.IsNullOrEmpty(dto.Password))
            {
                user.Password = BCrypt.Net.BCrypt.HashPassword(dto.Password);
            }
            else
            {
                user.FirstAccessCode = GenerateFirstAccessCode();
            }

            // Adiciona permissões
            user.Permissions = dto.Permissions.Select(p => new UserPermission
            {
                Id = Guid.NewGuid(),
                UserId = user.Id,
                Permission = p,
            }).ToList();

            // Adiciona telefone se fornecido
            if (!string.IsNullOrEmpty(dto.PhoneNumber))
            {
                user.Phone = new PhoneClass
                {
                    Id = Guid.NewGuid(),
                    UserId = user.Id,
                    Number = dto.PhoneNumber,
                    IsWhatsapp = dto.IsWhatsapp,
                    Label = EntityTypeEnum.LOST_FOUND
                };
            }

            await userRepository.CreateAsync(user);

            // Envia email de boas-vindas se solicitado
            if (dto.SendWelcomeEmail)
            {
                await SendWelcomeEmail(user, dto.Password != null);
            }

            return new CommandResult(true, "Usuário criado com sucesso.", new
            {
                UserId = user.Id,
                FirstAccessCode = user.FirstAccessCode
            });
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Erro ao criar usuário");
            return new CommandResult(false, "Erro ao criar usuário.");
        }
    }

    public async Task<ICommandResult> UpdateUser(UpdateUserDto dto)
    {
        try
        {
            var user = await userRepository.GetByIdAsync(dto.Id);
            if (user == null)
            {
                return new CommandResult(false, "Usuário não encontrado.");
            }

            // Verifica se email já está em uso por outro usuário
            var existingEmail = await userRepository.GetByEmail(dto.Email!);
            if (existingEmail != null && existingEmail.Id != dto.Id)
            {
                return new CommandResult(false, "E-mail já está em uso por outro usuário.");
            }

            // Atualiza dados básicos
            user.Name = dto.Name;
            user.Email = dto.Email;
            user.isActive = dto.IsActive;
            user.OngId = dto.OngId;

            // Atualiza telefone
            if (!string.IsNullOrEmpty(dto.PhoneNumber))
            {
                if (user.Phone == null)
                {
                    user.Phone = new PhoneClass
                    {
                        Id = Guid.NewGuid(),
                        UserId = user.Id,
                        Number = dto.PhoneNumber,
                        IsWhatsapp = dto.IsWhatsapp,
                        Label = EntityTypeEnum.LOST_FOUND,
                    };
                }
                else
                {
                    user.Phone.Number = dto.PhoneNumber;
                    user.Phone.IsWhatsapp = dto.IsWhatsapp;
                }
            }
            else if (user.Phone != null)
            {
                // Remove telefone se não for mais fornecido
                context.Phones.Remove(user.Phone);
                user.Phone = null;
            }

            // Atualiza permissões
            var newPermissions = dto.Permissions.ToHashSet();
            var currentPermissions = user.Permissions.Select(p => p.Permission).ToHashSet();

            if (!newPermissions.SetEquals(currentPermissions))
            {
                user.Permissions.Clear();
                foreach (var permission in dto.Permissions)
                {
                    user.Permissions.Add(new UserPermission
                    {
                        Id = Guid.NewGuid(),
                        UserId = user.Id,
                        Permission = permission,
                    });
                }
            }

            await userRepository.UpdateAsync(user);

            return new CommandResult(true, "Usuário atualizado com sucesso.");
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Erro ao atualizar usuário");
            return new CommandResult(false, "Erro ao atualizar usuário.");
        }
    }

    public async Task<ICommandResult> UpdatePermissions(UpdateUserPermissionsDto dto)
    {
        try
        {
            var user = await userRepository.GetByIdAsync(dto.UserId);
            if (user == null)
            {
                return new CommandResult(false, "Usuário não encontrado.");
            }

            user.Permissions.Clear();
            foreach (var permission in dto.Permissions)
            {
                user.Permissions.Add(new UserPermission
                {
                    Id = Guid.NewGuid(),
                    UserId = user.Id,
                    Permission = permission,
                });
            }

            await userRepository.UpdateAsync(user);

            return new CommandResult(true, "Permissões atualizadas com sucesso.");
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Erro ao atualizar permissões");
            return new CommandResult(false, "Erro ao atualizar permissões.");
        }
    }

    public async Task<ICommandResult> ToggleUserStatus(ToggleUserStatusDto dto)
    {
        try
        {
            var user = await userRepository.GetByIdAsync(dto.UserId);
            if (user == null)
            {
                return new CommandResult(false, "Usuário não encontrado.");
            }

            user.isActive = dto.IsActive;

            await userRepository.UpdateAsync(user);

            return new CommandResult(true,
                dto.IsActive ? "Usuário ativado com sucesso." : "Usuário desativado com sucesso.");
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Erro ao alterar status do usuário");
            return new CommandResult(false, "Erro ao alterar status do usuário.");
        }
    }

    public async Task<ICommandResult> DeleteUser(Guid userId)
    {
        try
        {
            var user = await userRepository.GetByIdAsync(userId);
            if (user == null)
            {
                return new CommandResult(false, "Usuário não encontrado.");
            }

            // Verifica se é o último admin
            if (user.Permissions.Any(p => p.Permission == UserPermissions.ADMIN))
            {
                var adminCount = await context.UserPermissions
                    .CountAsync(p => p.Permission == UserPermissions.ADMIN);

                if (adminCount <= 1)
                {
                    return new CommandResult(false, "Não é possível excluir o único administrador do sistema.");
                }
            }

            user.Excluded = true;

            await context.SaveChangesAsync();

            return new CommandResult(true, "Usuário excluído com sucesso.");
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Erro ao excluir usuário");
            return new CommandResult(false, "Erro ao excluir usuário.");
        }
    }

    public async Task<ICommandResult> GetUserById(Guid userId)
    {
        try
        {
            var user = await context.Users
                .Include(u => u.Permissions)
                .Include(u => u.Phone)
                .FirstOrDefaultAsync(u => u.Id == userId);

            if (user == null)
            {
                return new CommandResult(false, "Usuário não encontrado.");
            }

            var userDto = MapToUserManagementDto(user);

            return new CommandResult(true, "Usuário encontrado.", userDto);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Erro ao buscar usuário");
            return new CommandResult(false, "Erro ao buscar usuário.");
        }
    }

    public async Task<ICommandResult> GetAllUsers(UserFilterDto filter)
    {
        try
        {
            var query = context.Users
                .Include(u => u.Permissions)
                .Include(u => u.Phone)
                .Include(u => u.Ong)
                .AsQueryable();

            // Aplica filtros
            if (!string.IsNullOrEmpty(filter.Search))
            {
                query = query.Where(u =>
                    u.Name!.Contains(filter.Search) ||
                    u.Email!.Contains(filter.Search));
            }

            if (filter.Permissions != null && filter.Permissions.Any())
            {
                query = query.Where(u =>
                    u.Permissions.Any(p => filter.Permissions.Contains(p.Permission)));
            }

            if (filter.OngId.HasValue)
            {
                query = query.Where(u => u.OngId == filter.OngId.Value);
            }

            if (filter.IsActive.HasValue)
            {
                query = query.Where(u => u.isActive == filter.IsActive.Value);
            }

            // Ordenação
            query = filter.SortBy?.ToLower() switch
            {
                "name" => filter.SortDescending
                    ? query.OrderByDescending(u => u.Name)
                    : query.OrderBy(u => u.Name),
                "email" => filter.SortDescending
                    ? query.OrderByDescending(u => u.Email)
                    : query.OrderBy(u => u.Email),
                "createdat" => filter.SortDescending
                    ? query.OrderByDescending(u => u.Created)
                    : query.OrderBy(u => u.Created),
                _ => query.OrderByDescending(u => u.Created)
            };

            // Paginação
            var totalCount = await query.CountAsync();
            var totalPages = (int)Math.Ceiling(totalCount / (double)filter.PageSize);

            var users = await query
                .Skip((filter.Page - 1) * filter.PageSize)
                .Take(filter.PageSize)
                .ToListAsync();

            var userDtos = users.Select(MapToUserManagementDto).ToList();

            var response = new UserResponseDto
            {
                Users = userDtos,
                TotalCount = totalCount,
                Page = filter.Page,
                TotalPages = totalPages
            };

            return new CommandResult(true, "Usuários listados com sucesso.", response);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Erro ao listar usuários");
            return new CommandResult(false, "Erro ao listar usuários.");
        }
    }

    public async Task<ICommandResult> ResendWelcomeEmail(Guid userId)
    {
        try
        {
            var user = await userRepository.GetByIdAsync(userId);
            if (user == null)
            {
                return new CommandResult(false, "Usuário não encontrado.");
            }

            // Gera novo código de primeiro acesso se necessário
            if (string.IsNullOrEmpty(user.Password))
            {
                user.FirstAccessCode = GenerateFirstAccessCode();
                await userRepository.UpdateAsync(user);
            }

            // Envia email
            await SendWelcomeEmail(user, !string.IsNullOrEmpty(user.Password));

            return new CommandResult(true, "E-mail de boas-vindas reenviado com sucesso.");
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Erro ao reenviar email de boas-vindas");
            return new CommandResult(false, "Erro ao reenviar email.");
        }
    }

    private static UserManagementDto MapToUserManagementDto(UserClass user)
    {
        return new UserManagementDto
        {
            Id = user.Id,
            Name = user.Name,
            Email = user.Email,
            Permissions = user.Permissions.Select(p => p.Permission.ToString()).ToList(),
            OngId = user.OngId,
            OngName = user.Ong?.Name,
            PhoneNumber = user.Phone?.Number,
            IsActive = user.isActive,
            CreatedAt = user.Created
        };
    }

    private static string GenerateFirstAccessCode()
    {
        return Guid.NewGuid().ToString("N")[..8].ToUpper();
    }

    private async Task SendWelcomeEmail(UserClass user, bool hasPassword)
    {
        try
        {
            // if (hasPassword)
            // {
            //     await emailService.SendWelcomeEmailAsync(
            //         user.Email!,
            //         user.Name!,
            //         null // Não tem código de primeiro acesso
            //     );
            // }
            // else
            // {
            //     await emailService.SendFirstAccessEmailAsync(
            //         user.Email!,
            //         user.Name!,
            //         user.FirstAccessCode!
            //     );
            // }
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Erro ao enviar email de boas-vindas");
        }
    }
}
