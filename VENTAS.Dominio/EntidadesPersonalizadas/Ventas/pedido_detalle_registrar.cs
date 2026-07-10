using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using VENTAS.Dominio.Entidades;

namespace VENTAS.Dominio.Entidades
{
    public class pedido_detalle_registrar : pedido_detalle
    {
        public string ID_SUCURSAL { get; set; }
        public string USUARIO_CREACION { get; set; }
        public int? ESTADO_PEDIDO { get; set; }
        public int? STOCK_TOTAL { get; set; }
        public decimal? PRECIO_VENTA_PUBLICO { get; set; }
        public decimal? PRECIO_VENTA_DISTRIBUIDOR { get; set; }
        public decimal? PRECIO_VENTA_CREDITO { get; set; }
        public string ID_UNIDAD_MEDIDA_DESC { get; set; }
        public string ID_UNIDAD_MEDIDA_PREF { get; set; }
    }
}
