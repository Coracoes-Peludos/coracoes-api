using System.ComponentModel.DataAnnotations;

using CoracoesPeludos.Classes.Address;
using CoracoesPeludos.Classes.File;
using CoracoesPeludos.Classes.User;
using CoracoesPeludos.Enums;
using CoracoesPeludos.Shared.Base;

namespace CoracoesPeludos.Classes;

public class LostFoundAnimalClass : BaseClass
{
    [Required, MaxLength(100)]
    public string? Name { get; set; }

    [MaxLength(100)]
    public string? Breed { get; set; } = "SRD";

    [Required, MaxLength(50)]
    public string Species { get; set; } = null!;

    [StringLength(1)]
    public char Gender { get; set; }

    [MaxLength(50)]
    public string? Size { get; set; }

    [MaxLength(50)]
    public string? ApproximateAge { get; set; }

    [MaxLength(50)]
    public string? MainColor { get; set; }

    [MaxLength(2000)]
    public string? Description { get; set; }

    public DateOnly? LastSeenDate { get; set; }

    public DateOnly? FoundDate { get; set; }

    [Required]
    public Guid? AddressId { get; set; }

    public AddressClass? Address { get; set; } = null!;

    public ICollection<FileClass> Photos { get; set; } = new List<FileClass>();

    [Required, MaxLength(150)]
    public string ReporterName { get; set; } = null!;

    [Required, EmailAddress, MaxLength(150)]
    public string ReporterEmail { get; set; } = null!;

    [Required, MaxLength(20)]
    public string ReporterPhone { get; set; } = null!;

    [Required]
    public StatusAdocao Status { get; set; } = StatusAdocao.PERDIDO;

    public Guid? UserId { get; set; }
    public UserClass? User { get; set; }
}
