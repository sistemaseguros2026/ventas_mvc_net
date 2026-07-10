
using System;
using System.Collections.Generic;
using System.Runtime.Serialization;

namespace VENTAS.Dominio.Entidades
{

    public class pedido_detalle
    {
        public string ID_PEDIDO_DETALLE { get; set; }
        public string ID_PEDIDO { get; set; }
        public int ID_ARTICULO { get; set; }
        public string CODIGO { get; set; }
        public string NOMBRE { get; set; }
        public string DETALLE { get; set; }
        public int? CANTIDAD { get; set; }
        public decimal? PRECIO_VENTA { get; set; }
        public decimal? DESCUENTO { get; set; }
        public decimal? IMPUESTO { get; set; }
        public int? ESTADO { get; set; }

        public string CODIGO_UNIDAD_MEDIDA { get; set; }
        public string CODIGO_PRODUCTO_SUNAT { get; set; }
        public string CODIGO_TRIBUTO_IGV { get; set; }//IGV(1000) - IVAP(1016) - EXP(9995) - GRA(9996) - EXO(9997) - INA(9998)

        public int? ORDEN { get; set; }
        public string USUARIO_CREACION { get; set; }

        
    }
}

