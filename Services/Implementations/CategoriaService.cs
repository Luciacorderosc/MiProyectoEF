using MiProyectoEF.Models;
using MiProyectoEF.Repositories.Interfaces;
using MiProyectoEF.Services.Interfaces;

namespace MiProyectoEF.Services.Implementations
{
    public class CategoriaService : ICategoriaService
    {
        private readonly ICategoriaRepository _repo;
        public CategoriaService(ICategoriaRepository repo)
        {
           _repo = repo;
        }
        public async Task <List<Categoria>> ObtenerTodos()
        {
            return await _repo.GetAllAsync();
        }
    }
}
