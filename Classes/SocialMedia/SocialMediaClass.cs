using System.ComponentModel.DataAnnotations;

using CoracoesPeludos.Classes.Ong;
using CoracoesPeludos.Classes.Ong.Branches;
using CoracoesPeludos.Shared.Base;

namespace CoracoesPeludos.Classes.SocialMedia;

public class SocialMediaClass : BaseClass
{
    [Required]
    [MaxLength(100)]
    public required string Name { get; set; }

    [Required]
    [MaxLength(255)]
    public required string Link { get; set; }

    public Guid? OngId { get; set; }

    public OngClass? Ong { get; set; }

    public Guid? OngBranchesId { get; set; }

    public OngBranchesClass? OngBranches { get; set; }
}
