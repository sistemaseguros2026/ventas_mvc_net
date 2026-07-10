using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VENTAS.Infraestructura.Helper
{
    public static class TipoOperacion
    {

        public static string VENTA { get { return "10001"; } }
        public static string PAGO_VENTA_CREDITO { get { return "10002"; } }
        public static string INGRESO_ALMACEN { get { return "20001"; } }

        //NOTA DE CREDITO
        public static string ANULACION_OPERACION { get { return "30001"; } }
        public static string DEVOLUCION_ITEM { get { return "30002"; } }
        public static string DESCUENTO_ITEM { get { return "30003"; } }
        public static string DESCUENTO_GLOBAL { get { return "30004"; } }
    }
}
