
using Ordenes.BLL.Dtos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ordenes.BLL.Servicios
{
    public interface IOrdenServicio
    {
        Task<IEnumerable<OrdenDto>> ListarAsync();
        Task<OrdenDto?> ObtenerAsync(int id);
        Task<OrdenDto> CrearAsync(OrdenDto dto);
        Task<bool> CancelarAsync(int id);
    }
}
