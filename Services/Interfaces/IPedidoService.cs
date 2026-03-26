using MiProyectoEF.Models;

namespace MiProyectoEF.Services.Interfaces
{
    public interface IPedidoService
    {
        Task CrearPedido(int productoId, int cantidad);
        Task<List<Pedido>> ObtenerTodos();
        Task <Pedido?> ObtenerPorId(int id);
    }
}
