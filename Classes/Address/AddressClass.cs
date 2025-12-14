using System.ComponentModel.DataAnnotations;

using CoracoesPeludos.Classes.Adopter;
using CoracoesPeludos.Classes.Ong;
using CoracoesPeludos.Classes.Ong.Branches;
using CoracoesPeludos.Shared.Base;

namespace CoracoesPeludos.Classes.Address;

public class AddressClass : BaseClass
{
    [Required, MaxLength(9)]
    public string? Cep { get; set; }

    [Required, MaxLength(2)]
    public string? Uf { get; set; }

    [Required]
    public bool NoNumero { get; set; }

    [Required, MaxLength(120)]
    public string? City { get; set; }

    [Required, MaxLength(120)]
    public string? Neighborhood { get; set; }

    [Required, MaxLength(200)]
    public string? Street { get; set; }

    [MaxLength(20)]
    public string? Number { get; set; }

    [MaxLength(200)]
    public string? Complement { get; set; }

    [MaxLength(1000)]
    public string? Geo { get; set; }

    public Guid? OngId { get; set; }
    public OngClass? Ong { get; set; }

    public Guid? AdopterId { get; set; }
    public AdopterClass? Adopter { get; set; }

    public Guid? OngBranchesId { get; set; }
    public OngBranchesClass? OngBranches { get; set; }
}
