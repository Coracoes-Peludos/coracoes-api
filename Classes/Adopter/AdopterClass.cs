using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

using CoracoesPeludos.Classes.Animal;
using CoracoesPeludos.Enums;
using CoracoesPeludos.Shared.Base;

namespace CoracoesPeludos.Classes.Adopter;

public class AdopterClass : BaseClass
{
    [Required]
    [MaxLength(150)]
    public required string Name { get; set; }

    [Required]
    [StringLength(25, MinimumLength = 11)]
    public required string Cpf { get; set; }

    [Required]
    public DateOnly BirthDate { get; set; }

    [Required]
    [EmailAddress]
    [MaxLength(150)]
    public required string Email { get; set; }

    public AdopterStatus Status { get; set; }

    [MaxLength(1500)]
    public string? AdoptionCancellationReason { get; set; }

    public bool AgreesToTerms { get; set; }

    public bool LgpdConsent { get; set; }

    public string Address { get; set; }

    public string Phone { get; set; }

    [ForeignKey("Animal")]
    public Guid AnimalId { get; set; }

    public AnimalClass? Animal { get; set; }
}
