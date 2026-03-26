using Microsoft.AspNetCore.Mvc;
using MiProyectoEF.Models;
using MiProyectoEF.Services.Interfaces;

namespace MiProyectoEF.Controllers
{
    public class ProductoesController : Controller
    {
        private readonly IProductoService _service;
        private readonly ICategoriaService _categoriaService;

        public ProductoesController(IProductoService service, ICategoriaService categoriaService)
        {
            _service = service;
            _categoriaService = categoriaService;
        }

        // GET: Productos
        public async Task<IActionResult> Index()
        {
            var productos = await _service.ObtenerTodos();
            return View(productos);
        }

        // GET: Productos/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
                return NotFound();

            var producto = await _service.ObtenerPorId(id.Value);

            if (producto == null)
                return NotFound();

            return View(producto);
        }

        // GET: Productos/Create
        public async Task<IActionResult> Create()
        {
            var categorias = await _categoriaService.ObtenerTodos();
            ViewBag.Categorias = categorias;

            return View();
        }

        // POST: Productos/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Producto producto)
        {
            if (ModelState.IsValid)
            {
                await _service.Crear(producto);
                return RedirectToAction(nameof(Index));
            }
            return View(producto);
        }

        // GET: Productos/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
                return NotFound();

            var producto = await _service.ObtenerPorId(id.Value);

            if (producto == null)
                return NotFound();

            var categorias = await _categoriaService.ObtenerTodos();
            ViewBag.Categorias = categorias;


            return View(producto);
        }

        // POST: Productos/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Producto producto)
        {
            if (id != producto.Id)
                return NotFound();

            if (ModelState.IsValid)
            {
                await _service.Editar(producto);
                return RedirectToAction(nameof(Index));
            }

            var categorias = await _categoriaService.ObtenerTodos();
            ViewBag.Categorias = categorias;

            return View(producto);
        }

        // GET: Productos/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
                return NotFound();

            var producto = await _service.ObtenerPorId(id.Value);

            if (producto == null)
                return NotFound();

            return View(producto);
        }

        // POST: Productos/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            await _service.Eliminar(id);
            return RedirectToAction(nameof(Index));
        }


    }
}