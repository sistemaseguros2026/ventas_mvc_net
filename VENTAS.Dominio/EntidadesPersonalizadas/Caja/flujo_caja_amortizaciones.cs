using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using VENTAS.Dominio.Entidades;

namespace VENTAS.Dominio.Entidades
{
    public class flujo_caja_amortizaciones
    {
        public string CLIENTE_NOMBRE { get; set; }
        public string ID_TIPO_COMPROBANTE_NOMBRE { get; set; }
        public string SERIE_COMPROBANTE { get; set; }
        public string NUMERO_COMPROBANTE { get; set; }
        public decimal? MONTO_PAGADO { get; set; }
        public decimal? TOTAL_PAGADO { get; set; }
        public decimal? TOTAL_PENDIENTE { get; set; }
        public decimal? TOTAL_VENTA { get; set; }
        public string ESTADO_PAGO_NOMBRE { get; set; }
        public string BANCO_NOMBRE { get; set; }


    }
}
