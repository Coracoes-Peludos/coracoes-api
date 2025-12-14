using CoracoesPeludos.Classes.Adopter.Dtos;

namespace CoracoesPeludos.Classes.User.DTO;

public class UserDTO
{
    public Guid Id { get; set; }
    public string? Name { get; set; }
    public string? Email { get; set; }
    public string? Photo { get; set; }
    public List<string> Permissions { get; set; } = new();
    public Guid? OngId { get; set; }
    public bool? OngActive { get; set; }
    public PhoneDto? Phone { get; set; }
    public bool? IsActive { get; set; }
    public string? FirstAccessCode { get; set; }
}
