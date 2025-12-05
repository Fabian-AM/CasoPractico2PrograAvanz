using Microsoft.AspNetCore.Mvc;
using SistemaMVC.Models;
using SistemaMVC.Services;

namespace SistemaMVC.Controllers
{
    public class OrdenesController : Controller
    {
        private readonly IOrdenesService _ordenes;
        private readonly IInventariosService _inventarios;

        public OrdenesController(IOrdenesService o, IInventariosService i)
        {
            _ordenes = o;
            _inventarios = i;
        }

        public async Task<IActionResult> Index()
        {
            var lista = await _ordenes.ListarOrdenes();
            return View(lista);
        }

        public async Task<IActionResult> Detalle(int id)
        {
            var orden = await _ordenes.Obtener(id);
            if (orden == null)
                return NotFound();

            return View(orden);
        }

        public async Task<IActionResult> Crear()
        {
            ViewBag.Productos = await _inventarios.ListarProductos();
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Crear(OrdenModel model)
        {
            await _ordenes.Crear(model);
            return RedirectToAction("Index");
        }

        public async Task<IActionResult> Cancelar(int id)
        {
            await _ordenes.Cancelar(id);
            return RedirectToAction("Index");
        }
    }
}
