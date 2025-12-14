using System.ComponentModel.DataAnnotations;

using CoracoesPeludos.Classes.Address;
using CoracoesPeludos.Classes.Animal;
using CoracoesPeludos.Classes.File;
using CoracoesPeludos.Classes.Ong.Branches;
using CoracoesPeludos.Classes.Ong.Coordenador;
using CoracoesPeludos.Classes.Phone;
using CoracoesPeludos.Classes.SocialMedia;
using CoracoesPeludos.Classes.User;
using CoracoesPeludos.Enums;
using CoracoesPeludos.Shared.Base;

namespace CoracoesPeludos.Classes.Ong;

public class OngClass : BaseClass
{
    [Required, MaxLength(150)]
    public string Name { get; set; } = null!;

    [Required, EmailAddress, MaxLength(254)]
    public string Email { get; set; } = null!;

    [Required]
    public DateOnly DateCreated { get; set; }

    [Required, MaxLength(4000)]
    public string Description { get; set; } = null!;

    [MaxLength(2000)]
    public string? Observation { get; set; } = null!;

    public StatusCadastroOng Status { get; set; } = StatusCadastroOng.PENDENTE;

    [MaxLength(500)]
    public string? InactiveReason { get; set; }

    public bool CompletedCad { get; set; } = false;

    public bool HasBranches { get; set; } = false;

    public byte StepProgress { get; set; } = 1;

    public CoordenadorClass Coordenador { get; set; } = null!;

    public Guid? ProfilePictureId { get; set; }
    public FileClass? ProfilePicture { get; set; }

    public Guid? UserId { get; set; }
    public UserClass? User { get; set; }
    public ICollection<AnimalClass> Animals { get; set; } = new List<AnimalClass>();
    public ICollection<SocialMediaClass> Socials { get; set; } = new List<SocialMediaClass>();
    public ICollection<AddressClass> Addresses { get; set; } = new List<AddressClass>();
    public ICollection<PhoneClass> Phones { get; set; } = new List<PhoneClass>();
    public ICollection<FileClass> Files { get; set; } = new List<FileClass>();
    public ICollection<OngBranchesClass?> Branches { get; set; } = new List<OngBranchesClass>();
}
