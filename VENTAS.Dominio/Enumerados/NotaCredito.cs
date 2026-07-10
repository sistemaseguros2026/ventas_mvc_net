using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VENTAS.Dominio.Enumerados
{
    public static class MotivoSustento
    {
        public static string ANULACION_OPERACION { get { return "01"; } }
        public static string ANULACION_ERROR_RUC { get { return "02"; } }
        public static string CORRECCION_ERROR_DESCRIPCION { get { return "03"; } }
        public static string DESCUENTO_GLOBAL { get { return "04"; } }
        public static string DESCUENTO_ITEM { get { return "05"; } }
        public static string DEVOLUCION_TOTAL { get { return "06"; } }
        public static string DEVOLUCION_ITEM { get { return "07"; } }
        public static string BONIFICACION { get { return "08"; } }
        public static string DISMINUCION_VALOR { get { return "09"; } }
        public static string OTROS_CONCEPTOS { get { return "10"; } }

    }
    //public static class TipoOperacionNota
    //{
    //    public static string VENTA_INTERNA { get { return "0101"; } }

    //}
    //public static class TipoOperacionNotaCredito
    //{
    //    public static string ANULACION_OPERACION { get { return "30001"; } }
    //    public static string DEVOLUCION_ITEM { get { return "30002"; } }
    //    public static string DESCUENTO_ITEM { get { return "30003"; } }

    //}

}