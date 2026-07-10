using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;
using VENTAS.Dominio.Entidades;
using VENTAS.Dominio.EntidadesTransaccionales;

namespace VENTAS.Dominio.Interfaces
{
    public interface IReporteRepository
    {
        //COMISION VENDEDOR
        ResultEntityResponse<IEnumerable<comision_vendedor>> ListarComisionVendedor(comision_vendedor entidad);
        ResultEntityResponse<IEnumerable<comision_vendedor>> ListarComisionVendedorDetalle(comision_vendedor entidad);

        //VENTAS POR RANGO DE FECHAS
        Task<venta_rango_fecha_cabecera> DarVentasPorRangoCabecera(venta_rango_fecha entidad);
        Task<PaginadoResponse<venta_rango_fecha_detalle>> ListarVentasPorRangoDetalle(PaginadoRequest<venta_rango_fecha> entidad);
        byte[] VentasPorRangoExcelByte(venta_rango_fecha datosGenerales, venta_rango_fecha_cabecera cabecera, IEnumerable<venta_rango_fecha_detalle> detalle, Stream sfile);

        flujo_caja_mensual ObtenerFlujosCajaMensual(venta_rango_fecha entidad);

        IEnumerable<articulo_movimiento_mensual> ObtenerArticuloMovimientoMensual(venta_rango_fecha entidad);

        byte[] ObtenerArticuloMovimientoMensualByte(venta_rango_fecha datosGenerales,IEnumerable<articulo_movimiento_mensual> detalle, Stream sfile);

        IEnumerable<object> ObtenerVentaArticulosTop(venta_articulos_top filter);
        IEnumerable<object> ObtenerVentaArticulosTopDetalle(venta_articulos_top filter);

        //CREDITOS POR VENDEDOR
        PaginadoResponse<vendedor_creditos> ListarCreditosPorVendedor(PaginadoRequest<venta_rango_fecha> entidad);
        byte[] CreditosPorVendedorExcelByte(venta_rango_fecha datosGenerales, IEnumerable<vendedor_creditos> detalle, Stream sfile);
    }
}
