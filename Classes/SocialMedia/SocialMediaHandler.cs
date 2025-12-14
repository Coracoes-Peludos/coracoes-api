using CoracoesPeludos.Classes.SocialMedia.Commands;
using CoracoesPeludos.Shared.Commands;

using Shared.Notifications;

namespace CoracoesPeludos.Classes.SocialMedia;

public class SocialMediaHandler(ISocialMediaRepository repository) : Notifiable
{
  public async Task<ICommandResult> Create(CreateEditSocialMediaCommand cmd)
  {
    if (!cmd.Validate())
    {
      AddNotifications(cmd);
      return new CommandResult(false, "Falha na validação dos dados da rede social.",
        Notifications);
    }

    var socialMedia = new SocialMediaClass
    {
      Id = Guid.NewGuid(),
      Name = cmd.Name,
      Link = cmd.Link,
      CreateBy = "",
      Created = DateTime.Now,
    };

    var result = await repository.CreateWithEntityAsync(cmd.EntityId, socialMedia);

    return new CommandResult(result != null,
      result == null
        ? "Não foi possível criar a rede social. Tente novamente."
        : "Rede social criada com sucesso.",
      result);
  }

  public async Task<ICommandResult> Update(CreateEditSocialMediaCommand cmd)
  {
    if (!cmd.Validate())
    {
      AddNotifications(cmd);
      return new CommandResult(false, "Falha na validação dos dados da rede social.",
        Notifications);
    }

    var socialMedia = new SocialMediaClass
    {
      Name = cmd.Name,
      Link = cmd.Link,

      UpdateBy = "",
      Updated = DateTime.Now,
    };

    var result = await repository.UpdateAsync(cmd.Id, socialMedia);

    return new CommandResult(result != null,
      result == null
        ? "Não foi possível atualizar a rede social. Tente novamente."
        : "Rede social atualizada com sucesso.",
      result);
  }

  public async Task<ICommandResult> Delete(Guid id)
  {
    var socialMedia = await repository.GetByIdAsync(id);
    if (socialMedia == null)
    {
      return new CommandResult(false, "Rede social não encontrada.", null);
    }

    await repository.DeleteLogicalAsync(id, updatedBy: "");

    return new CommandResult(true, "Rede social excluída com sucesso.", null);
  }

}
