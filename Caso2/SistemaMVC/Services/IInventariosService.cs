
using SistemaMVC.Models;

namespace SistemaMVC.Services
{
    public interface IInventariosService
    {
        Task<List<ProductoModel>> ListarProductos();
        Task<ProductoModel?> ObtenerProducto(int id);
        Task CrearProducto(ProductoModel model);
        Task EditarProducto(ProductoModel model);
        Task<bool> HayStock(int id);
    }
}