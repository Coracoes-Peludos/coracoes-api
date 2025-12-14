using CoracoesPeludos.Shared.Commands;
using CoracoesPeludos.Shared.Validation;

using Shared.Notifications;

namespace CoracoesPeludos.Classes.Ong.Commands;

public class ActiveOngStatusCommand : Notifiable, ICommand
{
  public Guid Id { get; set; }
  public bool IsActive { get; set; }
  public string? InactiveReason { get; set; }

  public bool Validate()
  {
    var contract = new ValidationContract();

    if (!IsActive)
    {
      contract
        .IsNotNullOrEmpty(InactiveReason?.Trim() ?? "", "Organization",
          "O motivo da inativação deve ser informado.")
        .HasMaxLen(InactiveReason?.Trim() ?? "", 500, "Organization",
          "O motivo da inativação deve ter no máximo 500 caracteres.");
    }

    AddNotifications(contract);
    return Valid;
  }
}
