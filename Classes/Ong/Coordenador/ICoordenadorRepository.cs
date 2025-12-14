using CoracoesPeludos.Classes.Ong.Commands;

namespace CoracoesPeludos.Classes.Ong.Coordenador;

public interface ICoordenadorRepository
{
    Task<CoordenadorClass> CreateByCommand(CoordenadorCommand coordenadorCommand, OngClass ong);
    Task<CoordenadorClass> UpdateByCommand(CoordenadorCommand coordenador);
    Task<CoordenadorClass?> GetByIdAsync(Guid id);
    Task<IEnumerable<CoordenadorClass>> GetAllAsync();
    Task CreateAsync(CoordenadorClass coordenador);
    Task UpdateAsync(CoordenadorClass coordenador);
    Task DeleteAsync(Guid id);
}
