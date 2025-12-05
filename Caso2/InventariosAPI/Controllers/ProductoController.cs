using Microsoft.AspNetCore.Mvc;
using Inventario.BLL.Servicios;
using Inventario.BLL.Dtos;

namespace Inventarios.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProductosController : ControllerBase
    {
        private readonly IProductoServicio _servicio;

        public ProductosController(IProductoServicio servicio)
        {
            _servicio = servicio;
        }

        [HttpGet]
        public async Task<IActionResult> Listar() =>
            Ok(await _servicio.ListarAsync());

        [HttpGet("{id}")]
        public async Task<IActionResult> Obtener(int id)
        {
            var prod = await _servicio.ObtenerPorIdAsync(id);
            if (prod == null)
                return NotFound("Producto no encontrado");

            return Ok(prod);
        }

        [HttpPost]
        public async Task<IActionResult> Crear(ProductoDto dto)
        {
            var creado = await _servicio.CrearAsync(dto);
            return CreatedAtAction(nameof(Obtener), new { id = creado.Id }, creado);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Actualizar(int id, ProductoDto dto)
        {
            var ok = await _servicio.ActualizarAsync(id, dto);
            return ok ? Ok("Actualizado correctamente") : NotFound("Producto no encontrado");
        }

        [HttpPatch("{id}/stock")]
        public async Task<IActionResult> ActualizarStock(int id, int cantidad)
        {
            var ok = await _servicio.ActualizarStockAsync(id, cantidad);
            return ok ? Ok("Stock actualizado") : BadRequest("No se pudo actualizar el stock");
        }

        [HttpGet("{id}/haystock")]
        public async Task<IActionResult> HayStock(int id)
        {
            return Ok(new { disponible = await _servicio.HayStockAsync(id) });
        }
    }
}
