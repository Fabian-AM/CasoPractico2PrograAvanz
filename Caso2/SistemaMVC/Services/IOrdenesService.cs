using SistemaMVC.Models;

namespace SistemaMVC.Services
{
    public interface IOrdenesService
    {
        Task<List<OrdenModel>> ListarOrdenes();
        Task<OrdenModel?> Obtener(int id);
        Task Crear(OrdenModel model);
        Task Cancelar(int id);
    }
}
