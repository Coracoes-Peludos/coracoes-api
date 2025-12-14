using CoracoesPeludos.Shared.Commands;
using CoracoesPeludos.Shared.Validation;

using Shared.Notifications;

namespace CoracoesPeludos.Classes.SocialMedia.Commands;

public class CreateEditSocialMediaCommand : Notifiable, ICommand
{
  public Guid? Id { get; set; }
  public Guid? EntityId { get; set; }
  public string EntityType { get; set; }
  public string Name { get; set; } = string.Empty;
  public string Link { get; set; } = string.Empty;

  public bool Validate()
  {
    AddNotifications(new ValidationContract()
      .IsNotNullOrEmpty(Name.Trim(), "SocialMedia", "O nome da rede social deve ser informado.")
      .HasMaxLen(Name.Trim(), 100, "SocialMedia", "O nome da rede social deve ter no máximo 100 caracteres.")
      .IsNotNullOrEmpty(Link.Trim(), "SocialMedia", "O link da rede social deve ser informado.")
      .HasMaxLen(Link.Trim(), 255, "SocialMedia", "O link da rede social deve ter no máximo 255 caracteres."));
    return Valid;
  }
}
