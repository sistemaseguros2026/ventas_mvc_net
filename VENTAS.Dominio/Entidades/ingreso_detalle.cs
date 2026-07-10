
using System;
using System.Collections.Generic;
using System.Runtime.Serialization;

namespace VENTAS.Dominio.Entidades
{

    public class ingreso_detalle
    {

        public string ID_INGRESO_DETALLE { get; set; }
        public string ID_INGRESO { get; set; }
        public string ID_SUCURSAL { get; set; }
        public int ID_ARTICULO { get; set; }
        public int? STOCK_INGRESO { get; set; }
        public int? STOCK_ACTUAL { get; set; }
        public decimal? PRECIO_COMPRA { get; set; }
        public int? ESTADO { get; set; }
        public string USUARIO_REGISTRO { get; set; }
        public int? ORDEN { get; set; }

    }
}

