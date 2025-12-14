using AutoMapper;

using CoracoesPeludos.Classes.Address;
using CoracoesPeludos.Classes.Adopter.Commands;
using CoracoesPeludos.Classes.Adopter.Dtos;
using CoracoesPeludos.Classes.Animal;
using CoracoesPeludos.Classes.Animal.Commands;
using CoracoesPeludos.Classes.Email;
using CoracoesPeludos.Classes.Pagination;
using CoracoesPeludos.Classes.Phone;
using CoracoesPeludos.Configs;
using CoracoesPeludos.Enums;
using CoracoesPeludos.Shared.Commands;

using Shared.Notifications;

namespace CoracoesPeludos.Classes.Adopter;

public class AdopterHandler(
    IAdopterRepository repository,
    IPhoneRepository phoneRepository,
    IAddressRepository adrressRepositoty,
    IAnimalRepository animalRepository,
    IEmailService emailService,
    IMapper mapper,
    CoracoesPeludosDbContext dbContext) : Notifiable
{
    public async Task<ICommandResult> GetPaginate(PaginationAdopterParams paginationParams)
    {
        try
        {
            (List<AdopterClass> adopters, var totalCount) = await repository.GetPaginatedAsync(
                paginationParams.PageNumber,
                paginationParams.PageSize,
                paginationParams.Status,
                paginationParams.SearchTerm);

            var adoptersDtos = mapper.Map<List<AdopterClass>, List<AdopterListDto>>(adopters);

            var response = new PagedResponse<AdopterListDto>(
                adoptersDtos,
                paginationParams.PageNumber,
                paginationParams.PageSize,
                totalCount
            );

            return new CommandResult(true, "ONGs recuperadas com sucesso.", response);
        }
        catch (Exception ex)
        {
            var errorData = new
            {
                Error = ex.Message,
                StackTrace = ex.StackTrace
            };

            return new CommandResult(false, "Erro ao recuperar ONGs.", errorData);
        }
    }

    public async Task<ICommandResult> CreateAdopter(CreateAdopterCommand cmd)
    {
        if (!cmd.Validate())
        {
            AddNotifications(cmd);
            return new CommandResult(false, "Falha na validação dos dados.", Notifications);
        }

        await using var transaction = await dbContext.Database.BeginTransactionAsync();
        try
        {
            var adopter = new AdopterClass
            {
                Id = Guid.NewGuid(),
                Name = cmd.Name,
                Cpf = cmd.Cpf,
                BirthDate = cmd.BirthDate,
                Email = cmd.Email,
                Status = AdopterStatus.PENDENTE,
                AgreesToTerms = cmd.agreesToTerms,
                Address = cmd.Address,
                Phone = cmd.Phone,
                LgpdConsent = cmd.lgpdConsent
            };

            var adopterCreated = await repository.CreateAsync(cmd.AnimalId, adopter);

            if (adopterCreated == null)
            {
                return new CommandResult(false, "Erro ao realizar cadastro.", null);
            }

            await animalRepository.ChangeStatusAsync(cmd.AnimalId, StatusAdocao.EMPROCESSO);
            await transaction.CommitAsync();
            return new CommandResult(true, "Cadastro realizado com sucesso.", null);
        }
        catch (Exception ex)
        {
            await transaction.RollbackAsync();
            return new CommandResult(false,
                $"Não foi possível realizar cadastro. Erro: {ex.Message}", Notifications);
        }
    }

    public async Task<ICommandResult> GetById(Guid id)
    {
        try
        {
            var adopter = await repository.GetByIdAsync(id);

            return adopter == null
                ? new CommandResult(false, "Adotante não encontrado.", null)
                : new CommandResult(true, "Adotante encontrado com sucesso.", adopter);
        }
        catch (Exception ex)
        {
            return new CommandResult(false, $"Erro ao buscar adotante. Detalhes: {ex.Message}",
                null);
        }
    }

    public async Task<ICommandResult> Delete(Guid id)
    {
        var adopter = await repository.GetAdopterByIdAsync(id);
        if (adopter == null)
        {
            return new CommandResult(false, "Adotante não encontrado.", null);
        }

        await repository.DeleteLogicalAsync(id);

        return new CommandResult(true, "Adotante excluído com sucesso.", null);
    }

    public async Task<ICommandResult> ApproveAnimalAdoption(ApproveAnimalAdoptionCommand cmd)
    {
        var animal = await animalRepository.GetByIdAsync(cmd.AnimalId);
        var adopter = await repository.GetByIdAsync(cmd.AdopterId);

        if (animal == null)
        {
            return new CommandResult(false, "Animal não encontrado.", null);
        }

        if (adopter == null)
        {
            return new CommandResult(false, "Adotante não encontrado.", null);
        }

        // Atualiza status e datas
        animal.AdoptionStatus = StatusAdocao.ADOTADO;
        animal.AdoptedDate = DateOnly.FromDateTime(DateTime.Now);

        adopter.Status = AdopterStatus.APROVADO;

        // Atualiza cada entidade em seu repositório
        await animalRepository.UpdateAsync(animal.Id, animal);
        await repository.UpdateAsync(adopter);

        // Envia e-mail (opcional)
        if (!string.IsNullOrWhiteSpace(animal.Name))
        {
            await emailService.SendAdoptionApprovalEmailAsync(adopter.Email, adopter.Name, animal.Name);
        }

        return new CommandResult(true, "Adoção aprovada com sucesso.", null);
    }


    public async Task<ICommandResult> CancelAnimalAdoption(CancelAnimalAdoptionCommand cmd)
    {
        if (!cmd.Validate())
        {
            AddNotifications(cmd);
            return new CommandResult(false, "Falha no cancelamento da adoção.",
                Notifications);
        }

        var animal = await animalRepository.GetByIdAsync(cmd.AnimalId);
        var adopter = await repository.GetAdopterByIdAsync(cmd.AdopterId);

        if (animal == null)
        {
            return new CommandResult(false, "Animal não encontrado.", null);
        }

        if (adopter == null)
        {
            return new CommandResult(false, "Adotante não encontrado.", null);
        }

        if (adopter.Status != AdopterStatus.PENDENTE)
        {
            return new CommandResult(false, "A adoção não está em processo e não pode ser cancelada.", null);
        }

        animal.AdoptionStatus = StatusAdocao.DISPONIVEL;
        animal.AdoptedDate = null;

        adopter.Status = AdopterStatus.CANCELADO;
        adopter.AdoptionCancellationReason = cmd.AdoptionCancellationReason;

        await repository.UpdateStatusAsync(animal, adopter);

        if (animal.Name != null)
        {
            await emailService.SendAdoptionCanceledEmailAsync(
                adopter.Email,
                adopter.Name,
                animal.Name,
                cmd.AdoptionCancellationReason
            );
        }

        return new CommandResult(true, "A adoção cancelada com sucesso.", null);
    }
}
