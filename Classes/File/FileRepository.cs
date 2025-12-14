using CoracoesPeludos.Configs;

using Microsoft.EntityFrameworkCore;

namespace CoracoesPeludos.Classes.File;

public class FileRepository(CoracoesPeludosDbContext context) : IFileRepository
{
    public async Task<FileClass> CreateAsync(FileClass fileClass)
    {
        context.Files.Add(fileClass);
        await context.SaveChangesAsync();
        return fileClass;
    }

    public async Task<FileClass?> GetByIdAsync(Guid id)
    {
        return await context.Files.FirstOrDefaultAsync(x => x.Id == id);
    }

    public async Task DeleteAsync(Guid id)
    {
        var file = await context.Files.FindAsync(id);
        if (file != null)
        {
            context.Files.Remove(file);
            await context.SaveChangesAsync();
        }
    }
}
