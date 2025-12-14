using CoracoesPeludos.Classes.Pagination;
using CoracoesPeludos.Shared.Binder;

using Microsoft.AspNetCore.Mvc;

namespace CoracoesPeludos.Classes.Commands;

public class PaginationLostFoundParams : PaginationParams
{
    public Guid? UserId { get; set; }

    [ModelBinder(BinderType = typeof(CommaSeparatedListBinder))]
    public List<string>? Species { get; set; }

    [ModelBinder(BinderType = typeof(CommaSeparatedListBinder))]
    public List<string>? Statuses { get; set; }

    [ModelBinder(BinderType = typeof(CommaSeparatedListBinder))]
    public List<string>? Ages { get; set; }

    [ModelBinder(BinderType = typeof(CommaSeparatedListBinder))]
    public List<string>? Sizes { get; set; }

    [ModelBinder(BinderType = typeof(CommaSeparatedListBinder))]
    public List<string>? Genders { get; set; }

    [ModelBinder(BinderType = typeof(CommaSeparatedListBinder))]
    public List<string>? Colors { get; set; }
}
