using CoracoesPeludos.Shared.Commands;
using CoracoesPeludos.Shared.Validation;

using Shared.Notifications;

namespace CoracoesPeludos.Classes.Adopter.Commands;

public class CancelAnimalAdoptionCommand : Notifiable, ICommand
{
    public Guid AnimalId { get; set; }
    public Guid AdopterId { get; set; }
    public string AdoptionCancellationReason { get; set; }

    public bool Validate()
    {
        AddNotifications(new ValidationContract()
            .IsNotNullOrEmpty(AdoptionCancellationReason?.Trim() ?? "", "Adopter",
                "O motivo do cancelamento deve ser informado.")
            .HasMaxLen(AdoptionCancellationReason?.Trim() ?? string.Empty, 1500, "Adopter",
                "O motivo do cancelamento não pode exceder 1500 caracteres.")
        );

        return Valid;
    }
}
