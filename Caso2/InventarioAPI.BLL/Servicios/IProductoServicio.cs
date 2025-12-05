using Inventario.BLL.Dtos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Inventario.BLL.Servicios
{
    public interface IProductoServicio
    {
        Task<IEnumerable<ProductoDto>> ListarAsync();
        Task<ProductoDto?> ObtenerPorIdAsync(int id);
        Task<ProductoDto> CrearAsync(ProductoDto dto);
        Task<bool> ActualizarAsync(int id, ProductoDto dto);
        Task<bool> ActualizarStockAsync(int id, int cantidad);
        Task<bool> HayStockAsync(int id);
    }
}
