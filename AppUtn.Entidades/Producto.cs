using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AppUtn.Entidades
{
    //CODE FIRST: PRIMERO EL CODIGO Y LUEGO LA BDD
    public class Producto
    {
        [Key]
        public int Id { get; set; }
        public string Name { get; set; }
        public String Descripcion { get; set; }
        public String UnidadMedida { get; set; }
        public double Precio { get; set; }
        public double IVA { get; set; }
        public int Stock { get; set; }

        public String? Clasificacion { get; set; }
    }
}
