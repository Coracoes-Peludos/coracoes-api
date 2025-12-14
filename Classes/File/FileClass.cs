using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

using CoracoesPeludos.Classes.Animal;
using CoracoesPeludos.Classes.Ong;
using CoracoesPeludos.Shared.Base;

namespace CoracoesPeludos.Classes.File;

public class FileClass : BaseClass
{
    [Required]
    [MaxLength(255)]
    public string FileName { get; set; } = string.Empty;

    public string FileExtension { get; set; } = string.Empty;

    [Required]
    public string Url { get; set; } = string.Empty;

    [Required]
    [MaxLength(100)]
    public string PublicId { get; set; } = string.Empty;

    public Guid? OngId { get; set; }
    [JsonIgnore]
    public OngClass? Ong { get; set; }

    public Guid? AnimalId { get; set; }
    [JsonIgnore]
    public AnimalClass? Animal { get; set; }

    public Guid? LostFoundAnimalId { get; set; }
    [JsonIgnore]
    public LostFoundAnimalClass? LostFoundAnimal { get; set; }

}
