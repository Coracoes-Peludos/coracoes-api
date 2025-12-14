using CoracoesPeludos.Classes.Address.Commands;
using CoracoesPeludos.Shared.Commands;

using Shared.Notifications;

namespace CoracoesPeludos.Classes.Address;

public class AddressHandler(IAddressRepository repository) : Notifiable
{
    public async Task<ICommandResult> Create(CreateEditAddressCommand cmd)
    {
        if (!cmd.Validate())
        {
            AddNotifications(cmd);
            return new CommandResult(false, "Falha na validação dos dados do endereço.",
                Notifications);
        }

        var address = new AddressClass
        {
            Id = Guid.NewGuid(),
            Cep = cmd.Cep,
            Uf = cmd.Uf,
            City = cmd.City,
            Neighborhood = cmd.Neighborhood,
            Street = cmd.Street,
            Number = cmd.Number,
            Complement = cmd.Complement,
            Geo = cmd.Geo,
            CreateBy = "",
            Created = DateTime.Now,
        };

        var result = await repository.CreateWithEntityAsync(cmd.EntityId, address);

        return new CommandResult(result != null,
            result == null
                ? "Não foi possível criar o endereço. Tente novamente."
                : "Endereço criado com sucesso.",
            result);
    }

    public async Task<ICommandResult> Update(CreateEditAddressCommand cmd)
    {
        if (!cmd.Validate())
        {
            AddNotifications(cmd);
            return new CommandResult(false, "Falha na validação dos dados do endereço.",
                Notifications);
        }

        var address = new AddressClass
        {
            Cep = cmd.Cep,
            Uf = cmd.Uf,
            City = cmd.City,
            Neighborhood = cmd.Neighborhood,
            Street = cmd.Street,
            Number = cmd.Number,
            Complement = cmd.Complement,
            Geo = cmd.Geo,

            UpdateBy = "",
            Updated = DateTime.Now,
        };

        var result = await repository.UpdateAsync(cmd.Id, address);

        return new CommandResult(result != null,
            result == null
                ? "Não foi possível atualizar o endereço. Tente novamente."
                : "Endereço atualizado com sucesso.",
            result);
    }

    public async Task<ICommandResult> Delete(Guid id)
    {
        var address = await repository.GetByIdAsync(id);
        if (address == null)
        {
            return new CommandResult(false, "Endereço não encontrado.", null);
        }

        await repository.DeleteLogicalAsync(id, updatedBy: "");

        return new CommandResult(true, "Endereço excluído com sucesso.", null);
    }

    public async Task<ICommandResult> GetListAddressByEntityId(Guid entityId)
    {
        var result = new List<AddressClass>();

        return new CommandResult(
            result.Count > 0,
            result.Count == 0
                ? "Nenhum endereço encontrado para a entidade."
                : "Lista de endereços recuperada com sucesso.",
            result
        );
    }
}
