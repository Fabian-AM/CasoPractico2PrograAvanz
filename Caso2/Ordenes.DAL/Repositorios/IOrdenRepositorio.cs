using Ordenes.DAL.Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ordenes.DAL.Repositorios
{
    public interface IOrdenRepositorio
    {
        Task<IEnumerable<Orden>> ListarAsync();
        Task<Orden?> ObtenerAsync(int id);
        Task<Orden> CrearAsync(Orden entidad);
        Task<bool> CancelarAsync(int id);
    }
}
