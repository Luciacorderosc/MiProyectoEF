using MiProyectoEF.Models;
using MiProyectoEF.Repositories.Interfaces;
using MiProyectoEF.Services.Interfaces;

namespace MiProyectoEF.Services.Implementations
{
    public class ProductoService : IProductoService
    {
        private readonly IProductoRepository _repo;

        public ProductoService(IProductoRepository repo)
        {
            _repo = repo;
        }
        public async Task<List<Producto>> ObtenerTodos()
        {
            return await _repo.GetAllAsync();
        }
        public async Task<Producto?> ObtenerPorId(int id)
        {
            return await _repo.GetByIdAsync(id);
        }
        public async Task Crear(Producto producto)
        {

            if(producto.Stock < 0)
            {
                throw new ArgumentException("El stock no puede ser negativo.");
            }
            await _repo.AddAsync(producto);
        }

        public Task Editar(Producto producto)
        {
           
            return _repo.UpdateAsync(producto);
        }

        public async Task Eliminar(int id)
        {
           
            await _repo.DeleteAsync(id);
        }
    }
}
