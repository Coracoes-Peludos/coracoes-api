using AutoMapper;

using CoracoesPeludos.Classes.Address;
using CoracoesPeludos.Classes.Email;
using CoracoesPeludos.Classes.File;
using CoracoesPeludos.Classes.Ong.Branches;
using CoracoesPeludos.Classes.Ong.Commands;
using CoracoesPeludos.Classes.Ong.Coordenador;
using CoracoesPeludos.Classes.Ong.Dtos;
using CoracoesPeludos.Classes.Pagination;
using CoracoesPeludos.Classes.Phone;
using CoracoesPeludos.Classes.Phone.Commands;
using CoracoesPeludos.Classes.SocialMedia;
using CoracoesPeludos.Classes.User;
using CoracoesPeludos.Classes.User.DTO;
using CoracoesPeludos.Configs;
using CoracoesPeludos.Enums;
using CoracoesPeludos.Shared.Commands;
using CoracoesPeludos.Shared.Utils;

using Shared.Notifications;

namespace CoracoesPeludos.Classes.Ong;

public class OngHandler(
    IOngRepository repository,
    IAddressRepository addressRepository,
    IPhoneRepository phoneRepository,
    ISocialMediaRepository socialMediaRepository,
    IUserRepository userRepository,
    IEmailService emailService,
    IBranchRepository branchRepository,
    ICoordenadorRepository coordenadorRepository,
    FileHandler fileHandler,
    CoracoesPeludosDbContext dbContext,
    IMapper mapper,
    IConfiguration configuration)
    : Notifiable
{
    public async Task<ICommandResult> GetPaginate(PaginationOngParams paginationParams)
    {
        try
        {
            (List<OngClass> ongs, var totalCount) = await repository.GetPaginatedAsync(
                paginationParams.PageNumber,
                paginationParams.PageSize,
                paginationParams.Status,
                paginationParams.SearchTerm,
                paginationParams.SortBy,
                paginationParams.SortDescending);
            var ongDtos = mapper.Map<List<OngClass>, List<OngListDto>>(ongs);

            var response = new PagedResponse<OngListDto>(
                ongDtos,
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

    public async Task<ICommandResult> GetOngByID(Guid id)
    {
        try
        {
            if (id == Guid.Empty)
            {
                return new CommandResult(false, "O ID da ONG informado é inválido.", null);
            }

            var ong = await repository.GetByIdAsync(id);

            return ong == null
                ? new CommandResult(false, "ONG não encontrada.", null)
                : new CommandResult(true, "ONG recuperada com sucesso.", mapper.Map<OngClass, OngListDto>(ong));
        }
        catch (Exception ex)
        {
            return new CommandResult(false, "Ocorreu um erro ao tentar recuperar a ONG.", ex);
        }
    }


    public async Task<ICommandResult> GetActiveOngsWithAvailablePetsAsync()
    {
        try
        {
            var list = await repository.GetActiveOngsWithAvailablePetsAsync();
            return list == null
                ? new CommandResult(false, "ONG não encontrada.", null)
                : new CommandResult(true, "ONG recuperada com sucesso.",
                    mapper.Map<List<OngClass>, List<OngMinimalListDto>>(list));
        }
        catch (Exception ex)
        {
            return new CommandResult(false, "Ocorreu um erro ao tentar recuperar a ONG.", ex);
        }
    }


    public async Task<ICommandResult> GetAll()
    {
        var ongList = await repository.GetAllAsync();
        return new CommandResult(true, "ONGs recuperadas com sucesso.", ongList);
    }

    public async Task<ICommandResult> Create(CreateOngCommand cmd)
    {
        if (!cmd.Validate())
        {
            AddNotifications(cmd);
            return new CommandResult(false, "Falha na validação dos dados da ONG.",
                Notifications);
        }

        await using var transaction = await dbContext.Database.BeginTransactionAsync();
        try
        {
            var ong = new OngClass
            {
                Name = cmd.Ong.Name,
                Email = cmd.Ong.Email,
                Status = StatusCadastroOng.PENDENTE,
                DateCreated = cmd.Ong.CreatedDate,
                Description = cmd.Ong.Description,
            };

            var ongCriada = await repository.CreateAsync(ong);
            var coordenador = await coordenadorRepository.CreateByCommand(cmd.Coordenador, ongCriada);
            ongCriada.Coordenador = coordenador;

            if (cmd.Ong.Tel != null)
            {
                var phone = new PhoneCommand
                {
                    Number = cmd.Ong.Tel,
                    IsWhatsapp = cmd.Ong.IsWhatsapp ?? false
                };
                await phoneRepository.CreateOrUpdateByCommand([phone], ongCriada.Id, EntityTypeEnum.ONG);
            }

            if (cmd.Socials.Count > 0)
            {
                await socialMediaRepository.CreateOrUpdateByCommand(cmd.Socials, ongCriada.Id, EntityTypeEnum.ONG);
            }

            if (cmd.Address != null)
            {
                await addressRepository.CreateOrUpdateByCommand([cmd.Address], ongCriada.Id, EntityTypeEnum.ONG);
            }

            await transaction.CommitAsync();

            return new CommandResult(true, "ONG criada com sucesso.", null);
        }
        catch (Exception ex)
        {
            await transaction.RollbackAsync();
            return new CommandResult(false, $"Não foi possível criar a ONG. Erro: {ex.Message}",
                Notifications);
        }
    }

    public async Task<ICommandResult> Edit(UpdateOngCommand cmd)
    {
        if (!cmd.Validate())
        {
            AddNotifications(cmd);
            return new CommandResult(false, "Falha na validação dos dados da ONG.",
                Notifications);
        }

        if (cmd.Ong.Id == null)
        {
            return new CommandResult(false, "Id da ong não esta presente.",
                Notifications);
        }

        var id = cmd.Ong.Id.Value;

        if (cmd.Coordenador != null)
        {
            await coordenadorRepository.UpdateByCommand(cmd.Coordenador);
        }

        // Telefones
        if (cmd.Ong.Phones.Count > 0)
        {
            await phoneRepository.CreateOrUpdateByCommand(cmd.Ong.Phones, id, EntityTypeEnum.ONG);
        }

        // Redes sociais
        if (cmd.Socials.Count > 0)
        {
            await socialMediaRepository.CreateOrUpdateByCommand(cmd.Socials, id, EntityTypeEnum.ONG);
        }

        // Endereço
        if (cmd.Address != null)
        {
            await addressRepository.CreateOrUpdateByCommand([cmd.Address], id, EntityTypeEnum.ONG);
        }

        // Filiais
        if (cmd.Branches.Count > 0)
        {
            await ProcessBranches(cmd.Branches, id);
        }

        if (cmd.ProfilePicture != null)
        {
            var file = await fileHandler.CreateFileAsync(cmd.ProfilePicture, id, EntityTypeEnum.ONG);
            cmd.Ong.ProfilePictureId = file.Id;
        }

        var result = await repository.UpdateAsync(id, cmd.Ong);

        return new CommandResult(
            result != null,
            result == null ? "ONG não encontrada." : "ONG atualizada com sucesso.",
            mapper.Map<OngClass, OngListDto>(result)
        );
    }

    private async Task ProcessBranches(List<BranchCommand> branches, Guid ongId)
    {
        foreach (var branchCmd in branches)
        {
            // CORREÇÃO 1: Definir o ID de forma definitiva aqui
            // Se veio nulo, geramos agora e JÁ ATUALIZAMOS O COMANDO
            branchCmd.Id ??= Guid.NewGuid();

            var branchId = branchCmd.Id.Value;

            // Verifica se existe no banco (note que agora usamos o branchId garantido)
            var existingBranch = await branchRepository.GetByIdAsync(branchId);

            if (existingBranch != null)
            {
                // Atualizar filial existente
                existingBranch.Name = branchCmd.Name;
                existingBranch.Description = branchCmd.Description;
                existingBranch.Active = branchCmd.Active;
                // Se tiver outras propriedades para atualizar no objeto pai, faça aqui

                await branchRepository.UpdateAsync(existingBranch);
            }
            else
            {
                // Criar nova filial
                var newBranch = new OngBranchesClass
                {
                    Id = branchId, // Usamos o ID que acabamos de gerar/atribuir
                    Name = branchCmd.Name,
                    Description = branchCmd.Description,
                    Active = branchCmd.Active,
                    OngId = ongId
                };

                await branchRepository.CreateAsync(newBranch);
            }

            // Processar endereço da filial
            if (branchCmd.Address != null)
            {
                await addressRepository.CreateOrUpdateByCommand(
                    [branchCmd.Address],
                    branchId,
                    EntityTypeEnum.FILIAL_ONG
                );
            }

            // Processar telefones da filial
            if (branchCmd.Phones.Count > 0)
            {
                await phoneRepository.CreateOrUpdateByCommand(
                    branchCmd.Phones,
                    branchId,
                    EntityTypeEnum.FILIAL_ONG
                );
            }

            // Processar redes sociais da filial
            if (branchCmd.Socials.Count > 0)
            {
                await socialMediaRepository.CreateOrUpdateByCommand(
                    branchCmd.Socials,
                    branchId,
                    EntityTypeEnum.FILIAL_ONG
                );
            }
        }

        // Agora, quando chamar isso, a lista 'branches' já terá os IDs preenchidos
        // para os itens novos, evitando que eles sejam excluídos.
        await RemoveDeletedBranches(branches, ongId);
    }

    private async Task RemoveDeletedBranches(List<BranchCommand> currentBranches, Guid ongId)
    {
        var existingBranches = await branchRepository.GetByOngIdAsync(ongId);
        var currentBranchIds = currentBranches
            .Where(b => b.Id.HasValue)
            .Select(b => b.Id.Value)
            .ToHashSet();

        foreach (var existingBranch in existingBranches)
        {
            if (!currentBranchIds.Contains(existingBranch.Id))
            {
                await branchRepository.DeleteAsync(existingBranch.Id);
            }
        }
    }

    public async Task<ICommandResult> EnableDisableOngStatusAsync(ActiveOngStatusCommand cmd)
    {
        if (!cmd.Validate())
        {
            AddNotifications(cmd);
            return new CommandResult(false, "Falha na validação dos dados da ONG.", Notifications);
        }

        var ong = await repository.GetByIdAsync(cmd.Id);
        if (ong == null)
        {
            return new CommandResult(false, "ONG não encontrada.", null);
        }

        ong.Status = cmd.IsActive ? StatusCadastroOng.ATIVO : StatusCadastroOng.INATIVO;
        ong.InactiveReason = cmd.IsActive ? null : cmd.InactiveReason;

        await repository.EnableDisableOngStatusAsync(ong, cmd.IsActive);


        var dto = new
        {
            ongID = ong.Id,
            email = ong.Email,
        };

        return new CommandResult(true,
            cmd.IsActive
                ? "ONG ativada com sucesso."
                : "ONG inativada com sucesso.",
            dto);
    }

    public async Task<ICommandResult> Delete(Guid ongId)
    {
        var ong = await repository.GetByIdAsync(ongId);
        if (ong == null)
        {
            return new CommandResult(false, "ONG não encontrada.", null);
        }

        ong.Excluded = true;

        var result = await repository.DeleteLogicalAsync(ong);

        return new CommandResult(result != null,
            result == null ? "Falha ao excluir ONG." : "ONG excluída com sucesso.",
            null);
    }

    public async Task<ICommandResult> ApproveOngAccess(ApproveOngCommand cmd)
    {
        if (cmd.OngId == Guid.Empty)
        {
            return new CommandResult(false, "ONG não encontrada.", null);
        }

        var ong = await repository.GetByIdAsync(cmd.OngId);
        if (ong == null)
        {
            return new CommandResult(false, "ONG não encontrada no banco de dados.", null);
        }

        if (cmd.IsApproved)
        {
            var firstAccessCode = CodeGenerator.GenerateAlphanumericCode(8);

            var userId = Guid.NewGuid();

            var userOng = new UserClass
            {
                Id = userId,
                Name = ong.Name,
                Email = ong.Email,
                FirstAccessCode = firstAccessCode,
                Permissions = new List<UserPermission>
                {
                    new UserPermission
                    {
                        Id = Guid.NewGuid(),
                        UserId = userId,
                        Permission = UserPermissions.ONG
                    }
                },
                OngId = ong.Id,
                isActive = false
            };

            await userRepository.CreateAsync(userOng);
            await repository.UpdateStatusAsync(ong.Id,
                cmd.Observation == null ? StatusCadastroOng.APROVADO : StatusCadastroOng.APROVADO_OBSERVACAO,
                ong.Observation);

            var baseUrl = configuration["Urls:FrontendUrl"];
            var url =
                $"{baseUrl}/ong/approved_ong?id_ong={Uri.EscapeDataString(cmd.OngId.ToString())}&codigo={Uri.EscapeDataString(firstAccessCode)}";

            await emailService.SendOngApprovalEmailAsync(
                to: ong.Email,
                nomeOng: ong.Name,
                codigoAcesso: firstAccessCode,
                linkLogin: url
            );

            return new CommandResult(true, "ONG aprovada com sucesso.", null);
        }

        await repository.RejectOngAsync(ong.Id, ong.InactiveReason);

        if (cmd.RejectionReason != null)
        {
            await emailService.SendOngRejectionEmailAsync(
                to: ong.Email,
                reason: cmd.RejectionReason,
                nameOng: ong.Name
            );
        }

        return new CommandResult(true, "ONG recusada com sucesso.", null);
    }

    public async Task<ICommandResult> GetAllOngAddresses()
    {
        var listOngAddresses = await repository.GetAllOngAddressesAsync();

        return listOngAddresses.Count == 0
            ? new CommandResult(false, "Endereços não encontrados.", null)
            : new CommandResult(true, "Endereços encontrados com sucesso.", listOngAddresses);
    }

    public async Task<ICommandResult> GetAllOngAddressesByOngId(Guid ongId)
    {
        var listOngAddresses = await repository.GetAllOngAddressesByOngIdAsync(ongId);

        return listOngAddresses.Count == 0
            ? new CommandResult(false, "Endereços não encontrados para essa ONG.", null)
            : new CommandResult(true, "Endereços encontrados com sucesso.", listOngAddresses);
    }

    public async Task<CommandResult> VerifyOng(Guid idOng, string codigo)
    {
        var validation = await ValidateOngAndUser(idOng, codigo);
        if (!validation.Success)
        {
            return validation;
        }

        (OngClass ong, UserClass user) = ((OngClass, UserClass))validation.Data!;

        var obj = new OngActivation
        {
            ongId = idOng,
            ongName = ong.Name,
            UserDto = new UserDTO
            {
                Id = user.Id,
                Name = ong.Name,
                Email = ong.Email
            },
            Codigo = codigo
        };

        return new CommandResult(true, "Todos os dados estão corretos.", obj);
    }

    public async Task<CommandResult> DefinePassword(OngSetPassword cmd)
    {
        var validation = await ValidateOngAndUser(cmd.OngId, cmd.Codigo);
        if (!validation.Success)
        {
            return validation;
        }

        (OngClass ong, UserClass user) = ((OngClass, UserClass))validation.Data!;

        user.isActive = true;
        user.Password = BCrypt.Net.BCrypt.HashPassword(cmd.Password);
        var phone = ong.Phones.FirstOrDefault();
        if (phone != null)
        {
            var newPhone = new PhoneClass
            {
                Number = phone.Number,
                IsWhatsapp = phone.IsWhatsapp,
                Label = EntityTypeEnum.ONG_USER
            };
            var savedPhone = await phoneRepository.CreateAsync(newPhone);
            user.PhoneId = savedPhone.Id;
        }


        await userRepository.UpdateAsync(user);
        var obj = new OngActivation
        {
            ongId = cmd.OngId,
            ongName = ong.Name,
            UserDto = new UserDTO
            {
                Id = user.Id,
                Name = ong.Name,
                Email = ong.Email
            },
            Codigo = cmd.Codigo
        };

        return new CommandResult(true, "Usuário ativado com sucesso.", obj);
    }

    private async Task<CommandResult> ValidateOngAndUser(Guid idOng, string codigo)
    {
        var ong = await repository.GetOngWithUser(idOng);
        if (ong == null)
        {
            return new CommandResult(false, "Erro ao encontrar a ONG.", null);
        }

        var user = ong.User;
        if (user == null)
        {
            return new CommandResult(false, "Erro ao encontrar o usuário.", null);
        }

        return user.FirstAccessCode != codigo
            ? new CommandResult(false, "Código inválido.", null)
            : new CommandResult(true, "Validação bem-sucedida.", (ong, user));
    }
}
