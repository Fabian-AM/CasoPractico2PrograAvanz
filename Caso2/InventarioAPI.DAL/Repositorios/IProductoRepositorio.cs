using Inventario.DAL.Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Inventario.DAL.Repositorios
{
    public interface IProductoRepositorio
    {
        Task<IEnumerable<Producto>> ListarAsync();
        Task<Producto?> ObtenerPorIdAsync(int id);
        Task<Producto> CrearAsync(Producto entidad);
        Task<bool> ActualizarAsync(Producto entidad);
        Task<bool> ActualizarStockAsync(int id, int cantidad);
        Task<bool> ExisteAsync(int id);
    }
}
