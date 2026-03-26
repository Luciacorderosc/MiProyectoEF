using Microsoft.EntityFrameworkCore;
using MiProyectoEF.Data;
using MiProyectoEF.Models;
using MiProyectoEF.Repositories.Interfaces;

namespace MiProyectoEF.Repositories.Implementations
{
    public class CategoriaRepository : ICategoriaRepository
    {
        private readonly AppDbContext _context;

        public CategoriaRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<Categoria>> GetAllAsync()
        {
            return await _context.Categorias.ToListAsync();
        }
    }
}