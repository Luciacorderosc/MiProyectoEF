using MiProyectoEF.Models;

namespace MiProyectoEF.Services.Interfaces
{
    public interface IProductoService
    {
        Task<List<Producto>> ObtenerTodos();
        Task<Producto?> ObtenerPorId(int id);
        Task Crear(Producto producto);
        Task Editar(Producto producto);
        Task Eliminar(int id);
    }
}
