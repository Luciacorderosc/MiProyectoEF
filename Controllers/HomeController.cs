using Microsoft.AspNetCore.Mvc;
using MiProyectoEF.Models;
using MiProyectoEF.Services.Interfaces;
using System.Diagnostics;

namespace MiProyectoEF.Controllers
{
    public class HomeController : Controller
    {
        private readonly IProductoService _productoService;
        private readonly IPedidoService _pedidoService;
        private readonly ICategoriaService _categoriaService;

        public HomeController(IProductoService productoService, IPedidoService pedidoService, ICategoriaService categoriaService)
        {
            _productoService = productoService;
            _pedidoService = pedidoService;
            _categoriaService = categoriaService;
        }

        public async Task<IActionResult> Index()
        {
            var productos = await _productoService.ObtenerTodos();
            var pedidos = await _pedidoService.ObtenerTodos();
            var categorias = await _categoriaService.ObtenerTodos();

            ViewBag.TotalProductos = productos.Count;
            ViewBag.TotalPedidos = pedidos.Count;
            ViewBag.TotalCategorias = categorias.Count;

           
            ViewBag.StockBajo = productos.Where(p => p.Stock <= 5).ToList();

       
            ViewBag.UltimosPedidos = pedidos
                .OrderByDescending(p => p.OrderDate)
                .Take(5)
                .ToList();

            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel
            {
                RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier
            });
        }
    }
}