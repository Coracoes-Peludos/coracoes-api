using CoracoesPeludos.Classes.Auth.DTO;

namespace CoracoesPeludos.Classes.Auth;

public interface ILoggedUserService
{
    Guid? GetUserId();
    string? GetUserEmail();
    AuditUserDto? GetAuditUser();
}
