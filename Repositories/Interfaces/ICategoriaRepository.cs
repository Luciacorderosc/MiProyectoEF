using MiProyectoEF.Models;

namespace MiProyectoEF.Repositories.Interfaces
{
    public interface ICategoriaRepository
    {
        Task<List<Categoria>> GetAllAsync();
    }
}