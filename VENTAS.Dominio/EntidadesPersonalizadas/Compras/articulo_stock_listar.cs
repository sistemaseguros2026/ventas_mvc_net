
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Runtime.Serialization;
using System.Text;

namespace VENTAS.Dominio.Entidades
{

    public class articulo_stock_listar : articulo
    {
        public string ID_SUCURSAL { get; set; }
        public string ID_CATEGORIA_NOMBRE { get; set; }
        public string ID_UNIDAD_MEDIDA_NOMBRE { get; set; }
        public string ID_ARTICULO_STOCK { get; set; }
        public int? STOCK_TOTAL { get; set; }
        public int? STOCK_MINIMO { get; set; }
        public decimal? PRECIO_VENTA_PUBLICO { get; set; }
        public decimal? PRECIO_VENTA_DISTRIBUIDOR { get; set; }
        public decimal? PRECIO_VENTA_CREDITO { get; set; }
        public decimal? PRECIO_COMPRA { get; set; }
        public bool? CON_STOCK { get; set; }
        public bool? SIN_STOCK { get; set; }
        public bool? CON_STOCK_MINIMO { get; set; }
        public string ID_UNIDAD_MEDIDA_PREF { get; set; }
    }

}


