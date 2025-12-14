using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

using CoracoesPeludos.Classes.Address;
using CoracoesPeludos.Classes.Phone;
using CoracoesPeludos.Classes.SocialMedia;
using CoracoesPeludos.Shared.Base;

namespace CoracoesPeludos.Classes.Ong.Branches;

public class OngBranchesClass : BaseClass
{
    [Required, MaxLength(150)]
    public string Name { get; set; } = null!;

    [Required]
    public Guid OngId { get; set; }

    [JsonIgnore]
    public OngClass Ong { get; set; } = null!;

    [MaxLength(4000)]
    public string? Description { get; set; }

    public bool Active { get; set; } = true;

    public ICollection<AddressClass> Addresses { get; set; } = new List<AddressClass>();
    public ICollection<PhoneClass> Phones { get; set; } = new List<PhoneClass>();
    public ICollection<SocialMediaClass> Socials { get; set; } = new List<SocialMediaClass>();
}
