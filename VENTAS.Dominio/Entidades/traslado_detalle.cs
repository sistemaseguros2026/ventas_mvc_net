
using System;
namespace VENTAS.Dominio.Entidades
{
    public class traslado_detalle
    {
        public string ID_TRASLADO_DETALLE { get; set; }
        public string ID_TRASLADO { get; set; }
        public int ID_ARTICULO { get; set; }
        public string DETALLE { get; set; }

        public int? CANTIDAD { get; set; }
        public decimal? PRECIO_UNITARIO { get; set; }
        public decimal? PESO { get; set; }
        public decimal? PRECIO { get; set; }
        public int? ESTADO { get; set; }
        public int? ORDEN { get; set; }
    }
}

