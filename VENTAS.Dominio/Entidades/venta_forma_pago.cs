
using System;
using System.Collections.Generic;
using System.Runtime.Serialization;

namespace VENTAS.Dominio.Entidades
{

    public class venta_forma_pago
    {
        public string ID_VENTA { get; set; }
        public string ID_TIPO_FORMA_PAGO { get; set; }
        public string ID_TIPO_TARJETA_PAGO { get; set; }
        public string NRO_TARJETA { get; set; }
        public int NRO_PAGO { get; set; }
        public DateTime FECHA { get; set; }
        public decimal? MONTO { get; set; }
        public string NRO_RECIBO { get; set; }
        
        public int? ESTADO { get; set; }
        public string USUARIO_CREACION { get; set; }

        public string ID_TIPO_FORMA_PAGO_NOMBRE { get; set; }
        public string ID_FLUJO_CAJA { get; set; }
        public bool? ULTIMO_PAGO { get; set; }
        public int? ID_BANCO { get; set; }
    }
}

