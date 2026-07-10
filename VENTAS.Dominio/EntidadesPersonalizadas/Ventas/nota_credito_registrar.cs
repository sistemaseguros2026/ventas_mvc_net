
using System;
using System.Collections.Generic;
using System.Runtime.Serialization;

namespace VENTAS.Dominio.Entidades
{

    public class nota_credito_registrar:nota_credito
    {
        
        public IEnumerable<nota_credito_detalle_registrar> Detalle { get; set; }

        public string RUC_SUCURSAL { get; set; }
        public string TIPO_MONEDA { get; set; }
        public decimal? PORCENTAJE_IGV { get; set; }

        public decimal? TOTAL_VENTA_ACTUAL { get; set; }
        public string ID_TIPO_VENTA { get; set; }
        public string ID_TIPO_COMPROBANTE_VENTA { get; set; }

        public string SERIE_COMPROBANTE_VENTA { get; set; }
        public string NUMERO_COMPROBANTE_VENTA { get; set; }

        
        public string TIPO_DOCUMENTO_CLIENTE { get; set; }
        public string NUMERO_DOCUMENTO_CLIENTE { get; set; }
        public string CLIENTE_NOMBRE_SIMPLE { get; set; }
        

    }
}

