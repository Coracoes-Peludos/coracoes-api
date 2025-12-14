using System.ComponentModel.DataAnnotations;

using CoracoesPeludos.Enums;

namespace CoracoesPeludos.Classes.File.Commands;

public class CreateFileCommand
{
    [Required]
    public Guid PostId { get; set; }

    [Required]
    public IFormFile File { get; set; } = null!;

    [Required]
    public EntityTypeEnum entityType {get; set;}

}
