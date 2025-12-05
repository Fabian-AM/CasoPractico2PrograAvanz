using Microsoft.AspNetCore.Mvc;
using Ordenes.BLL.Servicios;
using Ordenes.BLL.Dtos;

namespace Ordenes.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class OrdenesController : ControllerBase
    {
        private readonly IOrdenServicio _servicio;

        public OrdenesController(IOrdenServicio servicio)
        {
            _servicio = servicio;
        }

        [HttpGet]
        public async Task<IActionResult> Listar() =>
            Ok(await _servicio.ListarAsync());

        [HttpGet("{id}")]
        public async Task<IActionResult> Obtener(int id)
        {
            var orden = await _servicio.ObtenerAsync(id);
            if (orden == null) return NotFound();
            return Ok(orden);
        }

        [HttpPost]
        public async Task<IActionResult> Crear(OrdenDto dto)
        {
            try
            {
                var creada = await _servicio.CrearAsync(dto);
                return CreatedAtAction(nameof(Obtener), new { id = creada.Id }, creada);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPatch("{id}/cancelar")]
        public async Task<IActionResult> Cancelar(int id)
        {
            var ok = await _servicio.CancelarAsync(id);
            return ok ? Ok("Orden cancelada") : NotFound("Orden no encontrada");
        }
    }
}
