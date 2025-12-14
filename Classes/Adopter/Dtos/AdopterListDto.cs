using CoracoesPeludos.Enums;
using CoracoesPeludos.Shared.Base;

namespace CoracoesPeludos.Classes.Adopter.Dtos
{
    public class AdopterListDto : BaseClass
    {
        public string Name { get; set; }
        public string Cpf { get; set; }
        public DateOnly BirthDate { get; set; }
        public string Email { get; set; }
        public AdopterStatus Status { get; set; }
        public string? AdoptionCancellationReason { get; set; }
        public bool AgreesToTerms { get; set; }
        public bool LgpdConsent { get; set; }
        public string? Address { get; set; }
        public string Phone { get; set; }
        public AnimalDto Animal { get; set; }

        public static AdopterListDto FromEntity(AdopterClass adopter)
        {
            ArgumentNullException.ThrowIfNull(adopter);

            return new AdopterListDto
            {
                Id = adopter.Id,
                Created = adopter.Created,
                Updated = adopter.Updated,
                Name = adopter.Name,
                Cpf = adopter.Cpf,
                BirthDate = adopter.BirthDate,
                Email = adopter.Email,
                Status = adopter.Status,
                AdoptionCancellationReason = adopter.AdoptionCancellationReason,
                AgreesToTerms = adopter.AgreesToTerms,
                Address = adopter.Address,
                LgpdConsent = adopter.LgpdConsent,

                Phone = adopter.Phone,

                Animal = adopter.Animal == null
                    ? null
                    : new AnimalDto
                    {
                        Id = adopter.Animal.Id,
                        Name = adopter.Animal.Name,
                        Status = adopter.Animal.AdoptionStatus,
                        Species = adopter.Animal.Species,
                        Breed = adopter.Animal.Breed,
                        ApproximateAge = adopter.Animal.ApproximateAge,
                        Gender = adopter.Animal.Gender
                    }
            };
        }
    }

    public class AddressDto : BaseClass
    {
        public string? Cep { get; set; }
        public string? Uf { get; set; }
        public bool NoNumero { get; set; }
        public string? City { get; set; }
        public string? Neighborhood { get; set; }
        public string? Street { get; set; }
        public string? Number { get; set; }
        public string? Complement { get; set; }
        public string? Geo { get; set; }
    }

    public class PhoneDto : BaseClass
    {
        public string Number { get; set; } = string.Empty;
        public bool IsWhatsapp { get; set; }
        public EntityTypeEnum Label { get; set; }
    }

    public class AnimalDto : BaseClass
    {
        public string Name { get; set; }
        public StatusAdocao Status { get; set; }
        public string Species { get; set; }
        public string Breed { get; set; }
        public string ApproximateAge { get; set; }
        public char Gender { get; set; }
    }
}
