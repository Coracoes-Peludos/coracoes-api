namespace CoracoesPeludos.Classes.User;

public interface IUserRepository
{
    Task<UserClass> CreateAsync(UserClass obj);
    Task<UserClass?> GetByIdAsync(Guid id);
    Task<UserClass?> GetByEmail(string email);
    Task<bool> AnyUserExists();
    Task<UserClass?> UpdateAsync(UserClass obj);
    Task<bool> UpdatePasswordResetToken(Guid userId, string token, DateTime expires);
    Task<bool> ResetPassword(Guid userId, string newPassword);
    Task<UserClass?> GetByPasswordResetToken(string token);
    Task<List<UserClass>> GetAllAsync();

    Task<(List<UserClass> Items, int totalCount)> GetPaginatedAsync(
        int pageNumber,
        int pageSize,
        string? searchTerm = "",
        List<string>? permissions = null,
        List<Guid>? ongIds = null,
        bool? isActive = null,
        List<string>? emailDomains = null,
        string sortBy = "CreatedAt",
        bool sortDescending = true);
}
