using System.Text.Json.Serialization;

using CoracoesPeludos.Classes.Address.Commands;
using CoracoesPeludos.Enums;
using CoracoesPeludos.Shared.Validation;

using Shared.Notifications;

namespace CoracoesPeludos.Classes.Commands;

public class CreateEditLostFoundAnimalCommand : Notifiable
{
    public Guid? Id { get; set; }

    public Guid UserId { get; set; }

    public string? Name { get; set; }
    public string? Breed { get; set; } = "SRD";
    public string Species { get; set; } = null!;
    public char Gender { get; set; }
    public string? Size { get; set; }
    public string? ApproximateAge { get; set; }
    public string? MainColor { get; set; }
    public string? Description { get; set; }
    public DateOnly? LastSeenDate { get; set; }


    [JsonPropertyName("address")]
    public AddressCommand? Address { get; set; }

    // Reporter
    public string ReporterName { get; set; } = null!;
    public string ReporterEmail { get; set; } = null!;
    public string ReporterPhone { get; set; } = null!;

    public StatusAdocao Status { get; set; } = StatusAdocao.PERDIDO;
    public DateOnly? FoundDate { get; set; }

    public IList<IFormFile>? Files { get; set; }
    public IList<Guid>? FilesToRemove { get; set; }


    public bool Validate()
    {
        AddNotifications(new ValidationContract()
            .IsNotNullOrEmpty(Name, nameof(Name), "Nome é obrigatório")
            .IsNotNullOrEmpty(Species, nameof(Species), "Espécie é obrigatória")
            .IsNotNullOrEmpty(ReporterName, nameof(ReporterName), "Nome do informante é obrigatório")
            .IsNotNullOrEmpty(ReporterEmail, nameof(ReporterEmail), "Email do informante é obrigatório")
            .IsEmail(ReporterEmail, nameof(ReporterEmail), "Email inválido")
            .IsNotNullOrEmpty(ReporterPhone, nameof(ReporterPhone), "Telefone do informante é obrigatório")
        );

        return !Invalid;
    }
}
