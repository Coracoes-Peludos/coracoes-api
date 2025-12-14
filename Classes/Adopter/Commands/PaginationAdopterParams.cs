using CoracoesPeludos.Classes.Pagination;
using CoracoesPeludos.Enums;

namespace CoracoesPeludos.Classes.Adopter.Commands;

public class PaginationAdopterParams : PaginationParams
{
    public AdopterStatus? Status { get; set; }

    public Guid? AdopterId { get; set; }
}
