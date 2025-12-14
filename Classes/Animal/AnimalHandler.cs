using AutoMapper;

using CoracoesPeludos.Classes.Address;
using CoracoesPeludos.Classes.Adopter;
using CoracoesPeludos.Classes.Animal.Commands;
using CoracoesPeludos.Classes.Animal.Dtos;
using CoracoesPeludos.Classes.Email;
using CoracoesPeludos.Classes.File;
using CoracoesPeludos.Classes.Pagination;
using CoracoesPeludos.Configs;
using CoracoesPeludos.Enums;
using CoracoesPeludos.Shared.Commands;

using Shared.Notifications;

namespace CoracoesPeludos.Classes.Animal;

public class AnimalHandler(
    IAnimalRepository repository,
    IAdopterRepository adopterRepository,
    IEmailService emailService,
    FileHandler fileHandler,
    IMapper mapper,
    CoracoesPeludosDbContext dbContext)
    : Notifiable
{
    public async Task<ICommandResult> GetPaginate(PaginationAnimalParams paginationParams)
    {
        try
        {
            (List<AnimalClass> animais, var totalCount) = await repository.GetPaginatedAsync(
                paginationParams.PageNumber,
                paginationParams.PageSize,
                paginationParams.OngIds,
                paginationParams.SearchTerm,
                paginationParams.Species,
                paginationParams.Statuses,
                paginationParams.Ages,
                paginationParams.Sizes,
                paginationParams.Genders,
                paginationParams.Colors);
            var ongDtos = mapper.Map<List<AnimalClass>, List<AnimalListDto>>(animais);
            var response = new PagedResponse<AnimalListDto>(
                ongDtos,
                paginationParams.PageNumber,
                paginationParams.PageSize,
                totalCount
            );

            return new CommandResult(true, "Lista de animais recuperada com sucesso.", response);
        }
        catch (Exception ex)
        {
            return new CommandResult(false, "Erro ao recuperar animais.", new
            {
                ex.Message,
                ex.StackTrace
            });
        }
    }

    public async Task<ICommandResult> GetById(Guid id)
    {
        if (id == Guid.Empty)
        {
            return new CommandResult(false, "O ID do animal é inválido.", null);
        }

        var animal = await repository.GetByIdAsync(id);

        if (animal == null)
        {
            return new CommandResult(false, "Animal não encontrado.", null);
        }

        if (animal.OngClass != null && animal.Address != null)
        {
            animal.OngClass.Addresses = new List<AddressClass> { animal.Address };
        }

        var dto = mapper.Map<AnimalClass, AnimalListDto>(animal);

        return new CommandResult(true, "Animal buscado com sucesso!", dto);
    }


    public async Task<ICommandResult> Create(CreateEditAnimalCommand cmd)
    {
        if (!cmd.Validate())
        {
            AddNotifications(cmd);
            return new CommandResult(false, "Erro ao criar Animal", Notifications);
        }

        await using var transaction = await dbContext.Database.BeginTransactionAsync();

        try
        {
            var animal = new AnimalClass
            {
                Id = Guid.NewGuid(),
                AdoptionStatus = cmd.AdoptionStatus,
                Name = cmd.Name,
                Breed = cmd.Breed,
                Species = cmd.Species,
                Gender = cmd.Gender,
                Size = cmd.Size,
                ApproximateAge = cmd.ApproximateAge,
                MainColor = cmd.MainColor,
                Neutered = cmd.Neutered,
                SpecialNeeds = cmd.SpecialNeeds,
                Description = cmd.Description,
                RabiesVaccination = cmd.RabiesVaccination,
                Deworming = cmd.Deworming,
                AdmissionDate = cmd.AdmissionDate,
                OngId = cmd.OngId,
                AddressId = cmd.AddressId,
                AdoptedDate = cmd.AdoptedDate
            };

            var result = await repository.CreateAsync(cmd.OngId, animal);

            if (cmd.Files?.Count > 0)
            {
                foreach (var file in cmd.Files)
                {
                    await fileHandler.UploadAndSaveAsync(file, result.Id, EntityTypeEnum.ANIMAL);
                }
            }

            await transaction.CommitAsync();

            return new CommandResult(true, "Animal criado com sucesso!",
                mapper.Map<AnimalClass, AnimalListDto>(result));
        }
        catch (Exception ex)
        {
            await transaction.RollbackAsync();
            return new CommandResult(false, $"Erro ao criar animal: {ex.Message}", Notifications);
        }
    }


    public async Task<ICommandResult> Update(CreateEditAnimalCommand cmd)
    {
        if (!cmd.Validate())
        {
            AddNotifications(cmd);
            return new CommandResult(false, "Erro ao editar Animal", Notifications);
        }

        await using var transaction = await dbContext.Database.BeginTransactionAsync();

        try
        {
            var result = await repository.UpdateAsync(cmd.Id, new AnimalClass
            {
                AdoptionStatus = cmd.AdoptionStatus,
                Name = cmd.Name,
                Breed = cmd.Breed,
                Species = cmd.Species,
                Gender = cmd.Gender,
                Size = cmd.Size,
                ApproximateAge = cmd.ApproximateAge,
                MainColor = cmd.MainColor,
                Neutered = cmd.Neutered,
                SpecialNeeds = cmd.SpecialNeeds,
                Description = cmd.Description,
                RabiesVaccination = cmd.RabiesVaccination,
                Deworming = cmd.Deworming,
                AdmissionDate = cmd.AdmissionDate,
                AddressId = cmd.AddressId,
                AdoptedDate = cmd.AdoptedDate
            });

            if (result == null)
            {
                return new CommandResult(false, "Animal não encontrado.", null);
            }

            // =============== REMOVER ARQUIVOS ===============
            if (cmd.RemovedFileIds?.Count > 0)
            {
                foreach (var fileId in cmd.RemovedFileIds)
                {
                    await fileHandler.DeleteAsync(fileId);
                }
            }

            // =============== ADICIONAR NOVOS ARQUIVOS ===============
            if (cmd.Files?.Count > 0)
            {
                foreach (var file in cmd.Files)
                {
                    await fileHandler.UploadAndSaveAsync(file, result.Id, EntityTypeEnum.ANIMAL);
                }
            }

            await transaction.CommitAsync();

            return new CommandResult(true, "Animal editado com sucesso!", result);
        }
        catch (Exception ex)
        {
            await transaction.RollbackAsync();
            return new CommandResult(false, $"Erro ao editar animal: {ex.Message}", null);
        }
    }


    public async Task<ICommandResult> Delete(Guid id)
    {
        var animal = await repository.GetByIdAsync(id);
        var adopter = await adopterRepository.GetAdopterByAnimalId(id);

        if (adopter is { Status: AdopterStatus.PENDENTE })
        {
            adopter.Status = AdopterStatus.CANCELADO;

            // Motivo padrão
            const string reason = "O animal foi removido do sistema pela instituição.";
            adopter.AdoptionCancellationReason = reason;

            await adopterRepository.UpdateAsync(adopter);

            if (animal?.Name != null)
            {
                await emailService.SendAdoptionCanceledEmailAsync(
                    adopter.Email,
                    adopter.Name,
                    animal.Name,
                    reason
                );
            }
        }

        var result = await repository.DeleteLogicalAsync(id);

        return result != null
            ? new CommandResult(true, "Animal excluído com sucesso.", null)
            : new CommandResult(false, "Erro ao excluir o animal.", null);
    }
}
