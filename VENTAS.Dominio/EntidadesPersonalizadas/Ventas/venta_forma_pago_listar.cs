
using System;
using System.Collections.Generic;
using System.Runtime.Serialization;

namespace VENTAS.Dominio.Entidades
{

    public class venta_forma_pago_listar:venta_forma_pago
    {
        
        public string ID_TIPO_COMPROBANTE_VENTA_NOMBRE { get; set; }
        public string SERIE_COMPROBANTE { get; set; }
        public string NUMERO_COMPROBANTE { get; set; }
        //public  TotalVenta { get; set; }
    }
}

