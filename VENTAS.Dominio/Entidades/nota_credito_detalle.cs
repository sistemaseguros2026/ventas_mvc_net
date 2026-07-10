
using System;
using System.Collections.Generic;
using System.Runtime.Serialization;

namespace VENTAS.Dominio.Entidades
{

    public class nota_credito_detalle
    {

        public string ID_NOTA_CREDITO_DETALLE { get; set; }
        public string ID_NOTA_CREDITO { get; set; }
        public int? ID_ARTICULO { get; set; }
        public int? CANTIDAD { get; set; }
        public string DETALLE { get; set; }
        public decimal? PRECIO_VENTA { get; set; }
        public decimal? DESCUENTO { get; set; }
        public decimal? IMPUESTO { get; set; }
        public string CODIGO_TRIBUTO_IGV { get; set; }
        public int? ESTADO { get; set; }
        public string USUARIO_CREACION { get; set; }
        
    }
}

