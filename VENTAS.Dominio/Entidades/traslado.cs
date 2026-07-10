
using System;
namespace VENTAS.Dominio.Entidades
{
    public class traslado
    {
        public string ID_TRASLADO { get; set; }
        public string ID_SUCURSAL { get; set; }
        public string ID_TIPO_TRASLADO { get; set; }
        public string ID_MODALIDAD_TRASLADO { get; set; }
        public string ID_TIPO_COMPROBANTE_TRASLADO { get; set; }
        public string ID_MOTIVO_TRASLADO { get; set; }
        public string SERIE_COMPROBANTE { get; set; }
        public string NUMERO_COMPROBANTE { get; set; }
        public DateTime? FECHA_EMISION { get; set; }
        public DateTime? FECHA_TRASLADO { get; set; }
        public DateTime? FECHA_INGRESO { get; set; }
        public string ID_CLIENTE { get; set; }
        public string PARTIDA_DIRECCION { get; set; }
        public string PARTIDA_UBIGEO { get; set; }
        public string LLEGADA_DIRECCION { get; set; }
        public string LLEGADA_UBIGEO { get; set; }
        public string TRANSPORTE_PLACA { get; set; }
        public string TRANSPORTE_LICENCIA { get; set; }
        public string TRANSPORTE_CERTIFICADO { get; set; }
        public string TRANSPORTE_RUC { get; set; }
        public string TRANSPORTE_NOMBRE { get; set; }

        public decimal? PESO { get; set; }
        public short? BULTOS { get; set; }
        public string OBSERVACIONES { get; set; }
        public string ID_TRASLADO_SALIDA { get; set; }
        public string ID_VENTA { get; set; }
        public string ID_TRASLADO_ESTADO { get; set; }
        public string IMAGEN { get; set; }
        public int? ESTADO { get; set; }

        public string ELIMINAR_SUSTENTO { get; set; }
    }
}

