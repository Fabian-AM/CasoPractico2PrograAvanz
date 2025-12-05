
namespace SistemaMVC.Models

{
    public class OrdenModel
    {
        public int Id { get; set; }
        public int ProductoId { get; set; }
        public int Cantidad { get; set; }
        public decimal Total { get; set; }
        public string Estado { get; set; }
        public DateTime Fecha { get; set; }

        public ProductoModel? Producto { get; set; }
    }
}
