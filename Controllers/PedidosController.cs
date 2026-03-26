using Microsoft.AspNetCore.Mvc;
using MiProyectoEF.Services.Interfaces;

namespace MiProyectoEF.Controllers
{
    public class PedidosController : Controller
    {
        private readonly IProductoService _productoService;
        private readonly IPedidoService _pedidoService;

        public PedidosController(IProductoService productoService, IPedidoService pedidoService)
        {
            _productoService = productoService;
            _pedidoService = pedidoService;
        }

        // GET: Pedidos/Create
        public async Task<IActionResult> Create()
        {
            var productos = await _productoService.ObtenerTodos();
            ViewBag.Productos = productos;
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(int productoId, int cantidad)
        {
            if (cantidad <= 0)
            {
                var productos = await _productoService.ObtenerTodos();
                ViewBag.Productos = productos;
                ModelState.AddModelError("", "La cantidad debe ser mayor que 0");
                return View();
            }

            try
            {
                await _pedidoService.CrearPedido(productoId, cantidad);
                return RedirectToAction(nameof(Index));
            }
            catch (InvalidOperationException ex)
            {
                var productos = await _productoService.ObtenerTodos();
                ViewBag.Productos = productos;
                ModelState.AddModelError("", ex.Message);
                return View();
            }
        }

        public async Task<IActionResult> Index()
        {
            var pedidos = await _pedidoService.ObtenerTodos();
            return View(pedidos);
        }
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
                return NotFound();

            var pedido = await _pedidoService.ObtenerPorId(id.Value);

            if (pedido == null)
                return NotFound();

            return View(pedido);
        }
    }
}