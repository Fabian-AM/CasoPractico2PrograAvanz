
using SistemaMVC.Models;
using SistemaMVC.Services;

namespace SistemaMVC.Services
{
    public class OrdenesService : IOrdenesService
    {
        private readonly HttpClient _http;

        public OrdenesService(IHttpClientFactory factory)
        {
            _http = factory.CreateClient("OrdenesAPI");
        }

        public async Task<List<OrdenModel>> ListarOrdenes()
        {
            return await _http.GetFromJsonAsync<List<OrdenModel>>("api/ordenes");
        }

        public async Task<OrdenModel?> Obtener(int id)
        {
            return await _http.GetFromJsonAsync<OrdenModel>($"api/ordenes/{id}");
        }

        public async Task Crear(OrdenModel model)
        {
            await _http.PostAsJsonAsync("api/ordenes", model);
        }

        public async Task Cancelar(int id)
        {
            await _http.PatchAsync($"api/ordenes/{id}/cancelar", null);
        }
    }
}
