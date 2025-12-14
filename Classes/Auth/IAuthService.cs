using CoracoesPeludos.Classes.Auth.DTO;
using CoracoesPeludos.Shared.Commands;

namespace CoracoesPeludos.Classes.Auth;

public interface IAuthService
{
    Task<ICommandResult> Register(RegisterDto dto);
    Task<ICommandResult> Login(LoginDto dto);
    Task<ICommandResult> SetupFirstAdmin(RegisterDto dto);
    Task<ICommandResult> ForgotPassword(ForgotPasswordDto dto);
    Task<ICommandResult> ResetPassword(ResetPasswordDto dto);
    Task<ICommandResult> ChangePassword(ChangePasswordDto dto, Guid userId);
    Task<ICommandResult> ValidateResetToken(ValidateResetTokenDto dto);
}
