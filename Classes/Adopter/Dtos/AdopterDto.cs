using CoracoesPeludos.Enums;

namespace CoracoesPeludos.Classes.Adopter.Dtos;

public class AdopterDto
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Cpf { get; set; } = string.Empty;
    public DateOnly BirthDate { get; set; }
    public string Email { get; set; } = string.Empty;
    public DateTime Created { get; set; }
    public Guid AnimalId { get; set; }
    public string? Address { get; set; }
    public string Phone { get; set; }
    public AdopterStatus Status { get; set; }
}
