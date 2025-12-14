using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

using CoracoesPeludos.Classes.Phone;
using CoracoesPeludos.Shared.Base;

namespace CoracoesPeludos.Classes.Ong.Coordenador;

public class CoordenadorClass : BaseClass
{
    [Required, MaxLength(150)]
    public string Name { get; set; } = null!;

    [Required, EmailAddress, MaxLength(254)]
    public string Email { get; set; } = null!;

    public PhoneClass Phone { get; set; }

    public Guid OngId { get; set; }

    [JsonIgnore]
    public OngClass Ong { get; set; } = null!;
}
