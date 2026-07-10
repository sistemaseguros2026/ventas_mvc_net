using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using VENTAS.Dominio.Entidades;

namespace VENTAS.Dominio.Entidades
{
    public class boleta_detalle : pedido_detalle
    {
        public string CODIGO { get; set; }
        public decimal PRECIO_VENTA_TOTAL { get; set; }
        
    }
}
