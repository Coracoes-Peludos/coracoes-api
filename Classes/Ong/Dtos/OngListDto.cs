using CoracoesPeludos.Classes.Animal.Dtos;
using CoracoesPeludos.Enums;
using CoracoesPeludos.Shared.Base;

namespace CoracoesPeludos.Classes.Ong.Dtos;

public class OngListDto : BaseClass
{
    public string Name { get; set; }
    public DateOnly DateCreated { get; set; }
    public string Email { get; set; }
    public string Description { get; set; }
    public string? InactiveReason { get; set; }
    public string CoordenadorName { get; set; }
    public bool CompletedCad { get; set; }
    public bool HasBranches { get; set; }
    public string? Observation { get; set; }
    public byte StepProgress { get; set; }
    public FileDto? ProfilePicture { get; set; }
    public CoordenadorDto Coordenador { get; set; }
    public StatusCadastroOng Status { get; set; }
    public List<AddressDto> Addresses { get; set; }
    public List<SocialMediaDto> SocialMedias { get; set; }
    public List<PhoneDto> Phones { get; set; }
    public List<BranchesDto>? Branches { get; set; }

    public static OngListDto FromEntity(OngClass ong)
    {
        ArgumentNullException.ThrowIfNull(ong);

        return new OngListDto
        {
            Id = ong.Id,
            Created = ong.Created,
            Updated = ong.Updated,
            DateCreated = ong.DateCreated,
            Name = ong.Name,
            Email = ong.Email,
            Description = ong.Description,
            CoordenadorName = ong.Coordenador.Name,
            Status = ong.Status,
            HasBranches = ong.HasBranches,
            CompletedCad = ong.CompletedCad,
            StepProgress = ong.StepProgress,
            Observation = ong.Observation,
            Coordenador = ong.Coordenador == null
                ? null
                : new CoordenadorDto
                {
                    Id = ong.Coordenador.Id,
                    Name = ong.Coordenador.Name,
                    Email = ong.Coordenador.Email,
                    Phone = new PhoneDto
                    {
                        Number = ong.Coordenador.Phone.Number,
                        IsWhatsapp = ong.Coordenador.Phone.IsWhatsapp,
                        Label = ong.Coordenador.Phone.Label
                    }
                },
            Addresses = ong.Addresses?.Select(a => new AddressDto
            {
                Id = a.Id,
                Cep = a.Cep,
                Uf = a.Uf,
                NoNumero = a.NoNumero,
                City = a.City,
                Neighborhood = a.Neighborhood,
                Street = a.Street,
                Number = a.Number,
                Complement = a.Complement,
                Geo = a.Geo
            }).ToList() ?? [],
            SocialMedias = ong.Socials?.Select(s => new SocialMediaDto
            {
                Id = s.Id,
                Name = s.Name,
                Link = s.Link
            }).ToList() ?? [],
            Phones = ong.Phones?.Select(p => new PhoneDto
            {
                Id = p.Id,
                Number = p.Number,
                IsWhatsapp = p.IsWhatsapp,
                Label = p.Label
            }).ToList() ?? []
        };
    }
}

public class AddressDto : BaseClass
{
    public string? Cep { get; set; }
    public string? Uf { get; set; }
    public string? City { get; set; }
    public string? Neighborhood { get; set; }
    public string? Street { get; set; }
    public string? Number { get; set; }
    public string? Complement { get; set; }
    public string? Geo { get; set; }
    public bool NoNumero { get; set; }
}

public class SocialMediaDto : BaseClass
{
    public string Name { get; set; }
    public string Link { get; set; }
}

public class CoordenadorDto : BaseClass
{
    public string Name { get; set; }
    public string Email { get; set; }
    public PhoneDto Phone { get; set; }
}

public class PhoneDto : BaseClass
{
    public string Number { get; set; } = string.Empty;

    public bool IsWhatsapp { get; set; }

    public EntityTypeEnum Label { get; set; }
}

public class BranchesDto : BaseClass
{
    public string Name { get; set; }
    public string Description { get; set; }
    public Guid? OngId { get; set; }
    public bool Active { get; set; }
    public List<AddressDto> Addresses { get; set; }
    public List<SocialMediaDto> Socials { get; set; }
    public List<PhoneDto> Phones { get; set; }
}

public class OngMinimalListDto : BaseClass
{
    public string Name { get; set; }
    public string Email { get; set; }
    public FileDto? ProfilePicture { get; set; }
    public List<AddressDto> Addresses { get; set; }
    public List<SocialMediaDto> SocialMedias { get; set; }
    public List<PhoneDto> Phones { get; set; }
}
