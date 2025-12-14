using System.Security.Claims;

using CoracoesPeludos.Classes.Auth.DTO;

namespace CoracoesPeludos.Classes.Auth;

public class LoggedUserService(IHttpContextAccessor httpContextAccessor) : ILoggedUserService
{
    public Guid? GetUserId()
    {
        var idClaim = httpContextAccessor.HttpContext?.User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

        if (idClaim != null && Guid.TryParse(idClaim, out Guid userId))
        {
            return userId;
        }

        return null;
    }

    public string? GetUserEmail()
    {
        return httpContextAccessor.HttpContext?.User.FindFirst(ClaimTypes.Email)?.Value;
    }

    public AuditUserDto? GetAuditUser()
    {
        var user = httpContextAccessor.HttpContext?.User;
        if (user == null || !user.Identity?.IsAuthenticated == true)
        {
            return null;
        }

        var id = user.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        var name = user.FindFirst(ClaimTypes.Name)?.Value;
        var email = user.FindFirst(ClaimTypes.Email)?.Value;

        if (id == null)
        {
            return null;
        }


        return new AuditUserDto
        {
            Id = id,
            Name = name,
            Email = email
        };
    }
}
