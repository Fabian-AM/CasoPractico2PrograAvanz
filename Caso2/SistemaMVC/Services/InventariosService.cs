using SistemaMVC.Models;
using SistemaMVC.Models;
using SistemaMVC.Services;

namespace SistemaMVC.Services
{
    public class InventariosService : IInventariosService
    {
        private readonly HttpClient _http;

        public InventariosService(IHttpClientFactory factory)
        {
            _http = factory.CreateClient("InventariosAPI");
        }

        public async Task<List<ProductoModel>> ListarProductos()
        {
            return await _http.GetFromJsonAsync<List<ProductoModel>>("api/productos");
        }

        public async Task<ProductoModel?> ObtenerProducto(int id)
        {
            return await _http.GetFromJsonAsync<ProductoModel>($"api/productos/{id}");
        }

        public async Task CrearProducto(ProductoModel model)
        {
            await _http.PostAsJsonAsync("api/productos", model);
        }

        public async Task EditarProducto(ProductoModel model)
        {
            await _http.PutAsJsonAsync($"api/productos/{model.Id}", model);
        }

        public async Task<bool> HayStock(int id)
        {
            var resp = await _http.GetFromJsonAsync<dynamic>($"api/productos/{id}/haystock");
            return resp?.disponible ?? false;
        }
    }
}
