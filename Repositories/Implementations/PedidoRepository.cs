using Microsoft.EntityFrameworkCore;
using MiProyectoEF.Data;
using MiProyectoEF.Models;
using MiProyectoEF.Repositories.Interfaces;


namespace MiProyectoEF.Repositories.Implementations
{
    public class PedidoRepository : IPedidoRepository
    {
        private readonly AppDbContext _context;
        public PedidoRepository(AppDbContext context)
        {
            _context = context;
        }
        public async Task AddAsync(Pedido pedido)
        {
            _context.Pedidos.Add(pedido);
            await _context.SaveChangesAsync();
        }
        public async Task<List<Pedido>> GetAllAsync()
        {
            return await _context.Pedidos.ToListAsync();
        }
        public async Task<Pedido?> GetByIdAsync(int id)
        {
            return await _context.Pedidos.Include(p => p.Detalles).ThenInclude(d => d.Producto).FirstOrDefaultAsync(p => p.Id == id);
        }
    }
}
