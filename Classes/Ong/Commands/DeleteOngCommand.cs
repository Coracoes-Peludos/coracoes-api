using CoracoesPeludos.Shared.Commands;
using CoracoesPeludos.Shared.Validation;

using Shared.Notifications;

namespace CoracoesPeludos.Classes.Ong.Commands;

public class DeleteOngCommand : Notifiable, ICommand
{
  public Guid Id { get; set; }
  public required string InactiveReason { get; set; }

  public bool Validate()
  {
    AddNotifications(new ValidationContract()
      .IsNotNullOrEmpty(InactiveReason?.Trim() ?? "", "Organization",
        "O motivo de inativação deve ser informado.")
      .HasMaxLen(InactiveReason?.Trim() ?? string.Empty, 500, "Organization",
        "O motivo de inativação não pode exceder 500 caracteres.")
    );

    return Valid;
  }
}
