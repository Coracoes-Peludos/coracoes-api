using AutoMapper;

using CoracoesPeludos.Classes.Pagination;
using CoracoesPeludos.Classes.User.Commands;
using CoracoesPeludos.Classes.User.DTO;
using CoracoesPeludos.Shared.Commands;

using Shared.Notifications;

namespace CoracoesPeludos.Classes.User;

public class Userhandler(IUserRepository repository, IMapper mapper) : Notifiable
{
    public async Task<ICommandResult> GetPaginate(PaginationUserParams paginationParams)
    {
        (List<UserClass> users, var totalCount) = await repository.GetPaginatedAsync(
            paginationParams.PageNumber,
            paginationParams.PageSize,
            paginationParams.SearchTerm,
            paginationParams.Permissions,
            paginationParams.OngIds,
            paginationParams.IsActive,
            paginationParams.EmailDomains
        );
        var userListDtos = mapper.Map<List<UserClass>, List<UserListDto>>(users);
        var response = new PagedResponse<UserListDto>(
            userListDtos,
            paginationParams.PageNumber,
            paginationParams.PageSize,
            totalCount
        );
        return new CommandResult(true, "Lista de animais recuperada com sucesso.", response);
    }
}
