
using System;
using System.Collections.Generic;
using System.Runtime.Serialization;

namespace VENTAS.Dominio.Entidades
{

    public class articulo_stock
    {

        public string ID_ARTICULO_STOCK { get; set; }
        public string ID_SUCURSAL { get; set; }
        public int ID_ARTICULO { get; set; }
        public int? STOCK_TOTAL { get; set; }
        public int? STOCK_MINIMO { get; set; }
        public decimal? PRECIO_VENTA_DISTRIBUIDOR { get; set; }
        public decimal? PRECIO_VENTA_PUBLICO { get; set; }
        public decimal? PRECIO_VENTA_CREDITO { get; set; }
        public decimal? PRECIO_COMPRA { get; set; }
        public int? ESTADO { get; set; }
        public string OPERACION { get; set; }
        public string ID_OPERACION { get; set; }
        public string CODIGO_TRIBUTO_IGV { get; set; }//IGV(1000) - IVAP(1016) - EXP(9995) - GRA(9996) - EXO(9997) - INA(9998)
        public string OPERACION_NOMBRE { get; set; }
        public string OPERACION_ACCION { get; set; }
        public string OPERACION_IDENTIFICADOR { get; set; }
    }
}

