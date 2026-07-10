
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Runtime.Serialization;
using System.Text;

namespace VENTAS.Dominio.Entidades
{

    public class flujo_caja_dar : flujo_caja
    {
        public string ID_TIPO_OPERACION_DESC { get; set; }
        public string ID_TIPO_FLUJO { get; set; }
        public string ID_TIPO_FLUJO_DESC { get; set; }
        public decimal? VENTAS_CONTADO { get; set; }
        public decimal? VENTAS_CREDITO { get; set; }
        public decimal? VENTAS_TOTAL { get; set; }
        public decimal? VENTAS_CONTADO_EFECTIVO { get; set; }
        public decimal? VENTAS_CONTADO_OTROS { get; set; }
        public decimal? TOTAL_VENTA_CONTADO { get; set; }
        public decimal? AMORTIZACION_CONTADO_EFECTIVO { get; set; }
        public decimal? AMORTIZACION_CONTADO_OTROS { get; set; }
        public decimal? TOTAL_AMORTIZACION { get; set; }
        public decimal? TOTAL_SALIDA { get; set; }
        public decimal? TOTAL { get; set; }
        public decimal? TOTAL_CONTADO { get; set; }
        public decimal? TOTAL_EFECTIVO { get; set; }

        //public decimal? TOTAL_ENTRADA { get; set; }
        //public decimal? TOTAL_ENTRADA_EFECTIVO { get; set; }

        //public decimal? TOTAL_AMORTIZACION_EFECTIVO { get; set; }

    }

}


