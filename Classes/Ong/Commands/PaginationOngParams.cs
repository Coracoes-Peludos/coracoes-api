using CoracoesPeludos.Classes.Pagination;
using CoracoesPeludos.Enums;

namespace CoracoesPeludos.Classes.Ong.Commands;

public class PaginationOngParams : PaginationParams
{
    public StatusCadastroOng? Status { get; set; }

    public Guid? OngId { get; set; }
}
