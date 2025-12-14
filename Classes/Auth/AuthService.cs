using CoracoesPeludos.Classes.Adopter.Dtos;
using CoracoesPeludos.Classes.Auth.DTO;
using CoracoesPeludos.Classes.Ong;
using CoracoesPeludos.Classes.Phone;
using CoracoesPeludos.Classes.User;
using CoracoesPeludos.Classes.User.DTO;
using CoracoesPeludos.Enums;
using CoracoesPeludos.Shared.Commands;
using CoracoesPeludos.Shared.Utils;

namespace CoracoesPeludos.Classes.Auth;

public class AuthService(
    IUserRepository userRepository,
    IOngRepository ongRepository,
    ITokenService tokenService)
    : IAuthService
{
    public async Task<ICommandResult> Register(RegisterDto dto)
    {
        var existingUser = await userRepository.GetByEmail(dto.Email!);
        if (existingUser != null)
        {
            return new CommandResult(false, "E-mail já registrado.");
        }

        var user = new UserClass
        {
            Id = Guid.NewGuid(),
            Name = dto.Name,
            Email = dto.Email,
            Password = BCrypt.Net.BCrypt.HashPassword(dto.Password),
            isActive = dto.isActive,
            Permissions = new List<UserPermission>()
        };

        user.Permissions.Add(new UserPermission
        {
            Permission = dto.Permission
        });

        if (dto.Phone != null)
        {
            user.Phone = new PhoneClass
            {
                UserId = user.Id,
                Number = dto.Phone,
                IsWhatsapp = dto.isWhatsapp ?? false,
                Label = EntityTypeEnum.LOST_FOUND
            };
        }

        await userRepository.CreateAsync(user);


        return new CommandResult(true, "Registrado com sucesso.");
    }


    public async Task<ICommandResult> Login(LoginDto dto)
    {
        var user = await userRepository.GetByEmail(dto.Email);
        if (user is null || !BCrypt.Net.BCrypt.Verify(dto.Password, user.Password))
        {
            return new CommandResult(false, "Credenciais inválidas.");
        }

        var userDto = new UserDTO
        {
            Id = user.Id,
            Name = user.Name,
            Email = user.Email,
            Permissions = user.Permissions.Select(p => p.Permission.ToString()).ToList(),
            Phone = user.Phone != null
                ? new PhoneDto
                {
                    Number = user.Phone.Number,
                    IsWhatsapp = user.Phone.IsWhatsapp,
                    Label = user.Phone.Label,
                }
                : null
        };

        if (user.OngId is Guid ongId)
        {
            var ong = await ongRepository.GetByIdAsync(ongId);
            userDto.OngId = ong.Id;
            userDto.OngActive = ong.CompletedCad;
            if (ong.ProfilePicture != null)
            {
                userDto.Photo = ong.ProfilePicture.Url;
            }
        }

        var token = tokenService.GenerateJwtToken(user);

        return new CommandResult(true, "Login realizado com sucesso.", new
        {
            Token = token,
            User = userDto
        });
    }

    public async Task<ICommandResult> SetupFirstAdmin(RegisterDto dto)
    {
        if (await userRepository.AnyUserExists())
        {
            return new CommandResult(false, "Administrador já configurado.");
        }

        var user = new UserClass
        {
            Name = dto.Name,
            Email = dto.Email,
            Password = BCrypt.Net.BCrypt.HashPassword(dto.Password),
            isActive = true
        };

        user.Permissions.Add(new UserPermission
        {
            Permission = UserPermissions.ADMIN
        });

        await userRepository.CreateAsync(user);

        return new CommandResult(true, "Administrador criado.");
    }

    public async Task<ICommandResult> ForgotPassword(ForgotPasswordDto dto)
    {
        var user = await userRepository.GetByEmail(dto.Email);

        if (user == null || !user.isActive.GetValueOrDefault())
        {
            return new CommandResult(true, "Se existir, enviaremos o e-mail.");
        }

        var resetToken = CodeGenerator.GenerateAlphanumericCode(8);
        var expires = DateTime.UtcNow.AddHours(1);

        await userRepository.UpdatePasswordResetToken(user.Id, resetToken, expires);

        return new CommandResult(true, "Se existir, enviaremos o e-mail.");
    }

    public async Task<ICommandResult> ResetPassword(ResetPasswordDto dto)
    {
        var user = await userRepository.GetByPasswordResetToken(dto.Token);

        if (user == null || user.Email != dto.Email)
        {
            return new CommandResult(false, "Token inválido ou expirado.");
        }

        var ok = await userRepository.ResetPassword(user.Id, dto.NewPassword);

        return ok
            ? new CommandResult(true, "Senha redefinida.")
            : new CommandResult(false, "Erro ao redefinir senha.");
    }

    public async Task<ICommandResult> ChangePassword(ChangePasswordDto dto, Guid userId)
    {
        var user = await userRepository.GetByIdAsync(userId);

        if (user == null)
        {
            return new CommandResult(false, "Usuário não encontrado.");
        }

        if (!BCrypt.Net.BCrypt.Verify(dto.CurrentPassword, user.Password))
        {
            return new CommandResult(false, "Senha atual incorreta.");
        }

        user.Password = BCrypt.Net.BCrypt.HashPassword(dto.NewPassword);
        await userRepository.UpdateAsync(user);

        return new CommandResult(true, "Senha alterada com sucesso.");
    }

    public async Task<ICommandResult> ValidateResetToken(ValidateResetTokenDto dto)
    {
        var user = await userRepository.GetByPasswordResetToken(dto.Token);

        return new CommandResult(true, "Token validado.", new
        {
            valid = user != null && user.Email == dto.Email
        });
    }
}
