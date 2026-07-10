using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VENTAS.Dominio.Enumerados
{
    public static class TipoVenta
    {
        public static string CONTADO { get { return "1"; } }
        public static string CREDITO { get { return "2"; } }

    }
    public static class TipoFormaPago
    {
        public static string EFECTIVO { get { return "1"; } }
        public static string TARJETA_DEBITO { get { return "2"; } }
        public static string TARJETA_CREDITO { get { return "3"; } }
        public static string CHEQUE { get { return "4"; } }
        public static string DEPOSITO { get { return "5"; } }

    }
    public static class EstadoSunat
    {

        public static string POR_GENERAR_XML { get { return "01"; } }
        public static string XML_GENERADO { get { return "02"; } }
        public static string ENV_Y_ACEP_SUNAT { get { return "03"; } }
        public static string ENV_Y_ACEP_SUNAT_CON_OBS { get { return "04"; } }
        public static string RECHAZADO_POR_SUNAT { get { return "05"; } }
        public static string CON_ERRORES { get { return "06"; } }
        public static string POR_VALIDAR_XML { get { return "07"; } }
        public static string ENV_A_SUNAT_POR_PROCESAR { get { return "08"; } }
        public static string ENV_A_SUNAT_PROCESANDO { get { return "09"; } }
        public static string RECHAZADO_POR_SUNAT_10 { get { return "10"; } }

    }
    public static class SunatValidacionResponse
    {
        public static string ERROR { get { return "ERROR"; } }
        public static string EXITO { get { return "EXITO"; } }

    }
    public static class EstadoPago
    {
        public static string CANCELADO { get { return "1"; } }
        public static string POR_CANCELAR { get { return "2"; } }

    }
    public static class CodigoTipoTributoIgv
    {
        public static string IGV { get { return "1000"; } }
        public static string IVAP { get { return "1016"; } }
        public static string ISC { get { return "2000"; } }
        public static string EXP { get { return "9995"; } }
        public static string GRA { get { return "9996"; } }
        public static string EXO { get { return "9997"; } }
        public static string INA { get { return "9998"; } }

    }
    public static class VentaCreditoValid
    {
        public static int NRO_CREDITOS_VENCIDOS => Convert.ToInt32(ConfigurationManager.AppSettings["VENTA.NRO_CREDITOS_VENCIDOS"]);
        public static int DIAS_CREDITO_VENCIDO => Convert.ToInt32(ConfigurationManager.AppSettings["VENTA.DIAS_CREDITO_VENCIDO"]);
    }

    public static class HelperFacturadorSunat
    {
        public static string GetNombreTibutoIgv(this string codTributoIgv)
        {

            switch (codTributoIgv)
            {
                case "1000":
                    return "IGV";
                case "1016":
                    return "IVAP";
                case "2000":
                    return "ISC";
                case "9995":
                    return "EXP";
                case "9996":
                    return "GRA";
                case "9997":
                    return "EXO";
                case "9998":
                    return "INA";
                default:
                    return "";
            }



        }
        public static string GetCodigoTipoTibutoIgv(this string codTributoIgv)
        {

            switch (codTributoIgv)
            {
                case "1000":
                    return "VAT";
                //case "1016":
                //    return "IVAP";
                case "2000":
                    return "EXC";
                case "9995":
                    return "FRE";
                case "9996":
                    return "FRE";
                case "9997":
                    return "VAT";
                case "9998":
                    return "FRE";
                case "9999":
                    return "OTH";
                default:
                    return "";
            }



        }
        public static decimal GetMontoBaseIgv(this decimal monto, string codTributoIgv, decimal porcentajeIgv)
        {

            switch (codTributoIgv)
            {
                case "1000":
                    return monto * (porcentajeIgv / 100);
                case "9996":
                    return monto;
                case "9997":
                    return monto;
                case "9998":
                    return 0;
                default:
                    return monto;
            }



        }
        public static string GetTipoAfectaIgv(this string codTributoIgv)
        {

            switch (codTributoIgv)
            {
                case "1000":
                    return "10";
                case "9996":
                    return "21";
                case "9997":
                    return "20";
                case "9998":
                    return "30";
                default:
                    return "10";
            }



        }
    }
}