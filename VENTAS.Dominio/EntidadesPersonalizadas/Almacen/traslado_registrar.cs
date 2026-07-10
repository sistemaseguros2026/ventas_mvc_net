
using System;
using System.Collections.Generic;

namespace VENTAS.Dominio.Entidades
{
    public class traslado_registrar : traslado
    {
        public traslado_registrar Clone()
        {
            return (traslado_registrar)MemberwiseClone();
        }
        public string ID_INSERT { get; set; }
        public string SERIE_COMPROBANTE_VENTA { get; set; }
        public string NUMERO_COMPROBANTE_VENTA { get; set; }
        public IEnumerable<traslado_detalle_registrar> Detalle { get; set; }

    }
}

