using CoracoesPeludos.Classes.Adopter.Dtos;
using CoracoesPeludos.Classes.Ong.Dtos;
using CoracoesPeludos.Enums;
using CoracoesPeludos.Shared.Base;

using AddressDto = CoracoesPeludos.Classes.Ong.Dtos.AddressDto;

namespace CoracoesPeludos.Classes.Animal.Dtos;

public class AnimalListDto : BaseClass
{
    public string Name { get; set; }
    public string Breed { get; set; }
    public string Species { get; set; }
    public char Gender { get; set; }
    public string Size { get; set; }
    public string ApproximateAge { get; set; }
    public string MainColor { get; set; }
    public bool Neutered { get; set; }
    public bool SpecialNeeds { get; set; }
    public string Description { get; set; }
    public StatusAdocao AdoptionStatus { get; set; }

    public DateOnly? RabiesVaccination { get; set; }
    public DateOnly? Deworming { get; set; }
    public DateOnly? AdmissionDate { get; set; }
    public DateOnly? AdoptedDate { get; set; }

    public Guid OngId { get; set; }
    public OngMinimalListDto Ong { get; set; }
    public AdopterDto Adopter { get; set; }
    public List<AdopterDto>? Adopters { get; set; }
    public string? OngName { get; set; }

    public Guid AddressId { get; set; }
    public AddressDto? Address { get; set; }

    public List<FileDto>? Photos { get; set; }

    public static AnimalListDto FromEntity(AnimalClass animal)
    {
        ArgumentNullException.ThrowIfNull(animal);

        return new AnimalListDto
        {
            Id = animal.Id,
            Created = animal.Created,
            Updated = animal.Updated,
            Name = animal.Name!,
            Breed = animal.Breed!,
            Species = animal.Species!,
            Gender = animal.Gender,
            Size = animal.Size!,
            ApproximateAge = animal.ApproximateAge!,
            MainColor = animal.MainColor!,
            Neutered = animal.Neutered,
            SpecialNeeds = animal.SpecialNeeds,
            Description = animal.Description!,
            AdoptionStatus = animal.AdoptionStatus,
            RabiesVaccination = animal.RabiesVaccination,
            Deworming = animal.Deworming,
            AdoptedDate = animal.AdoptedDate,
            AdmissionDate = animal.AdmissionDate,
            OngId = animal.OngId,
            OngName = animal.OngClass?.Name,
            AddressId = animal.AddressId,
            Address = animal.Address == null
                ? null
                : new AddressDto
                {
                    Id = animal.Address.Id,
                    Cep = animal.Address.Cep,
                    Uf = animal.Address.Uf,
                    NoNumero = animal.Address.NoNumero,
                    City = animal.Address.City,
                    Neighborhood = animal.Address.Neighborhood,
                    Street = animal.Address.Street,
                    Number = animal.Address.Number,
                    Complement = animal.Address.Complement,
                    Geo = animal.Address.Geo
                },
            Photos = animal.Files?.Select(f => new FileDto
            {
                Id = f.Id,
                Url = f.Url,
                FileName = f.FileName,
            }).ToList()
        };
    }
}

public class FileDto : BaseClass
{
    public string Url { get; set; }
    public string FileName { get; set; }
}
