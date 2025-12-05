using Microsoft.AspNetCore.Mvc;
using SistemaMVC.Models;
using SistemaMVC.Services;

namespace SistemaMVC.Controllers
{
    public class ProductosController : Controller
    {
        private readonly IInventariosService _service;

        public ProductosController(IInventariosService service)
        {
            _service = service;
        }
        public async Task<IActionResult> Index()
        {
            var lista = await _service.ListarProductos();
            return View(lista);
        }
        public async Task<IActionResult> Detalle(int id)
        {
            var producto = await _service.ObtenerProducto(id);
            if (producto == null)
                return NotFound();

            return View(producto);
        }
        public IActionResult Crear()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Crear(ProductoModel model)
        {
            await _service.CrearProducto(model);
            return RedirectToAction("Index");
        }

        public async Task<IActionResult> Editar(int id)
        {
            var producto = await _service.ObtenerProducto(id);
            if (producto == null)
                return NotFound();

            return View(producto);
        }

        [HttpPost]
        public async Task<IActionResult> Editar(ProductoModel model)
        {
            await _service.EditarProducto(model);
            return RedirectToAction("Index");
        }
    }
}
