namespace CoracoesPeludos.Classes.File;

public interface IFileRepository
{
    Task<FileClass> CreateAsync(FileClass obj);
    Task<FileClass?> GetByIdAsync(Guid id);
    Task DeleteAsync(Guid id);
}
