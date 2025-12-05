using Inventario.DAL.Entidades;
using Inventario.DAL.Repositorios;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Inventario.DAL.Repositorios
{
    public class ProductoRepositorio : IProductoRepositorio
    {
        // Datos quemados
        private static List<Producto> _productos = new()
        {
            new Producto { Id = 1, Nombre = "Mouse Gamer", Precio = 9000, Stock = 10, disponible = true },
            new Producto { Id = 2, Nombre = "Teclado Mecánico", Precio = 25000, Stock = 5, disponible = true },
            new Producto { Id = 3, Nombre = "Monitor 24", Precio = 75000, Stock = 0, disponible = false }
        };

        public async Task<IEnumerable<Producto>> ListarAsync()
        {
            return await Task.FromResult(_productos);
        }

        public async Task<Producto?> ObtenerPorIdAsync(int id)
        {
            return await Task.FromResult(
                _productos.FirstOrDefault(x => x.Id == id)
            );
        }

        public async Task<Producto> CrearAsync(Producto entidad)
        {
            entidad.Id = _productos.Max(x => x.Id) + 1;
            _productos.Add(entidad);
            return await Task.FromResult(entidad);
        }

        public async Task<bool> ActualizarAsync(Producto entidad)
        {
            var index = _productos.FindIndex(x => x.Id == entidad.Id);

            if (index == -1)
                return false;

            _productos[index] = entidad;
            return true;
        }

        public async Task<bool> ActualizarStockAsync(int id, int cantidad)
        {
            var prod = _productos.FirstOrDefault(x => x.Id == id);

            if (prod == null)
                return false;

            if (prod.Stock + cantidad < 0)
                return false;

            prod.Stock += cantidad;
            return true;
        }

        public async Task<bool> ExisteAsync(int id)
        {
            return await Task.FromResult(_productos.Any(x => x.Id == id));
        }
    }
}
