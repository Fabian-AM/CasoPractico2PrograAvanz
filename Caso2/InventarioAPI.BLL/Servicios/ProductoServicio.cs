using AutoMapper;
using Inventario.BLL.Dtos;
using Inventario.DAL.Entidades;
using Inventario.DAL.Repositorios;


namespace Inventario.BLL.Servicios
{

    public class ProductoServicio : IProductoServicio
    {
        private readonly IProductoRepositorio _repo;
        private readonly IMapper _mapper;

        public ProductoServicio(IProductoRepositorio repo, IMapper mapper)
        {
            _repo = repo;
            _mapper = mapper;
        }

        public async Task<IEnumerable<ProductoDto>> ListarAsync()
        {
            var lista = await _repo.ListarAsync();
            return _mapper.Map<IEnumerable<ProductoDto>>(lista);
        }

        public async Task<ProductoDto?> ObtenerPorIdAsync(int id)
        {
            var entidad = await _repo.ObtenerPorIdAsync(id);
            return _mapper.Map<ProductoDto?>(entidad);
        }

        public async Task<ProductoDto> CrearAsync(ProductoDto dto)
        {
            var entidad = _mapper.Map<Producto>(dto);
            entidad.disponible = true;

            await _repo.CrearAsync(entidad);

            dto.Id = entidad.Id;
            return dto;
        }

        public async Task<bool> ActualizarAsync(int id, ProductoDto dto)
        {
            var entidad = _mapper.Map<Producto>(dto);
            entidad.Id = id;
            return await _repo.ActualizarAsync(entidad);
        }

        public async Task<bool> ActualizarStockAsync(int id, int cantidad)
        {
            return await _repo.ActualizarStockAsync(id, cantidad);
        }

        public async Task<bool> HayStockAsync(int id)
        {
            var prod = await _repo.ObtenerPorIdAsync(id);
            return prod != null && prod.Stock > 0 && prod.disponible;
        }
    }
}

