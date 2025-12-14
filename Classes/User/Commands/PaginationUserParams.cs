using CoracoesPeludos.Classes.Pagination;
using CoracoesPeludos.Shared.Binder;

using Microsoft.AspNetCore.Mvc;

namespace CoracoesPeludos.Classes.User.Commands;

public class PaginationUserParams : PaginationParams
{
    [ModelBinder(BinderType = typeof(CommaSeparatedListBinder))]
    public List<string>? Permissions { get; set; }

    [ModelBinder(BinderType = typeof(CommaSeparatedListBinder))]
    public List<Guid>? OngIds { get; set; }

    public bool? IsActive { get; set; }

    [ModelBinder(BinderType = typeof(CommaSeparatedListBinder))]
    public List<string>? EmailDomains { get; set; }
}
