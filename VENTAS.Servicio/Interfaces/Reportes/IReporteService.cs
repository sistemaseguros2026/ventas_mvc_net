using System.Collections.Generic;
using VENTAS.Dominio.EntidadesTransaccionales;
using VENTAS.Dominio.Entidades;

namespace VENTAS.Servicio.Interfaces
{

    public interface IReporteService
    {
        //COMISION VENDEDOR
        ResultEntityResponse<IEnumerable<comision_vendedor>> ListarComisionVendedor(comision_vendedor entidad);
        ResultEntityResponse<IEnumerable<comision_vendedor>> ListarComisionVendedorDetalle(comision_vendedor entidad);

        //VENTAS POR RANGO DE FECHAS
        venta_rango_fecha ListarVentasPorRangoFechas(PaginadoRequest<venta_rango_fecha> entidad);
        byte[] ListarVentasPorRangoFechasByte(venta_rango_fecha entidad);

        //FLUJO CAJA MENSUAL
        flujo_caja_mensual ObtenerFlujosCajaMensual(venta_rango_fecha entidad);

        //ARTICULO MOVIMIENTO MENSUAL
        IEnumerable<articulo_movimiento_mensual> ObtenerArticuloMovimientoMensual(venta_rango_fecha entidad);
        byte[] ObtenerArticuloMovimientoMensualByte(venta_rango_fecha filter);

        IEnumerable<object> ObtenerVentaArticulosTop(venta_articulos_top filter);
        IEnumerable<object> ObtenerVentaArticulosTopDetalle(venta_articulos_top filter);

        //CREDITOS POR VENDEDOR
        PaginadoResponse<vendedor_creditos> ListarCreditosPorVendedor(PaginadoRequest<venta_rango_fecha> entidad);
        byte[] CreditosPorVendedorExcelByte(venta_rango_fecha filter);
    }
}

