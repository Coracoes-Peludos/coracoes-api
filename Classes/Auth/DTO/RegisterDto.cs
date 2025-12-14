using CoracoesPeludos.Enums;

namespace CoracoesPeludos.Classes.Auth.DTO;

public class RegisterDto
{
    public string? Name { get; set; }
    public string? Email { get; set; }
    public string? Phone { get; set; }
    public bool? isWhatsapp { get; set; }
    public string? Password { get; set; }
    public bool? isActive { get; set; }

    public UserPermissions Permission { get; set; }
}
