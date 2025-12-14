using CoracoesPeludos.Enums;
using CoracoesPeludos.Shared.Commands;
using CoracoesPeludos.Shared.Validation;

using Shared.Notifications;

namespace CoracoesPeludos.Classes.Animal.Commands;

public class CreateEditAnimalCommand : Notifiable, ICommand
{
    public Guid? Id { get; set; }
    public Guid OngId { get; set; }
    public Guid AddressId { get; set; }
    public StatusAdocao AdoptionStatus { get; set; }

    public string Name { get; set; } = string.Empty;

    public string Breed { get; set; } = "SRD";

    public string Species { get; set; } = string.Empty;

    public char Gender { get; set; }

    public string Size { get; set; } = string.Empty;

    public string ApproximateAge { get; set; } = string.Empty;

    public string MainColor { get; set; } = string.Empty;

    public bool Neutered { get; set; }

    public bool SpecialNeeds { get; set; }

    public string Description { get; set; } = string.Empty;

    public DateOnly? RabiesVaccination { get; set; }

    public DateOnly AdmissionDate { get; set; }

    public DateOnly? AdoptedDate { get; set; }

    public DateOnly? Deworming { get; set; }

    public List<IFormFile>? Files { get; set; } = [];

    public List<Guid> RemovedFileIds { get; set; } = [];


    public bool Validate()
    {
        AddNotifications(new ValidationContract()
            .IsNotNullOrEmpty(AddressId.ToString().Trim(), "Animal", "Selecione um endereço para o animal.")
            .IsNotNullOrEmpty(Name?.Trim() ?? "", "Animal",
                "Por favor, insira o nome do Pet")
            .HasMaxLen(Name?.Trim() ?? "", 100, "Animal",
                "O nome deve ter no máximo 100 caracteres.")
            .IsNotNullOrEmpty(Breed?.Trim() ?? "", "Animal",
                "Por favor, insira uma opção de raça válida")
            .HasMaxLen(Breed?.Trim() ?? "", 100, "Animal",
                "A raça deve ter no máximo 100 caracteres.")
            .IsNotNullOrEmpty(Species?.Trim() ?? "", "Animal",
                "Por favor, insira a espécie do Pet")
            .IsTrue(Gender == 'M' || Gender == 'F', "Animal",
                "Por favor, informe o sexo válido: M ou F")
            .IsNotNullOrEmpty(Size?.Trim() ?? "", "Animal",
                "Por favor, insira o porte do Pet")
            .IsNotNullOrEmpty(ApproximateAge?.Trim() ?? "", "Animal",
                "Por favor, insira a idade aproximada")
            .IsNotNullOrEmpty(MainColor?.Trim() ?? "", "Animal",
                "Por favor, insira a cor predominante")
            .HasMaxLen(Description?.Trim() ?? "", 2000, "Animal",
                "A descrição deve ter no máximo 2000 caracteres.")
        );


        return Valid;
    }
}
