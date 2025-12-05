using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ordenes.DAL.Entidades
{
    public class Orden
    {
        public int Id { get; set; }
        public int ProductoId { get; set; }
        public int Cantidad { get; set; }
        public decimal Total { get; set; }
        public string Estado { get; set; } = "Creada";
        public DateTime Fecha { get; set; } = DateTime.Now;
    }
}

