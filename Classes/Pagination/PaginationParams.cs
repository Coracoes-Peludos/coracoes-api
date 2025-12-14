namespace CoracoesPeludos.Classes.Pagination;

public class PaginationParams
{
    private const int MaxPageSize = 50;
    private int _pageSize = 10;

    public int PageNumber { get; set; } = 1;

    public int PageSize
    {
        get => _pageSize;
        set => _pageSize = (value > MaxPageSize) ? MaxPageSize : value;
    }

    public string SearchTerm { get; set; } = string.Empty;
    public string SortBy { get; set; } = "Name";
    public bool SortDescending { get; set; } = false;
}
