
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Runtime.Serialization;
using System.Text;

namespace VENTAS.Dominio.Entidades
{

    public class ingreso_dar : ingreso
    {
        public IEnumerable<ingreso_detalle_listar> Articulos { get; set; }
        public string ID_PROVEEDOR_NOMBRE { get; set; }
        public string ID_TIPO_COMPROBANTE_NOMBRE { get; set; }
        public string ID_FLUJO_CAJA { get; set; }
    }

}


