using CoracoesPeludos.Enums;
using CoracoesPeludos.Shared.Commands;
using CoracoesPeludos.Shared.Validation;

using Shared.Notifications;

namespace CoracoesPeludos.Classes.Phone.Commands;

public class CreateEditPhoneCommand : Notifiable, ICommand
{
    public Guid? Id { get; set; }
    public Guid? EntityId { get; set; }
    public required string Number { get; set; }
    public bool IsWhatsapp { get; set; }
    public EntityTypeEnum Label { get; set; }

    public bool Validate()
    {
        AddNotifications(new ValidationContract()
            .IsNotNullOrEmpty(Number, "Phone", "O número de telefone deve ser informado.")
            .HasMaxLen(Number?.Trim() ?? "", 20, "Phone",
                "O número de telefone deve ter no máximo 20 caracteres."));

        return Valid;
    }
}
