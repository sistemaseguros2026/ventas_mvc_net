
using System;
using System.Collections.Generic;
using System.Runtime.Serialization;

namespace VENTAS.Dominio.Entidades
{

    public class ingreso
    {
        public string ID_INGRESO { get; set; }
        public string ID_SUCURSAL { get; set; }
        public string ID_PROVEEDOR { get; set; }
        public string ID_TIPO_COMPROBANTE { get; set; }
        public string SERIE_COMPROBANTE { get; set; }
        public string NUMERO_COMPROBANTE { get; set; }
        public DateTime? FECHA_INGRESO { get; set; }
        public decimal? IMPUESTO { get; set; }
        public decimal? TOTAL { get; set; }
        public int? ESTADO { get; set; }
        public decimal? DESCUENTO { get; set; }
        public DateTime? FECHA_COMPRA { get; set; }
        public int? ESTADO_INGRESO { get; set; }
        public string ID_TIPO_MONEDA { get; set; }
        public string ID_FORMA_PAGO_COMPRA { get; set; }
        public decimal? TIPO_CAMBIO { get; set; }
        public decimal? TOTAL_SOLES { get; set; }
        public decimal? TOTAL_GASTO { get; set; }
        

    }
}

