using System.ComponentModel.DataAnnotations;

using CoracoesPeludos.Enums;

namespace CoracoesPeludos.Classes.User.DTO;

public class UserManagementDto
{
    public Guid Id { get; set; }
    public string? Name { get; set; }
    public string? Email { get; set; }
    public List<string> Permissions { get; set; } = [];
    public Guid? OngId { get; set; }
    public string? OngName { get; set; }
    public string? PhoneNumber { get; set; }
    public bool? IsActive { get; set; }
    public DateTime CreatedAt { get; set; }
}

public class CreateUserDto
{
    [Required, MaxLength(150)]
    public string? Name { get; set; }

    [Required, EmailAddress, MaxLength(100)]
    public string? Email { get; set; }

    [MinLength(6)]
    public string? Password { get; set; }

    [Required]
    public List<UserPermissions> Permissions { get; set; } = [];

    public Guid? OngId { get; set; }
    public string? PhoneNumber { get; set; }
    public bool IsWhatsapp { get; set; } = false;
    public bool IsActive { get; set; } = true;
    public bool SendWelcomeEmail { get; set; } = false;
}

public class UpdateUserDto
{
    [Required]
    public Guid Id { get; set; }

    [Required, MaxLength(150)]
    public string? Name { get; set; }

    [Required, EmailAddress, MaxLength(100)]
    public string? Email { get; set; }

    [Required]
    public List<UserPermissions> Permissions { get; set; } = [];

    public Guid? OngId { get; set; }
    public string? PhoneNumber { get; set; }
    public bool IsWhatsapp { get; set; } = false;
    public bool IsActive { get; set; } = true;
}

public class UpdateUserPermissionsDto
{
    [Required]
    public Guid UserId { get; set; }

    [Required]
    public List<UserPermissions> Permissions { get; set; } = [];
}

public class ToggleUserStatusDto
{
    [Required]
    public Guid UserId { get; set; }

    public bool IsActive { get; set; }
}

public class UserFilterDto
{
    public string? Search { get; set; }
    public List<UserPermissions>? Permissions { get; set; }
    public Guid? OngId { get; set; }
    public bool? IsActive { get; set; }
    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 20;
    public string? SortBy { get; set; } = "CreatedAt";
    public bool SortDescending { get; set; } = true;
}

public class UserResponseDto
{
    public List<UserManagementDto> Users { get; set; } = [];
    public int TotalCount { get; set; }
    public int Page { get; set; }
    public int TotalPages { get; set; }
}
