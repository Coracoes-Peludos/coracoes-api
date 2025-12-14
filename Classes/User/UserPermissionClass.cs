using System.ComponentModel.DataAnnotations;

using CoracoesPeludos.Enums;
using CoracoesPeludos.Shared.Base;

using Newtonsoft.Json;

namespace CoracoesPeludos.Classes.User;

public class UserPermission : BaseClass
{
    [Required]
    public Guid UserId { get; set; }

    [Required]
    public UserPermissions Permission { get; set; }

    [JsonIgnore]
    [System.Text.Json.Serialization.JsonIgnore]
    public UserClass User { get; set; } = default!;
}
