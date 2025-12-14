using System.ComponentModel.DataAnnotations;

namespace CoracoesPeludos.Classes.User.DTO;

public class UserListDto
{
    public Guid Id { get; set; }

    [Required, MaxLength(150)]
    public string? Name { get; set; }

    [Required, EmailAddress, MaxLength(100)]
    public string? Email { get; set; }

    public List<string> Permissions { get; set; } = new();

    public Guid? OngId { get; set; }
    public string? OngName { get; set; }

    public string? PhoneNumber { get; set; }
    public string? ProfilePictureUrl { get; set; }
    public bool? IsWhatsapp { get; set; }

    public bool? IsActive { get; set; }

    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
}

public class PermissionDto
{
    public Guid Id { get; set; }
    public Guid UserId { get; set; }
    public string Permission { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
}

public class UserDetailDto : UserListDto
{
    public string? FirstAccessCode { get; set; }
    public DateTime? LastLoginAt { get; set; }
    public int LoginCount { get; set; }
    public bool HasPassword { get; set; }
}

public class OngMinimalDto
{
    public Guid Id { get; set; }
    public string? Name { get; set; }
    public string? Cnpj { get; set; }
    public string? ProfilePictureUrl { get; set; }
}
