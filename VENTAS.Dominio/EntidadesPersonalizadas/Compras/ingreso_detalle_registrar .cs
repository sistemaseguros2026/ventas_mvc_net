
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Runtime.Serialization;
using System.Text;

namespace VENTAS.Dominio.Entidades
{

    public class ingreso_detalle_registrar : ingreso_detalle
    {

        public string ID_ARTICULO_STOCK { get; set; }
        public int? STOCK_TOTAL { get; set; }
        public int? STOCK_MINIMO { get; set; }
        public decimal? PRECIO_VENTA_PUBLICO { get; set; }
        public decimal? PRECIO_VENTA_DISTRIBUIDOR { get; set; }
        public decimal? PRECIO_VENTA_CREDITO { get; set; }
        public string USUARIO_REGISTRO { get; set; }

        public string ID_ARTICULO_NOMBRE { get; set; }
        
    }

}


