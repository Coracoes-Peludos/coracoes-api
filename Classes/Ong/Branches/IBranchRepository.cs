namespace CoracoesPeludos.Classes.Ong.Branches;

public interface IBranchRepository
{
    Task<OngBranchesClass?> GetByIdAsync(Guid id);
    Task<List<OngBranchesClass>> GetByOngIdAsync(Guid ongId);
    Task<OngBranchesClass> CreateAsync(OngBranchesClass branch);
    Task<OngBranchesClass> UpdateAsync(OngBranchesClass branch);
    Task<bool> DeleteAsync(Guid id);
    Task<List<OngBranchesClass>> GetActiveBranchesByOngIdAsync(Guid ongId);
}
