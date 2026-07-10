using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using VENTAS.Dominio.Entidades;

namespace VENTAS.Dominio.Entidades
{
    public class nota_credito_detalle_registrar : nota_credito_detalle
    {
        public string ID_SUCURSAL { get; set; }
        public string USUARIO_CREACION { get; set; }
        public int? STOCK_TOTAL { get; set; }
        public decimal? PRECIO_VENTA_PUBLICO { get; set; }
        public decimal? PRECIO_VENTA_DISTRIBUIDOR { get; set; }
        public string ID_UNIDAD_MEDIDA_DESC { get; set; }
        public string ID_UNIDAD_MEDIDA_PREF { get; set; }

        public string CODIGO_UNIDAD_MEDIDA { get; set; }
        public string CODIGO { get; set; }
        public string CODIGO_PRODUCTO_SUNAT { get; set; }
        public string NOMBRE { get; set; }
        

    }
}
