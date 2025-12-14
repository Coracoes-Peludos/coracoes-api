using CoracoesPeludos.Configs;

using Microsoft.EntityFrameworkCore;

namespace CoracoesPeludos.Classes.Ong.Branches;

public class BranchRepository(CoracoesPeludosDbContext context) : IBranchRepository
{
    public async Task<OngBranchesClass?> GetByIdAsync(Guid id)
    {
        return await context.OngBranches
            .Include(b => b.Addresses)
            .Include(b => b.Phones)
            .Include(b => b.Socials)
            .FirstOrDefaultAsync(b => b.Id == id && !b.Excluded);
    }

    public async Task<List<OngBranchesClass>> GetByOngIdAsync(Guid ongId)
    {
        return await context.OngBranches
            .Include(b => b.Addresses)
            .Include(b => b.Phones)
            .Include(b => b.Socials)
            .Where(b => b.OngId == ongId && !b.Excluded)
            .OrderBy(b => b.Name)
            .ToListAsync();
    }

    public async Task<List<OngBranchesClass>> GetActiveBranchesByOngIdAsync(Guid ongId)
    {
        return await context.OngBranches
            .Include(b => b.Addresses)
            .Include(b => b.Phones)
            .Include(b => b.Socials)
            .Where(b => b.OngId == ongId && b.Active && !b.Excluded)
            .OrderBy(b => b.Name)
            .ToListAsync();
    }

    public async Task<OngBranchesClass> CreateAsync(OngBranchesClass branch)
    {
        context.OngBranches.Add(branch);
        await context.SaveChangesAsync();
        return branch;
    }

    public async Task<OngBranchesClass> UpdateAsync(OngBranchesClass branch)
    {
        var existingBranch = await context.OngBranches
            .Include(b => b.Addresses)
            .Include(b => b.Phones)
            .Include(b => b.Socials)
            .FirstOrDefaultAsync(b => b.Id == branch.Id);

        if (existingBranch == null)
        {
            throw new ArgumentException("Filial não encontrada");
        }

        // Atualizar propriedades básicas
        existingBranch.Name = branch.Name;
        existingBranch.Description = branch.Description;
        existingBranch.Active = branch.Active;
        existingBranch.Updated = DateTime.UtcNow;

        await context.SaveChangesAsync();
        return existingBranch;
    }

    public async Task<bool> DeleteAsync(Guid id)
    {
        var branch = await GetByIdAsync(id);
        if (branch == null)
        {
            return false;
        }

        // Exclusão lógica
        branch.Excluded = true;
        branch.Updated = DateTime.UtcNow;

        await context.SaveChangesAsync();
        return true;
    }

    public async Task<bool> DeletePhysicalAsync(Guid id)
    {
        var branch = await GetByIdAsync(id);
        if (branch == null)
        {
            return false;
        }

        context.OngBranches.Remove(branch);
        await context.SaveChangesAsync();
        return true;
    }
}
