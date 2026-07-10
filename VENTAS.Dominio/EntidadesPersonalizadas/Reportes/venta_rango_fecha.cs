using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using VENTAS.Dominio.EntidadesTransaccionales;

namespace VENTAS.Dominio.Entidades
{
    public class venta_rango_fecha
    {
        public string ID_SUCURSAL_NOMBRE { get; set; }
        public string ID_SUCURSAL { get; set; }
        public DateTime? FECHA_INICIO { get; set; }
        public DateTime? FECHA_FIN { get; set; }
        public string ID_TIPO_VENTA { get; set; }
        public string ID_EMPLEADO_SUCURSAL { get; set; }
        public string CODIGO_ARTICULO { get; set; }
        public venta_rango_fecha_cabecera cabecera { get; set; }
        public IEnumerable<venta_rango_fecha_detalle> detalle { get; set; }
        public PaginadoResponse<venta_rango_fecha_detalle> detallePaginado { get; set; }

    }
    public class venta_rango_fecha_cabecera
    {
        public decimal? TOTAL_VENTA { get; set; }
        public decimal? TOTAL_PAGADO { get; set; }
        public decimal? TOTAL_PENDIENTE { get; set; }
        public int? CANTIDAD_VENTA { get; set; }
        public int? CANTIDAD_CONTADO { get; set; }
        public int? CANTIDAD_CREDITO { get; set; }
        public decimal? TOTAL_CONTADO { get; set; }
        public decimal? TOTAL_CREDITO { get; set; }


    }
    public class venta_rango_fecha_detalle
    {
        public DateTime? FECHA_VENTA { get; set; }
        public string ID_TIPO_VENTA_NOMBRE { get; set; }
        public string CLIENTE_NUMERO_DOCUMENTO { get; set; }
        public string CLIENTE_NOMBRE { get; set; }
        public string ID_TIPO_COMPROBANTE_NOMBRE { get; set; }
        public string SERIE_COMPROBANTE { get; set; }
        public string NUMERO_COMPROBANTE { get; set; }
        public decimal? TOTAL_PAGADO { get; set; }
        public decimal? TOTAL_PAGO_PENDIENTE { get; set; }
        public decimal? TOTAL_VENTA { get; set; }
        public string SERIE_COMPROBANTE_MODIFICA { get; set; }
        public string NUMERO_COMPROBANTE_MODIFICA { get; set; }
        public string FECHA_COMPROBANTE_MODIFICA { get; set; }
        public string ESTADO_PAGO_NOMBRE { get; set; }
        public string ESTADO_NOMBRE { get; set; }
        public string NOMBRES_EMPLEADO { get; set; }
        public bool DADO_BAJA { get; set; }
    }

    public class venta_articulos_top
    {
        public string ID_SUCURSAL { get; set; }
        public int TOP { get; set; }
        public int ORDENAR { get; set; }
        public DateTime? FECHA_INICIO { get; set; }
        public DateTime? FECHA_FIN { get; set; }

    }

    public class flujo_caja_mensual
    {
        public decimal TOTAL_CONTADO { get; set; }
        public decimal TOTAL_AMOTIZADO { get; set; }
        public decimal TOTAL_CREDITOS { get; set; }
        public decimal TOTAL_CREDITO_PAGADO { get; set; }
        public decimal MONTO_SALIDA { get; set; }
        public IEnumerable<flujo_caja_mensual_egresos_detalle> EgresosDetalles { get; set; }

    }
    public class flujo_caja_mensual_egresos_detalle
    {
        public string OPERACION { get; set; }
        public decimal MONTO_SALIDA { get; set; }



    }
    public class articulo_movimiento_mensual
    {
        public string ID_EMPLEADO_SUCURSAL { get; set; }
        public string VENDEDOR { get; set; }
        public string ID_ARTICULO { get; set; }
        public string CODIGO { get; set; }
        public string ARTICULO_NOMBRE { get; set; }
        public string ID_CATEGORIA { get; set; }
        public string CATEGORIA_NOMBRE { get; set; }

        public int? STOCK_ACTUAL { get; set; }
        public int? CANTIDAD_VENDIDA { get; set; }
        public int? CANTIDAD_GRATUITA { get; set; }
        public decimal? MONTO_VENDIDO { get; set; }
        public decimal? MONTO_GRATUITO { get; set; }


    }
}
