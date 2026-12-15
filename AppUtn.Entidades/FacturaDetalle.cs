using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AppUtn.Entidades
{
    public class FacturaDetalle
    {
        public int Id { get; set; }  // PK
        public int Cantidad { get; set; }  // FK
        public int PrecioUnitario { get; set; }  // FK
        public int Subtotal { get; set; }
        public double Iva { get; set; }
        public double Total { get; set; }

        public int FacturaId { get; set; }  // FK
        public int ProductoId { get; set; }  // FK
        public Factura? Factura { get; set; }  // Navigation property
        public Producto? Producto { get; set; }  // Navigation property
        public List<FacturaDetalle>? FacturaDetalles { get; set; } = new List<FacturaDetalle>();  // Navigation property

    }
}
