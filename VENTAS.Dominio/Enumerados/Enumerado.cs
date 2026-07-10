using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VENTAS.Dominio.Enumerados
{
    public static class Estado
    {
        public static int INACTIVO { get { return 0; } }
        public static int ACTIVO { get { return 1; } }
        public static int ELIMINADO { get { return 2; } }

    }
    public static class TipoMoneda
    {
        public static string SOLES { get { return "PEN"; } }
        public static string DOLARES { get { return "USD"; } }

    }
    public static class EstadoIngreso
    {
        public static int PENDIENTE { get { return 1; } }
        public static int INGRESADO { get { return 2; } }

    }
    public static class FormaPagoCompra
    {
        public static string EFECTIVO { get { return "1"; } }
        public static string DEPOSITO { get { return "2"; } }

    }
    public static class TipoTraslado
    {
        public static string INGRESO { get { return "1"; } }
        public static string SALIDA { get { return "2"; } }

    }
    public static class MotivoTraslado
    {
        public static string VENTA { get { return "01"; } }
        public static string COMPRA { get { return "02"; } }
        public static string TRASLADO_MISMA_EMPRESA { get { return "04"; } }
        public static string IMPORTACION { get { return "08"; } }
        public static string EXPORTACION { get { return "09"; } }
        public static string OTROS { get { return "13"; } }
        public static string VENTA_SUJETA_CONFIRM_COMPRADOR { get { return "14"; } }
        public static string TRASLADO_EMISOR_ITINERANTE_CP { get { return "18"; } }
        public static string TRASLADO_ZONA_PRIMARIA { get { return "19"; } }

    }
    public static class TrasladoEstado
    {
        public static string EMITIDO { get { return "1"; } }
        public static string EN_RUTA { get { return "2"; } }
        public static string RECIBIDO_CONFORME { get { return "3"; } }
        public static string RECIBIDO_OBSERVADO { get { return "4"; } }
    }
    public static class RegexEnum
    {
        //public static string DNI { get { return "1"; } }
        public static string RUC { get { return "^(10|20)[0-9]{9}$"; } }

    }
    public static class TipoDocumento
    {
        public static string SIN_DOCUMENTO { get { return "0"; } }
        public static string DNI { get { return "1"; } }
        public static string CARNET_EXTRANJERIA { get { return "4"; } }
        public static string RUC { get { return "6"; } }
        public static string PASAPORTE { get { return "7"; } }

    }
    public static class MontoClienteObligado
    {
        public static decimal BOLETA { get { return 350; } }
        public static decimal FACTURA { get { return 350; } }


    }
    public static class TipoCliente
    {
        public static short NORMAL { get { return 1; } }
        public static short PREMIUN { get { return 2; } }
        public static short MOROSO { get { return 3; } }


    }

}