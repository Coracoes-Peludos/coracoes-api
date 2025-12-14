using System.ComponentModel.DataAnnotations;

using CoracoesPeludos.Classes.Ong;
using CoracoesPeludos.Classes.Phone;
using CoracoesPeludos.Shared.Base;

namespace CoracoesPeludos.Classes.User;

public class UserClass : BaseClass
{
    [Required, MaxLength(150)]
    public string? Name { get; set; }

    [Required]
    [MaxLength(100)]
    [EmailAddress]
    public string? Email { get; set; }

    [MaxLength(255)]
    public string? Password { get; set; }

    public ICollection<UserPermission> Permissions { get; set; } =
        new List<UserPermission>();

    public Guid? OngId { get; set; }

    public OngClass? Ong { get; set; }

    public string? FirstAccessCode { get; set; }

    public Guid? PhoneId { get; set; }

    public PhoneClass? Phone { get; set; }

    public bool? isActive { get; set; }

    public string? PasswordResetToken { get; set; }

    public DateTime? PasswordResetTokenExpires { get; set; }

    public ICollection<LostFoundAnimalClass> LostFoundAnimals { get; set; } =
        new List<LostFoundAnimalClass>();
}
