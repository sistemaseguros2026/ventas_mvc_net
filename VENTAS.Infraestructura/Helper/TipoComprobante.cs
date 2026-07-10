using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VENTAS.Infraestructura.Helper
{
    public static class TipoComprobanteSunat
    {
        public static string FACTURA { get { return "01"; } }
        public static string BOLETA { get { return "03"; } }
        public static string NOTA_CREDITO { get { return "07"; } }
        public static string NOTA_DEBITO { get { return "08"; } }
    }
    public static class TipoComprobanteVenta
    {
        public static string BOLETA_ELECTRONICA { get { return "2"; } }
        public static string FACTURA_ELECTRONICA { get { return "3"; } }
        public static string BOLETA { get { return "4"; } }
        public static string FACTURA { get { return "5"; } }
    }
}
