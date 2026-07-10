
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Runtime.Serialization;
using System.Text;

namespace VENTAS.Dominio.Entidades
{

    public class articulo_kardex
    {
        public int ORDEN { get; set; }
        public string TIPO { get; set; }
        public string ID_ARTICULO { get; set; }
        public DateTime? FECHA { get; set; }
        public string DETALLE { get; set; }
        public int? CANTIDAD_ENTRADA { get; set; }
        public decimal? PRECIO_ENTRADA { get; set; }
        public decimal? TOTAL_ENTRADA { get; set; }
        public int? CANTIDAD_SALIDA { get; set; }
        public decimal? PRECIO_SALIDA { get; set; }
        public decimal? TOTAL_SALIDA { get; set; }
        public int? CANTIDAD_SALDO { get; set; }
        public decimal? PRECIO_SALDO { get; set; }
        public decimal? TOTAL_SALDO { get; set; }
        public DateTime? FECHA_CREACION { get; set; }

    }

}


