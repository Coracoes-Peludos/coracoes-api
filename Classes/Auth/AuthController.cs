using CoracoesPeludos.Classes.Auth.DTO;
using CoracoesPeludos.Shared.Commands;

using Microsoft.AspNetCore.Mvc;

namespace CoracoesPeludos.Classes.Auth;

[ApiController]
[Route("api/auth")]
public class AuthController(IAuthService authService, ILoggedUserService loggedUserService) : Controller
{
    [HttpPost("register")]
    public Task<ICommandResult> Register(RegisterDto dto)
        => authService.Register(dto);

    [HttpPost("login")]
    public Task<ICommandResult> Login(LoginDto dto)
        => authService.Login(dto);

    [HttpPost("setup-admin")]
    public Task<ICommandResult> SetupFirstAdmin(RegisterDto dto)
        => authService.SetupFirstAdmin(dto);

    [HttpPost("forgot-password")]
    public Task<ICommandResult> ForgotPassword(ForgotPasswordDto dto)
        => authService.ForgotPassword(dto);

    [HttpPost("reset-password")]
    public Task<ICommandResult> ResetPassword(ResetPasswordDto dto)
        => authService.ResetPassword(dto);

    [HttpPost("change-password")]
    public async Task<ICommandResult> ChangePassword(ChangePasswordDto dto)
    {
        var user = loggedUserService?.GetAuditUser();
        return await authService.ChangePassword(dto, Guid.Parse(user.Id!));
    }

    [HttpPost("validate-reset-token")]
    public Task<ICommandResult> ValidateResetToken(ValidateResetTokenDto dto)
        => authService.ValidateResetToken(dto);
}
