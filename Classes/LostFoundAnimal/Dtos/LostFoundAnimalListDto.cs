using CoracoesPeludos.Classes.Adopter.Dtos;
using CoracoesPeludos.Classes.Animal.Dtos;
using CoracoesPeludos.Enums;
using CoracoesPeludos.Shared.Base;

namespace CoracoesPeludos.Classes.Dtos;

public class LostFoundAnimalListDto : BaseClass
{
    public string? Name { get; set; }
    public string? Breed { get; set; }
    public string? Species { get; set; }
    public char Gender { get; set; }
    public string? Size { get; set; }
    public string? ApproximateAge { get; set; }
    public string? MainColor { get; set; }
    public string? Description { get; set; }
    public DateOnly? LastSeenDate { get; set; }

    public Guid? AddressId { get; set; }
    public AddressDto? Address { get; set; }

    public List<FileDto>? Photos { get; set; }

    public string? ReporterName { get; set; }
    public string? ReporterEmail { get; set; }
    public string? ReporterPhone { get; set; }

    public StatusAdocao Status { get; set; }
    public DateOnly? FoundDate { get; set; }
}
