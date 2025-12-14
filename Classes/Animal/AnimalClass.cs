using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

using CoracoesPeludos.Classes.Address;
using CoracoesPeludos.Classes.Adopter;
using CoracoesPeludos.Classes.File;
using CoracoesPeludos.Classes.Ong;
using CoracoesPeludos.Enums;
using CoracoesPeludos.Shared.Base;

namespace CoracoesPeludos.Classes.Animal;

public class AnimalClass : BaseClass
{
    [Required]
    public StatusAdocao AdoptionStatus { get; set; } = StatusAdocao.DISPONIVEL;

    [Required]
    [MaxLength(100)]
    public string? Name { get; set; }

    [Required]
    [MaxLength(100)]
    public string? Breed { get; set; } = "SRD";

    [Required]
    [MaxLength(50)]
    public string? Species { get; set; }

    [Required]
    [StringLength(1)]
    public char Gender { get; set; }

    [Required]
    [MaxLength(50)]
    public string? Size { get; set; }

    [Required]
    [MaxLength(50)]
    public string? ApproximateAge { get; set; }

    [Required]
    [MaxLength(50)]
    public string? MainColor { get; set; }

    [Required]
    public bool Neutered { get; set; }

    [Required]
    public bool SpecialNeeds { get; set; }

    [Required, MaxLength(2000)]
    public string? Description { get; set; }

    public DateOnly? RabiesVaccination { get; set; }

    public DateOnly? Deworming { get; set; }

    [Required]
    public DateOnly AdmissionDate { get; set; }

    public DateOnly? AdoptedDate { get; set; }

    [Required]
    public Guid OngId { get; set; }

    [JsonIgnore]
    public OngClass? OngClass { get; set; }

    [Required]
    public Guid AddressId { get; set; }

    [Required]
    public AddressClass? Address { get; set; }

    public ICollection<FileClass> Files { get; set; } = new List<FileClass>();

    public ICollection<AdopterClass> Adopters { get; set; } = new List<AdopterClass>();
}
