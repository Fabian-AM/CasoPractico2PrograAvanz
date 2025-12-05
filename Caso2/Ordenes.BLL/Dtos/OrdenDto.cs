using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ordenes.BLL.Dtos
{
    public class OrdenDto
    {
        public int? Id { get; set; }
        public int ProductoId { get; set; }
        public int Cantidad { get; set; }
        public decimal Total { get; set; }
        public string? Estado { get; set; }
        public DateTime? Fecha { get; set; }
    }
}
