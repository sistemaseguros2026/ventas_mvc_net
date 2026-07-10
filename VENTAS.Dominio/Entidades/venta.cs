
using System;
using System.Collections.Generic;
using System.Runtime.Serialization;

namespace VENTAS.Dominio.Entidades
{

    public class venta
    {
        public string ID_VENTA { get; set; }
        public string ID_PEDIDO { get; set; }
        public string ID_SUCURSAL { get; set; }
        public string ID_EMPLEADO_SUCURSAL { get; set; }
        public string ID_TIPO_VENTA { get; set; }
        public string ID_TIPO_COMPROBANTE_VENTA { get; set; }
        public string SERIE_COMPROBANTE { get; set; }
        public string NUMERO_COMPROBANTE { get; set; }
        public DateTime? FECHA_VENTA { get; set; }
        public decimal? IMPUESTO { get; set; }
        public decimal? TOTAL_VENTA { get; set; }
        public decimal? TOTAL_PAGADO { get; set; }
        public decimal? TOTAL_ANTERIOR { get; set; }
        public decimal? DEVOLUCION { get; set; }
        public decimal? DESCUENTO { get; set; }
        public string ESTADO_PAGO { get; set; }
        public string UBIGEO { get; set; }
        public int? ESTADO { get; set; }
        public string USUARIO_CREACION { get; set; }
        public DateTime? FECHA_PAGO { get; set; }
        public string TIPO_MONEDA { get; set; }

        public decimal? PORCENTAJE_IGV { get; set; }

        public TimeSpan? HORA_VENTA { get; set; }
        public string ESTADO_SUNAT { get; set; }
        public DateTime? FECHA_GENERACION_SUNAT { get; set; }
        public DateTime? FECHA_ENVIO_SUNAT { get; set; }
        public string OBSERVACION { get; set; }
        public bool? DADO_BAJA { get; set; }
        public DateTime? FECHA_BAJA { get; set; }
        public string NOTA_CREDITO_ACTUAL { get; set; }
        public decimal? TOTAL_VENTA_ACTUAL { get; set; }
        public int? ID_CLIENTE_DOMICILIO { get; set; }
        public int? DIAS_CREDITO { get; set; }
    }
}

