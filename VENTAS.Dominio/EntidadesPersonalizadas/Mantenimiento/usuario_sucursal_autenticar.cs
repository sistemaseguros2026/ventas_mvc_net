using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using VENTAS.Dominio.Entidades;

namespace VENTAS.Dominio.Entidades
{
    public class usuario_sucursal_autenticar : usuario_sucursal
    {
        public string RAZON_SOCIAL { get; set; }
        public string RUC { get; set; }
        public string DIRECCION { get; set; }
        public string TELEFONO { get; set; }
        public string UBIGEO { get; set; }
        public string UBIGEO_DESC { get; set; }
        public decimal IMPUESTO { get; set; }
        public string ID_EMPLEADO_SUCURSAL { get; set; }
        public string ID_CARGO { get; set; }
        public string ID_CARGO_NOMBRE { get; set; }
        public IEnumerable<menuArbol> Menu { get; set; }
    }
}
