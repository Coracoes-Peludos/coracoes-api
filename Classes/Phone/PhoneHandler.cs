using CoracoesPeludos.Classes.Phone.Commands;
using CoracoesPeludos.Shared.Commands;

using Shared.Notifications;

namespace CoracoesPeludos.Classes.Phone;

public class PhoneHandler(IPhoneRepository repository) : Notifiable
{
    public async Task<ICommandResult> Create(CreateEditPhoneCommand cmd)
    {
        if (!cmd.Validate())
        {
            AddNotifications(cmd);
            return new CommandResult(false, "Falha na validação dos dados do telefone.",
                Notifications);
        }

        var phone = new PhoneClass
        {
            Id = Guid.NewGuid(),
            Number = cmd.Number,
            IsWhatsapp = cmd.IsWhatsapp,
            Label = cmd.Label,

            CreateBy = "",
            Created = DateTime.Now
        };

        var result = await repository.CreateWithEntityAsync(cmd.EntityId, phone);

        return new CommandResult(result != null,
            result == null
                ? "Não foi possível criar o telefone. Tente novamente."
                : "Telefone criado com sucesso.",
            result);
    }

    public async Task<ICommandResult> Update(CreateEditPhoneCommand cmd)
    {
        if (!cmd.Validate())
        {
            AddNotifications(cmd);
            return new CommandResult(false, "Falha na validação dos dados do telefone.",
                Notifications);
        }

        var phone = new PhoneClass
        {
            Number = cmd.Number,
            IsWhatsapp = cmd.IsWhatsapp,
            Label = cmd.Label,

            UpdateBy = "",
            Updated = DateTime.Now,
        };

        var result = await repository.UpdateAsync(cmd.Id, phone);

        return new CommandResult(result != null,
            result == null
                ? "Não foi possível atualizar o telefone. Tente novamente."
                : "Telefone atualizado com sucesso.",
            result);
    }

    public async Task<ICommandResult> Delete(Guid id)
    {
        var phone = await repository.GetByIdAsync(id);
        if (phone == null)
        {
            return new CommandResult(false, "Telefone não encontrado.", null);
        }

        await repository.DeleteLogicalAsync(id, updatedBy: "");

        return new CommandResult(true, "Telefone excluído com sucesso.", null);
    }

    public async Task<ICommandResult> GetListPhonesByEntityId(Guid entityId)
    {
        var result = new List<PhoneClass>();

        return new CommandResult(
            result.Count > 0,
            result.Count == 0
                ? "Nenhum telefone encontrado para a entidade."
                : "Lista de telefones recuperada com sucesso.",
            result
        );
    }
}
