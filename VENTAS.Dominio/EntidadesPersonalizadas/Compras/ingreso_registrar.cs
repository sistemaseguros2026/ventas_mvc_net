
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Runtime.Serialization;
using System.Text;

namespace VENTAS.Dominio.Entidades
{

    public class ingreso_registrar : ingreso
    {
        public IEnumerable<ingreso_detalle_registrar> Articulos { get; set; }
        public string ID_FLUJO_CAJA { get; set; }
        public bool AFECTA_STOCK { get; set; }
        public string ID_INSERT { get; set; }
        
    }

}


