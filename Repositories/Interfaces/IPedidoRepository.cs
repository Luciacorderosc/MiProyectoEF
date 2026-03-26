using MiProyectoEF.Models;

namespace MiProyectoEF.Repositories.Interfaces
{
    public interface IPedidoRepository
    {
        Task AddAsync(Pedido pedido);
        Task<List<Pedido>> GetAllAsync();
        Task<Pedido?> GetByIdAsync(int id);


    }
}
