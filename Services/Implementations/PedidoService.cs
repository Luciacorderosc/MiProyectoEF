using MiProyectoEF.Models;
using MiProyectoEF.Repositories.Implementations;
using MiProyectoEF.Repositories.Interfaces;
using MiProyectoEF.Services.Interfaces;


namespace MiProyectoEF.Services.Implementations
{
    public class PedidoService : IPedidoService
    {
        private readonly IPedidoRepository _repo;
        private readonly IProductoRepository _productoRepository;
        public PedidoService(IPedidoRepository repo, IProductoRepository productoRepository)
        {
            _repo = repo;
            _productoRepository = productoRepository;
        }
        public async Task CrearPedido(int productoId, int cantidad)
        {
            
            var producto = await _productoRepository.GetByIdAsync(productoId);

            if (producto.Stock < cantidad)
            {
                throw new InvalidOperationException("No hay suficiente stock para el producto solicitado.");
                
            }
            

            if (producto == null)
            {
                throw new ArgumentException("Producto no encontrado.");
            }
            producto.Stock -= cantidad; 

            var subtotal = producto.Price * cantidad;

            var detalle = new DetallePedido
            {
                ProductoId = productoId,
                Quantity = cantidad,
                UnitPrice = producto.Price,
                Subtotal = subtotal
            };

            var pedido = new Pedido
            {
                OrderDate = DateTime.Now,
                Status = "Pendiente",
                Total = subtotal,
                Detalles = new List<DetallePedido> { detalle }
            };
            await _repo.AddAsync(pedido);
        }
        public async Task<List<Pedido>> ObtenerTodos()
        {
            return await _repo.GetAllAsync();
        }
        public async Task<Pedido?> ObtenerPorId(int id)
        {
            return await _repo.GetByIdAsync(id);
        }
    }
}
