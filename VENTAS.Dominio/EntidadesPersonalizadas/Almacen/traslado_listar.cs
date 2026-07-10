
using System;
using System.Collections.Generic;

namespace VENTAS.Dominio.Entidades
{
    public class traslado_listar : traslado
    {
        public string PARTIDA_SUCURSAL { get; set; }
        public string PARTIDA_UBIGEO_DESC { get; set; }
        public string ID_MOTIVO_TRASLADO_DESC { get; set; }
        public string ID_CLIENTE_DESC { get; set; }
        public string CLIENTE_NOMBRE { get; set; }
        public string LLEGADA_UBIGEO_DESC { get; set; }
        public string ID_VENTA_DESC { get; set; }
        public string ID_PEDIDO { get; set; }
        public string ID_TIPO_COMPROBANTE_VENTA { get; set; }
        public string SERIE_COMPROBANTE_VENTA { get; set; }
        public string NUMERO_COMPROBANTE_VENTA { get; set; }
        public string ID_TRASLADO_ESTADO_DESC { get; set; }

        public IEnumerable<traslado_detalle_registrar> Detalle { get; set; }
    }
}

