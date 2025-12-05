using AutoMapper;
using Ordenes.BLL.Dtos;
using Ordenes.DAL.Entidades;
using Ordenes.DAL.Repositorios;
using System.Net.Http.Json;
using System.Text.Json;

namespace Ordenes.BLL.Servicios
{
    public class OrdenServicio : IOrdenServicio
    {
        private readonly IOrdenRepositorio _repo;
        private readonly IMapper _mapper;
        private readonly HttpClient _http;

        public OrdenServicio(IOrdenRepositorio repo, IMapper mapper, IHttpClientFactory httpFactory)
        {
            _repo = repo;
            _mapper = mapper;
            _http = httpFactory.CreateClient("InventariosAPI");
        }

        public async Task<IEnumerable<OrdenDto>> ListarAsync()
        {
            var lista = await _repo.ListarAsync();
            return _mapper.Map<IEnumerable<OrdenDto>>(lista);
        }

        public async Task<OrdenDto?> ObtenerAsync(int id)
        {
            var entidad = await _repo.ObtenerAsync(id);
            return _mapper.Map<OrdenDto?>(entidad);
        }

        public async Task<OrdenDto> CrearAsync(OrdenDto dto)
        {
            var jsonStock = await _http.GetFromJsonAsync<JsonElement>(
                $"api/productos/{dto.ProductoId}/haystock"
            );

            bool disponible = jsonStock.GetProperty("disponible").GetBoolean();

            if (!disponible)
                throw new Exception("El producto no tiene stock o no está disponible.");

            var jsonProducto = await _http.GetFromJsonAsync<JsonElement>(
                $"api/productos/{dto.ProductoId}"
            );

            decimal precio = jsonProducto.GetProperty("precio").GetDecimal();

            dto.Total = precio * dto.Cantidad;

            var entidad = _mapper.Map<Orden>(dto);
            await _repo.CrearAsync(entidad);

            await _http.PatchAsync(
                $"api/productos/{dto.ProductoId}/stock?cantidad={-dto.Cantidad}",
                null
            );
       
            dto.Id = entidad.Id;
            dto.Estado = entidad.Estado;
            dto.Fecha = entidad.Fecha;

            return dto;
        }

        public async Task<bool> CancelarAsync(int id)
        {
            return await _repo.CancelarAsync(id);
        }
    }
}
