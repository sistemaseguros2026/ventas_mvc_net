
using System;
using System.Collections.Generic;
using System.Runtime.Serialization;

namespace VENTAS.Dominio.Entidades
{

    public class articulo_kardex_filter:articulo_stock
    {
        public string NOMBRE_ARTICULO { get; set; }
        public string CODIGO_ARTICULO { get; set; }
        public string RAZON_SOCIAL { get; set; }
        public string DIRECCION { get; set; }
        public string TELEFONO { get; set; }
        public string UBIGEO_DESC { get; set; }
    }
}

