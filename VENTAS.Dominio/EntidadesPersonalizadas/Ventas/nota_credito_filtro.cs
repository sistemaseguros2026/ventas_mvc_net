using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using VENTAS.Dominio.Entidades;

namespace VENTAS.Dominio.Entidades
{
    public class nota_credito_filtro 
    {
        public string ID_NOTA_CREDITO { get; set; }
        public string ID_SUCURSAL { get; set; }
        public string SERIE_COMPROBANTE { get; set; }
        public string NUMERO_COMPROBANTE { get; set; }
        public DateTime? FECHA_EMISION { get; set; }
        public string ID_TIPO_MOTIVO_SUSTENTO { get; set; }

        public string SERIE_COMPROBANTE_VENTA { get; set; }
        public string NUMERO_COMPROBANTE_VENTA { get; set; }

    }
}
