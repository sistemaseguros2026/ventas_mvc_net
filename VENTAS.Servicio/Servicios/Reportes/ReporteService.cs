using System;
using System.Collections.Generic;
using System.IO;
using System.Transactions;
using VENTAS.Servicio.Interfaces;
using VENTAS.Infraestructura.Helper;
using VENTAS.Dominio.Entidades;
using VENTAS.Dominio.EntidadesTransaccionales;
using VENTAS.Dominio.Interfaces;
using System.Threading.Tasks;

namespace VENTAS.Servicio.Servicios
{
    public class ReporteService : IReporteService
    {

        private IReporteRepository _reporteRepository;
        public ReporteService(IReporteRepository reporteRepository)
        {
            _reporteRepository = reporteRepository;


        }
        #region COMISION VENDEDOR

        public ResultEntityResponse<IEnumerable<comision_vendedor>> ListarComisionVendedor(comision_vendedor entidad)
        {
            var response = new ResultEntityResponse<IEnumerable<comision_vendedor>>();
            try
            {
                response = _reporteRepository.ListarComisionVendedor(entidad);
            }
            catch (Exception ex)
            {
                response.SetError();
                ex.WriteLogExeption();
            }
            return response;
        }
        public ResultEntityResponse<IEnumerable<comision_vendedor>> ListarComisionVendedorDetalle(comision_vendedor entidad)
        {
            var response = new ResultEntityResponse<IEnumerable<comision_vendedor>>();
            try
            {
                response = _reporteRepository.ListarComisionVendedorDetalle(entidad);
            }
            catch (Exception ex)
            {
                response.SetError();
                ex.WriteLogExeption();
            }
            return response;
        }
        #endregion

        #region VENTA POR RANGO DE FECHAS
        public venta_rango_fecha ListarVentasPorRangoFechas(PaginadoRequest<venta_rango_fecha> entidad)
        {
            var response = new venta_rango_fecha();
            try
            {
                var cabecera = _reporteRepository.DarVentasPorRangoCabecera(entidad.Data);
                var detalle = _reporteRepository.ListarVentasPorRangoDetalle(entidad);
                Task.WhenAll(cabecera, detalle);
                response.cabecera = cabecera.Result;
                response.detallePaginado = detalle.Result;

                //response.cabecera = _reporteRepository.DarVentasPorRangoCabecera(entidad.Data).Result;
                //response.detallePaginado = _reporteRepository.ListarVentasPorRangoDetalle(entidad).Result;

            }
            catch (Exception ex)
            {
                ex.WriteLogExeption();
            }
            return response;
        }
        public byte[] ListarVentasPorRangoFechasByte(venta_rango_fecha entidad)
        {
            byte[] response = null;
            try
            {
                var cabecera = _reporteRepository.DarVentasPorRangoCabecera(entidad);
                var detalle = _reporteRepository.ListarVentasPorRangoDetalle(new PaginadoRequest<venta_rango_fecha>() { Data = entidad, PageNumber = 1, PageSize = 0 });
                Task.WhenAll(cabecera, detalle);
                //response.cabecera = cabecera.Result;
                //response.detallePaginado = detalle.Result;

                var pathFileTemplate = Configuracion.GetVentaRangoFechaTemplateExcel;
                using (StreamReader file = new StreamReader(pathFileTemplate))
                {
                    var excelByte = _reporteRepository.VentasPorRangoExcelByte(entidad, cabecera.Result, detalle.Result.Data.Data, file.BaseStream);
                    response = excelByte;
                }

            }
            catch (Exception ex)
            {
                ex.WriteLogExeption();
            }
            return response;
        }
        #endregion

        #region FLUJO DE CAJA MENSUAL
        public flujo_caja_mensual ObtenerFlujosCajaMensual(venta_rango_fecha entidad)
        {
            var response = new flujo_caja_mensual();
            try
            {
                response = _reporteRepository.ObtenerFlujosCajaMensual(entidad);

            }
            catch (Exception ex)
            {
                ex.WriteLogExeption();
            }
            return response;
        }
        #endregion

        #region ARTICULO MOVIMIENTO MENSUAL
        public IEnumerable<articulo_movimiento_mensual> ObtenerArticuloMovimientoMensual(venta_rango_fecha entidad)
        {
            IEnumerable<articulo_movimiento_mensual> response = new List<articulo_movimiento_mensual>();
            try
            {
                response = _reporteRepository.ObtenerArticuloMovimientoMensual(entidad);

            }
            catch (Exception ex)
            {
                ex.WriteLogExeption();
            }
            return response;
        }
        public byte[] ObtenerArticuloMovimientoMensualByte(venta_rango_fecha filter)
        {
            byte[] response = null;
            try
            {
                var detalle = _reporteRepository.ObtenerArticuloMovimientoMensual(filter);

                var pathFileTemplate = Configuracion.GetVentaArticulosVendedorTemplateExcel;
                using (StreamReader file = new StreamReader(pathFileTemplate))
                {
                    var excelByte = _reporteRepository.ObtenerArticuloMovimientoMensualByte(filter, detalle, file.BaseStream);
                    response = excelByte;
                }

            }
            catch (Exception ex)
            {
                ex.WriteLogExeption();
            }
            return response;
        }
        #endregion

        #region VENTAS ARTICULOS TOP
        public IEnumerable<object> ObtenerVentaArticulosTop(venta_articulos_top filter)
        {
            IEnumerable<object> response = new List<object>();
            try
            {
                response = _reporteRepository.ObtenerVentaArticulosTop(filter);

            }
            catch (Exception ex)
            {
                ex.WriteLogExeption();
            }
            return response;
        }
        public IEnumerable<object> ObtenerVentaArticulosTopDetalle(venta_articulos_top filter)
        {
            IEnumerable<object> response = new List<object>();
            try
            {
                response = _reporteRepository.ObtenerVentaArticulosTopDetalle(filter);

            }
            catch (Exception ex)
            {
                ex.WriteLogExeption();
            }
            return response;
        }
        #endregion

        #region CREDITOS POR VENDEDOR
        public PaginadoResponse<vendedor_creditos> ListarCreditosPorVendedor(PaginadoRequest<venta_rango_fecha> entidad)
        {
            var response = new PaginadoResponse<vendedor_creditos>() { StateResult = true };
            try
            {
                response = _reporteRepository.ListarCreditosPorVendedor(entidad);

            }
            catch (Exception ex)
            {
                response.SetError();
                ex.WriteLogExeption();

            }
            return response;
        }

        public byte[] CreditosPorVendedorExcelByte(venta_rango_fecha filter)
        {
            byte[] response = null;
            try
            {
                var detalle = _reporteRepository.ListarCreditosPorVendedor(new PaginadoRequest<venta_rango_fecha>() { Data = filter, PageNumber = 1, PageSize = 0 });

                var pathFileTemplate = Configuracion.GetVentaCreditosVendedorTemplateExcel;
                using (StreamReader file = new StreamReader(pathFileTemplate))
                {
                    var excelByte = _reporteRepository.CreditosPorVendedorExcelByte(filter, detalle.Data.Data, file.BaseStream);
                    response = excelByte;
                }

            }
            catch (Exception ex)
            {
                ex.WriteLogExeption();
            }
            return response;
        }
        #endregion
    }
}

