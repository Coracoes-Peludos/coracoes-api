using AutoMapper;

using CoracoesPeludos.Classes.Address;
using CoracoesPeludos.Classes.Commands;
using CoracoesPeludos.Classes.Dtos;
using CoracoesPeludos.Classes.File;
using CoracoesPeludos.Classes.Pagination;
using CoracoesPeludos.Configs;
using CoracoesPeludos.Enums;
using CoracoesPeludos.Shared.Commands;

using Shared.Notifications;

namespace CoracoesPeludos.Classes;

public class LostFoundAnimalHandler(
    ILostFoundAnimalRepository repository,
    IAddressRepository addressRepository,
    FileHandler fileHandler,
    IMapper mapper,
    CoracoesPeludosDbContext dbContext) : Notifiable
{
    public async Task<ICommandResult> GetPaginate(PaginationLostFoundParams paginationParams)
    {
        try
        {
            (List<LostFoundAnimalClass> items, var totalCount) = await repository.GetPaginatedAsync(
                paginationParams.PageNumber,
                paginationParams.PageSize,
                paginationParams.UserId,
                paginationParams.SearchTerm,
                paginationParams.Species,
                paginationParams.Statuses,
                paginationParams.Ages,
                paginationParams.Sizes,
                paginationParams.Genders,
                paginationParams.Colors
            );

            var dtos = mapper.Map<List<LostFoundAnimalClass>, List<LostFoundAnimalListDto>>(items);
            var response = new PagedResponse<LostFoundAnimalListDto>(
                dtos,
                paginationParams.PageNumber,
                paginationParams.PageSize,
                totalCount
            );

            return new CommandResult(true, "Lista de achados e perdidos recuperada com sucesso.", response);
        }
        catch (Exception ex)
        {
            return new CommandResult(false, "Erro ao recuperar registros.", new { ex.Message, ex.StackTrace });
        }
    }

    public async Task<ICommandResult> GetById(Guid id)
    {
        if (id == Guid.Empty)
        {
            return new CommandResult(false, "ID inválido.", null);
        }

        var item = await repository.GetByIdAsync(id);
        return item == null
            ? new CommandResult(false, "Registro não encontrado.", null)
            : new CommandResult(true, "Registro recuperado com sucesso.", mapper.Map<LostFoundAnimalListDto>(item));
    }

    public async Task<ICommandResult> Create(CreateEditLostFoundAnimalCommand cmd)
    {
        if (!cmd.Validate())
        {
            AddNotifications(cmd);
            return new CommandResult(false, "Erro ao criar registro", Notifications);
        }

        await using var transaction = await dbContext.Database.BeginTransactionAsync();
        try
        {
            var entity = new LostFoundAnimalClass
            {
                Id = Guid.NewGuid(),
                UserId = cmd.UserId,
                Name = cmd.Name,
                Breed = cmd.Breed,
                Species = cmd.Species,
                Gender = cmd.Gender,
                Size = cmd.Size,
                ApproximateAge = cmd.ApproximateAge,
                MainColor = cmd.MainColor,
                Description = cmd.Description,
                LastSeenDate = cmd.LastSeenDate,
                ReporterName = cmd.ReporterName,
                ReporterEmail = cmd.ReporterEmail,
                ReporterPhone = cmd.ReporterPhone,
                Status = cmd.Status,
                FoundDate = cmd.FoundDate
            };
            if (cmd.Address != null)
            {
                var savedAddress =
                    await addressRepository.CreateByCommand(cmd.Address, entity.Id, EntityTypeEnum.LOST_FOUND);
                entity.AddressId = savedAddress.Id;
            }


            var result = await repository.CreateAsync(entity);

            if (cmd.Files?.Count > 0)
            {
                foreach (var file in cmd.Files)
                {
                    await fileHandler.UploadAndSaveAsync(file, result.Id, EntityTypeEnum.LOST_FOUND);
                }
            }


            await transaction.CommitAsync();
            return new CommandResult(true, "Registro criado com sucesso!", null);
        }
        catch (Exception ex)
        {
            await transaction.RollbackAsync();
            return new CommandResult(false, $"Erro ao criar registro: {ex.Message}", Notifications);
        }
    }

    public async Task<ICommandResult> Update(CreateEditLostFoundAnimalCommand cmd)
    {
        if (!cmd.Validate())
        {
            AddNotifications(cmd);
            return new CommandResult(false, "Erro ao editar registro", Notifications);
        }

        await using var transaction = await dbContext.Database.BeginTransactionAsync();
        try
        {
            var result = await repository.GetByIdAsync(cmd.Id.Value);
            if (result == null)
            {
                return new CommandResult(false, "Registro não encontrado.", null);
            }

            // Atualiza campos do animal
            result.Name = cmd.Name;
            result.Breed = cmd.Breed;
            result.Species = cmd.Species;
            result.Gender = cmd.Gender;
            result.Size = cmd.Size;
            result.ApproximateAge = cmd.ApproximateAge;
            result.MainColor = cmd.MainColor;
            result.Description = cmd.Description;
            result.LastSeenDate = cmd.LastSeenDate;
            result.ReporterName = cmd.ReporterName;
            result.ReporterEmail = cmd.ReporterEmail;
            result.ReporterPhone = cmd.ReporterPhone;
            result.Status = cmd.Status;
            result.FoundDate = cmd.FoundDate;

            // 🔵 ATUALIZAÇÃO DO ENDEREÇO
            if (cmd.Address != null)
            {
                if (result.AddressId == null)
                {
                    // Criar novo address (caso registro antigo não tenha)
                    var created = await addressRepository.CreateByCommand(
                        cmd.Address, result.Id, EntityTypeEnum.LOST_FOUND
                    );

                    result.AddressId = created.Id;
                }
                else
                {
                    // Atualizar o endereço existente
                    cmd.Address.Id = result.AddressId; // garantir o vínculo
                    await addressRepository.CreateOrUpdateByCommand(
                        [cmd.Address],
                        result.Id,
                        EntityTypeEnum.LOST_FOUND
                    );
                }
            }

            // Salva animal
            await dbContext.SaveChangesAsync();

            // 🔵 Remover arquivos
            if (cmd.FilesToRemove?.Count > 0)
            {
                foreach (var fileId in cmd.FilesToRemove)
                {
                    await fileHandler.DeleteAsync(fileId);
                }
            }

            if (cmd.Files?.Count > 0)
            {
                foreach (var file in cmd.Files)
                {
                    await fileHandler.UploadAndSaveAsync(file, result.Id, EntityTypeEnum.LOST_FOUND);
                }
            }

            await transaction.CommitAsync();
            return new CommandResult(true, "Registro editado com sucesso!", result);
        }
        catch (Exception ex)
        {
            await transaction.RollbackAsync();
            return new CommandResult(false, $"Erro ao editar registro: {ex.Message}", null);
        }
    }


    public async Task<ICommandResult> Delete(Guid id)
    {
        var result = await repository.DeleteLogicalAsync(id);
        return result != null
            ? new CommandResult(true, "Registro excluído com sucesso.", null)
            : new CommandResult(false, "Erro ao excluir registro.", null);
    }

    public async Task<ICommandResult> ChangeStatus(Guid id, string status)
    {
        if (id == Guid.Empty)
        {
            return new CommandResult(false, "ID inválido.", null);
        }

        if (!Enum.TryParse<StatusAdocao>(status, true, out var parsed))
        {
            return new CommandResult(false, "Status inválido.", null);
        }

        await repository.ChangeStatusAsync(id, parsed);
        return new CommandResult(true, "Status alterado com sucesso.", null);
    }
}
