using Ordenes.DAL.Entidades;
using Ordenes.DAL.Repositorios;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ordenes.DAL.Repositorios
{
    public class OrdenRepositorio : IOrdenRepositorio
    {
        private static List<Orden> _ordenes = new();

        public async Task<IEnumerable<Orden>> ListarAsync()
        {
            return await Task.FromResult(_ordenes);
        }

        public async Task<Orden?> ObtenerAsync(int id)
        {
            return await Task.FromResult(_ordenes.FirstOrDefault(x => x.Id == id));
        }

        public async Task<Orden> CrearAsync(Orden entidad)
        {
            entidad.Id = _ordenes.Count == 0 ? 1 : _ordenes.Max(o => o.Id) + 1;
            _ordenes.Add(entidad);
            return await Task.FromResult(entidad);
        }

        public async Task<bool> CancelarAsync(int id)
        {
            var orden = _ordenes.FirstOrDefault(x => x.Id == id);
            if (orden == null) return false;

            orden.Estado = "Cancelada";
            return await Task.FromResult(true);
        }
    }
}
