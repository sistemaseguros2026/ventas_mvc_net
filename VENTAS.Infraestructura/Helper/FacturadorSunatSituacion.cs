using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VENTAS.Infraestructura.Helper
{
    public static class FacturadorSunatSituacion
    {
        public static string POR_GENERAR_XML { get { return "01"; } }
        public static string XML_GENERADO { get { return "02"; } }
        public static string ENVIADO_Y_ACEPTADO_SUNAT { get { return "03"; } }
        public static string ENVIADO_Y_ACEPTADO_SUNAT_CON_OBS { get { return "04"; } }
        public static string RECHAZADO_POR_SUNAT { get { return "05"; } }
        public static string CON_ERRORES { get { return "06"; } }
        public static string POR_VALIDAR_XML { get { return "07"; } }
        public static string ENVIADO_A_SUNAT_POR_PROCESAR { get { return "08"; } }
        public static string ENVIADO_A_SUNAT_PROCESANDO { get { return "09"; } }
        public static string RECHAZADO_POR_SUNAT_10 { get { return "10"; } }


    }
}
