using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

using CoracoesPeludos.Classes.Adopter;
using CoracoesPeludos.Classes.Ong;
using CoracoesPeludos.Classes.Ong.Branches;
using CoracoesPeludos.Classes.Ong.Coordenador;
using CoracoesPeludos.Classes.User;
using CoracoesPeludos.Enums;
using CoracoesPeludos.Shared.Base;

using Newtonsoft.Json;

namespace CoracoesPeludos.Classes.Phone;

public class PhoneClass : BaseClass
{
    [ForeignKey("Ong")]
    public Guid? OngId { get; set; }

    [JsonIgnore]
    public OngClass? Ong { get; set; }

    public Guid? CoordenadorId { get; set; }

    [JsonIgnore]
    public CoordenadorClass? Coordenador { get; set; }

    public Guid? AdopterId { get; set; }

    [JsonIgnore]
    public AdopterClass? Adopter { get; set; }

    [Required, Phone, MaxLength(20)]
    public string Number { get; set; } = null!;

    [Required]
    public bool IsWhatsapp { get; set; }

    public EntityTypeEnum Label { get; set; }

    public Guid? OngBranchesId { get; set; }

    [JsonIgnore]
    public OngBranchesClass? OngBranches { get; set; }

    [JsonIgnore]
    public UserClass? User { get; set; }

    public Guid? UserId { get; set; }
}
