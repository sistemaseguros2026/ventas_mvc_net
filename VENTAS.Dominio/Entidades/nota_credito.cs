
using System;
using System.Collections.Generic;
using System.Runtime.Serialization;

namespace VENTAS.Dominio.Entidades
{

    public class nota_credito
    {

        public string ID_NOTA_CREDITO { get; set; }
        public string ID_SUCURSAL { get; set; }
        public string ID_TIPO_OPERACION_NOTA { get; set; }
        public string ID_VENTA { get; set; }
        public string SERIE_COMPROBANTE { get; set; }
        public string NUMERO_COMPROBANTE { get; set; }
        public DateTime FECHA_EMISION { get; set; }
        public TimeSpan? HORA_EMISION { get; set; }
        public string ID_TIPO_MOTIVO_SUSTENTO { get; set; }
        public string MOTIVO_SUSTENTO { get; set; }
        public decimal? IMPUESTO { get; set; }
        public decimal? TOTAL_VENTA { get; set; }
        public decimal? DESCUENTO { get; set; }
        public string ESTADO_SUNAT { get; set; }
        public DateTime? FECHA_GENERACION_SUNAT { get; set; }
        public DateTime? FECHA_ENVIO_SUNAT { get; set; }
        public int? ESTADO { get; set; }

        public string USUARIO_CREACION { get; set; }

        public bool? DADO_BAJA { get; set; }
        public DateTime? FECHA_BAJA { get; set; }

    }
}

