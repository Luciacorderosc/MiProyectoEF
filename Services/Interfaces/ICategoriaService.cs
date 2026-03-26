using MiProyectoEF.Models;

namespace MiProyectoEF.Services.Interfaces
{
    public interface ICategoriaService
    {
        Task <List<Categoria>> ObtenerTodos();
    }
}
