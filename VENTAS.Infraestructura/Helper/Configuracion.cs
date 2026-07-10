using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VENTAS.Infraestructura.Helper
{
    public class Configuracion
    {
        public static KeyValuePair<string, string> GetValoresSuperUsuario
        {
            get
            {
                var datos = ConfigurationManager.AppSettings["WebAplication.Encrypt.User"].Split(',');
                return new KeyValuePair<string, string>(datos[0], datos[1]);
            }
        }

        public static string GetCertificadoPathFile
        {
            get
            {
                var valor = ConfigurationManager.AppSettings["FACT.VENTAS.CERT"];
                return valor;
            }
        }

        public static string GetCertificadoPassword
        {
            get
            {
                var valor = "vwGcNgbaJgCpGPu9";
                return valor;
            }
        }
        public static string GetSunatHost
        {
            get
            {
                var valor = ConfigurationManager.AppSettings["Sunat.Host"];
                return valor;
            }
        }
        public static string GetXmlFirmadoPathFile
        {
            get
            {
                var valor = ConfigurationManager.AppSettings["FACT.VENTAS.FIRMA"];
                return valor;
            }
        }
        public static string GetXmlParseadoPathFile
        {
            get
            {
                var valor = ConfigurationManager.AppSettings["FACT.VENTAS.PARSE"];
                return valor;
            }
        }
        public static string GetXmlFirmadoEnvioPathFile
        {
            get
            {
                var valor = ConfigurationManager.AppSettings["FACT.VENTAS.ENVIO"];
                return valor;
            }
        }
        public static string GetFacturadorSunatDataBase
        {
            get
            {
                var valor = ConfigurationManager.AppSettings["FACTURADOR.SUNAT.DB"];
                return valor;
            }
        }
        public static string GetFacturadorSunatUrlEnvio
        {
            get
            {
                var valor = ConfigurationManager.AppSettings["FACTURADOR.SUNAT.URL.ENVIO"];
                return valor;
            }
        }
        public static string GetFacturadorSunatUrlGenerarXml
        {
            get
            {
                //Ruta del facturador .jar
                //sistema.facturador>>resources>>GenerateDocumentResource.class>>generarXml
                //generarComprobantePagoSunat>>firmarComprimirXml>>XsltCpeValidator>>validarXML
                var valor = ConfigurationManager.AppSettings["FACTURADOR.SUNAT.URL.GENERAR.XML"];
                return valor;
            }
        }
        public static string GetCodigoQrPathFile
        {
            get
            {
                var valor = ConfigurationManager.AppSettings["FACT.VENTAS.QR"];
                return valor;
            }
        }
        public static string GetCodigoPdf41PathFile
        {
            get
            {
                var valor = ConfigurationManager.AppSettings["FACT.VENTAS.PDF417"];
                return valor;
            }
        }
        public static string GetCodigoHashPathFile
        {
            get
            {
                var valor = ConfigurationManager.AppSettings["FACT.VENTAS.HASH"];
                return valor;
            }
        }
        public static string GetKardexTemplatePath
        {
            get
            {
                var result = "";
                var data = ConfigurationManager.AppSettings["KARDEX.TEMPLATE.PATH"];

                if (!string.IsNullOrEmpty(data))
                    result = data;

                return result;
            }
        }
        public static string GetVentaTemplateExcel
        {
            get
            {
                var result = "";
                var data = ConfigurationManager.AppSettings["VENTA.TEMPLATE.EXCEL"];

                if (!string.IsNullOrEmpty(data))
                    result = data;

                return result;
            }
        }
        public static string GetVentaRangoFechaTemplateExcel
        {
            get
            {
                var result = "";
                var data = ConfigurationManager.AppSettings["VENTA.RANGO_FECHA.TEMPLATE.EXCEL"];

                if (!string.IsNullOrEmpty(data))
                    result = data;

                return result;
            }
        }
        public static string GetVentaCreditosVendedorTemplateExcel
        {
            get
            {
                var result = "";
                var data = ConfigurationManager.AppSettings["VENTA.CREDITOS_VENDEDOR.TEMPLATE.EXCEL"];

                if (!string.IsNullOrEmpty(data))
                    result = data;

                return result;
            }
        }
        public static string GetVentaArticulosVendedorTemplateExcel
        {
            get
            {
                var result = "";
                var data = ConfigurationManager.AppSettings["VENTA.ARTICULOS_VENDEDOR.TEMPLATE.EXCEL"];

                if (!string.IsNullOrEmpty(data))
                    result = data;

                return result;
            }
        }
    }
}
