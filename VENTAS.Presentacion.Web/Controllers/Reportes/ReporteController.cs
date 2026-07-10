using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Web;
using System.Web.Http;
using VENTAS.Dominio.Entidades;
using VENTAS.Dominio.EntidadesTransaccionales;
using VENTAS.Dominio.Enumerados;
using VENTAS.Helper;
using VENTAS.Infraestructura.Helper;
using VENTAS.Presentacion.Web.Helper;
using VENTAS.Servicio.Interfaces;

namespace VENTAS.Presentacion.Web.Controllers
{
    [RoutePrefix("Reportes/Reporte")]
    public class ReporteController : ApiController
    {
        private readonly IReporteService _reporteService;
        private readonly ICreditoService _creditoService;

        public ReporteController(IReporteService reporteService, ICreditoService creditoService)
        {
            _reporteService = reporteService;
            _creditoService = creditoService;
        }
        #region COMISION VENDEDOR
        //[HttpGet]
        //[Route("ComisionVendedor")]
        //public HttpResponseMessage ComisionVendedor()
        //{
        //    var response = new HttpResponseMessage(HttpStatusCode.OK);
        //    var parsedView = HelperViewRender.RenderPartialView("~/Views/Reporte/ComisionVendedor.cshtml");
        //    response.Content = new StringContent(parsedView, System.Text.Encoding.UTF8, "text/html");
        //    return response;
        //}

        [HttpPost]
        [Route("ListarComisionVendedor")]
        public ResultEntityResponse<IEnumerable<comision_vendedor>> ListarComisionVendedor([FromBody]comision_vendedor request)
        {
            var response = new ResultEntityResponse<IEnumerable<comision_vendedor>>();
            try
            {
                var usuario = HelperSession.UsuarioLogin;
                if (usuario.Usuario.ID_ROL == Rol.VENDEDOR)
                    request.ID_EMPLEADO_SUCURSAL = usuario.Usuario.ID_EMPLEADO_SUCURSAL;

                response = _reporteService.ListarComisionVendedor(request);

            }
            catch (Exception ex)
            {
                response.SetError();
                ex.WriteLogExeption();
            }


            return response;
        }
        [HttpPost]
        [Route("ListarComisionVendedorDetalle")]
        public HttpResponseMessage ListarComisionVendedorDetalle([FromBody]comision_vendedor request)
        {
            try
            {
                var usuario = HelperSession.UsuarioLogin;
                if (usuario.Usuario.ID_ROL == Rol.VENDEDOR)
                    request.ID_EMPLEADO_SUCURSAL = usuario.Usuario.ID_EMPLEADO_SUCURSAL;

                var dsDetalle = _reporteService.ListarComisionVendedorDetalle(request);


                var reporte = new ReportManager { ReportPath = HttpContext.Current.Server.MapPath("~/Reportes/Comision/ComisionVendedor.rdlc"), ReportFormat = "EXCEL" };

                //*****Data Source******//
                var ds = new Dictionary<string, object>();
                ds.Add("dsDetalle", dsDetalle.Data);

                //*****Parameters******//
                var param = new Dictionary<string, string>();
                param.Add("FECHA_INICIO", request.FECHA_INICIO.Value.ToString("dd/MM/yyyy"));
                param.Add("FECHA_FIN", request.FECHA_FIN.Value.ToString("dd/MM/yyyy"));

                var bytes = reporte.CargarByteFromReporteLocal(ds, param);
                //*************************************************************************

                HttpResponseMessage response = new HttpResponseMessage(HttpStatusCode.OK);
                response.Content = new ByteArrayContent(bytes);
                response.Content.Headers.ContentDisposition = new ContentDispositionHeaderValue("attachment");
                response.Content.Headers.ContentType = new MediaTypeHeaderValue("application/vnd.openxmlformats-officedocument.spreadsheetml.sheet");
                response.Content.Headers.ContentDisposition.FileName = string.Format("{0}-{1}.xls", "reporte_comision_ventas", DateTime.Now.ToString("dd-MM-yyyy"));

                return response;


            }
            catch (Exception ex)
            {
                ex.WriteLogExeption();
                return new HttpResponseMessage(HttpStatusCode.BadRequest);
            }

        }
        #endregion

        #region CREDITOS POR COBRAR
        //[HttpGet]
        //[Route("CreditosPorCobrar")]
        //public HttpResponseMessage CreditosPorCobrar()
        //{
        //    var response = new HttpResponseMessage(HttpStatusCode.OK);
        //    var parsedView = HelperViewRender.RenderPartialView("~/Views/Reporte/CreditosPorCobrar.cshtml");
        //    response.Content = new StringContent(parsedView, System.Text.Encoding.UTF8, "text/html");
        //    return response;
        //}

        [HttpPost]
        [Route("ListarCreditosPorCobrar")]
        public ResultEntityResponse<IEnumerable<venta_listar>> ListarCreditosPorCobrar([FromBody]venta_listar request)
        {
            var response = new ResultEntityResponse<IEnumerable<venta_listar>>();
            try
            {
                response = _creditoService.ListarCreditosPorCobrar(request);

            }
            catch (Exception ex)
            {
                response.SetError();
                ex.WriteLogExeption();
            }


            return response;
        }
        [HttpPost]
        [Route("ListarCreditosPorCobrarDetalle")]
        public HttpResponseMessage ListarCreditosPorCobrarDetalle([FromBody]venta_listar request)
        {
            try
            {
                var dsDetalle = _creditoService.ListarCreditosPorCobrarDetalle(request);


                var reporte = new ReportManager { ReportPath = HttpContext.Current.Server.MapPath("~/Reportes/Ventas/CreditosPorCobrar.rdlc"), ReportFormat = "EXCEL" };

                //*****Data Source******//
                var ds = new Dictionary<string, object>();
                ds.Add("dsDetalle", dsDetalle.Data);

                var bytes = reporte.CargarByteFromReporteLocal(ds);
                //*************************************************************************

                HttpResponseMessage response = new HttpResponseMessage(HttpStatusCode.OK);
                response.Content = new ByteArrayContent(bytes);
                response.Content.Headers.ContentDisposition = new ContentDispositionHeaderValue("attachment");
                response.Content.Headers.ContentType = new MediaTypeHeaderValue("application/vnd.openxmlformats-officedocument.spreadsheetml.sheet");
                response.Content.Headers.ContentDisposition.FileName = string.Format("{0}-{1}.xls", "reporte_creditos_por_cobrar", DateTime.Now.ToString("dd-MM-yyyy"));

                return response;


            }
            catch (Exception ex)
            {
                ex.WriteLogExeption();
                return new HttpResponseMessage(HttpStatusCode.BadRequest);
            }

        }
        #endregion

        #region DETALLE DE VENTAS POR FECHA
        //[HttpGet]
        //[Route("VentasRangoFecha")]
        //public HttpResponseMessage VentasRangoFecha()
        //{
        //    var response = new HttpResponseMessage(HttpStatusCode.OK);
        //    var parsedView = HelperViewRender.RenderPartialView("~/Views/Reporte/VentasRangoFecha.cshtml");
        //    response.Content = new StringContent(parsedView, System.Text.Encoding.UTF8, "text/html");
        //    return response;
        //}
        [HttpPost]
        [Route("ListarVentasPorRangoFechas")]
        public ResultEntityResponse<venta_rango_fecha> ListarVentasPorRangoFechas([FromBody]PaginadoRequest<venta_rango_fecha> request)
        {
            var response = new ResultEntityResponse<venta_rango_fecha>();
            try
            {
                response.Data = _reporteService.ListarVentasPorRangoFechas(request);

            }
            catch (Exception ex)
            {
                response.SetError();
                ex.WriteLogExeption();
            }


            return response;
        }
        [HttpPost]
        [Route("ListarVentasPorRangoFechasDescargar")]
        public HttpResponseMessage ListarVentasPorRangoFechasDescargar([FromBody]venta_rango_fecha request)
        {
            try
            {

                //var data = _reporteService.ListarVentasPorRangoFechas(new PaginadoRequest<venta_rango_fecha>(){Data=request,PageNumber=1,PageSize=10000000}); 


                //var reporte = new ReportManager { ReportPath = HttpContext.Current.Server.MapPath("~/Reportes/Ventas/VentasPorRangoFechas.rdlc"), ReportFormat = "EXCEL" };

                ////*****Data Source******//
                //var listCabe = new List<venta_rango_fecha_cabecera>();//Esto necesisata ir como lista
                //listCabe.Add(data.cabecera);

                //var ds = new Dictionary<string, object>();

                //ds.Add("dsCabecera", listCabe);
                //ds.Add("dsDetalle", data.detallePaginado.Data.Data);

                ////*****Parameters******//

                //var param = new Dictionary<string, string>();
                //param.Add("Sucursal", request.ID_SUCURSAL_NOMBRE);
                //param.Add("FechaInicio", request.FECHA_INICIO.Value.ToString("dd/MM/yyyy"));
                //param.Add("FechaFin", request.FECHA_FIN.Value.ToString("dd/MM/yyyy"));

                //var bytes = reporte.CargarByteFromReporteLocal(ds, param);
                ////*************************************************************************

                //HttpResponseMessage response = new HttpResponseMessage(HttpStatusCode.OK);
                //response.Content = new ByteArrayContent(bytes);
                //response.Content.Headers.ContentDisposition = new ContentDispositionHeaderValue("attachment");
                //response.Content.Headers.ContentType = new MediaTypeHeaderValue("application/vnd.openxmlformats-officedocument.spreadsheetml.sheet");
                //response.Content.Headers.ContentDisposition.FileName = string.Format("{0}-{1}.xls", "reporte_ventas", DateTime.Now.ToString("dd-MM-yyyy"));

                //return response;

                var data = _reporteService.ListarVentasPorRangoFechasByte(request);
                HttpResponseMessage response = new HttpResponseMessage(HttpStatusCode.OK);
                response.Content = new ByteArrayContent(data);
                response.Content.Headers.ContentDisposition = new ContentDispositionHeaderValue("attachment");
                response.Content.Headers.ContentType = new MediaTypeHeaderValue("application/vnd.openxmlformats-officedocument.spreadsheetml.sheet");
                response.Content.Headers.ContentDisposition.FileName = $"ResporteVentasPorRangoFechas-{DateTime.Now.ToString("mmss")}.xlsx";

                return response;

            }
            catch (Exception ex)
            {
                ex.WriteLogExeption();
                return new HttpResponseMessage(HttpStatusCode.BadRequest);
            }

        }
        #endregion

        #region FLUJO CAJA MENSUAL
        //[HttpGet]
        //[Route("FlujosCajaMensual")]
        //public HttpResponseMessage FlujosCajaMensual()
        //{
        //    var response = new HttpResponseMessage(HttpStatusCode.OK);
        //    var parsedView = HelperViewRender.RenderPartialView("~/Views/Reporte/FlujoCajaMensual.cshtml");
        //    response.Content = new StringContent(parsedView, System.Text.Encoding.UTF8, "text/html");
        //    return response;
        //}
        [HttpPost]
        [Route("ObtenerFlujosCajaMensual")]
        public ResultEntityResponse<flujo_caja_mensual> ObtenerFlujosCajaMensual([FromBody]venta_rango_fecha request)
        {
            var response = new ResultEntityResponse<flujo_caja_mensual>();
            try
            {
                response.Data = _reporteService.ObtenerFlujosCajaMensual(request);

            }
            catch (Exception ex)
            {
                response.SetError();
                ex.WriteLogExeption();
            }


            return response;
        }
        [HttpPost]
        [Route("ObtenerFlujosCajaMensualDescargar")]
        public HttpResponseMessage ObtenerFlujosCajaMensualDescargar([FromBody]venta_rango_fecha request)
        {
            try
            {

                var data = _reporteService.ObtenerFlujosCajaMensual(request);


                var reporte = new ReportManager { ReportPath = HttpContext.Current.Server.MapPath("~/Reportes/FlujoCaja/FlujoCajaMensual.rdlc"), ReportFormat = "EXCEL" };

                //*****Data Source******//
                var dsDetalle = new List<flujo_caja_mensual>();//Esto necesisata ir como lista
                dsDetalle.Add(data);

                var ds = new Dictionary<string, object>();

                //ds.Add("dsCabecera", listCabe);
                ds.Add("dsDetalle", dsDetalle);
                ds.Add("dsEgresoDetalle", data.EgresosDetalles);

                //*****Parameters******//

                var param = new Dictionary<string, string>();
                param.Add("Sucursal", request.ID_SUCURSAL_NOMBRE);
                param.Add("FechaInicio", request.FECHA_INICIO.Value.ToString("dd/MM/yyyy"));
                param.Add("FechaFin", request.FECHA_FIN.Value.ToString("dd/MM/yyyy"));

                var bytes = reporte.CargarByteFromReporteLocal(ds, param);
                //*************************************************************************

                HttpResponseMessage response = new HttpResponseMessage(HttpStatusCode.OK);
                response.Content = new ByteArrayContent(bytes);
                response.Content.Headers.ContentDisposition = new ContentDispositionHeaderValue("attachment");
                response.Content.Headers.ContentType = new MediaTypeHeaderValue("application/vnd.openxmlformats-officedocument.spreadsheetml.sheet");
                response.Content.Headers.ContentDisposition.FileName = string.Format("{0}-{1}.xls", "flujo_caja_mensual", DateTime.Now.ToString("dd-MM-yyyy"));

                return response;


            }
            catch (Exception ex)
            {
                ex.WriteLogExeption();
                return new HttpResponseMessage(HttpStatusCode.BadRequest);
            }

        }
        #endregion

        #region ARTICULO MOVIMIENTO MENSUAL
        //[HttpGet]
        //[Route("ArticuloMovimientoMensual")]
        //public HttpResponseMessage ArticuloMovimientoMensual()
        //{
        //    var response = new HttpResponseMessage(HttpStatusCode.OK);
        //    var parsedView = HelperViewRender.RenderPartialView("~/Views/Reporte/ArticuloMovimientoMensual.cshtml");
        //    response.Content = new StringContent(parsedView, System.Text.Encoding.UTF8, "text/html");
        //    return response;
        //}
        [HttpPost]
        [Route("ObtenerArticuloMovimientoMensual")]
        public ResultEntityResponse<IEnumerable<articulo_movimiento_mensual>> ObtenerArticuloMovimientoMensual([FromBody]venta_rango_fecha request)
        {
            var response = new ResultEntityResponse<IEnumerable<articulo_movimiento_mensual>>();
            try
            {
                response.Data = _reporteService.ObtenerArticuloMovimientoMensual(request);

            }
            catch (Exception ex)
            {
                response.SetError();
                ex.WriteLogExeption();
            }


            return response;
        }
        [HttpPost]
        [Route("ObtenerArticuloMovimientoMensualDescargar")]
        public HttpResponseMessage ObtenerArticuloMovimientoMensualDescargar([FromBody]venta_rango_fecha request)
        {
            try
            {

                //var data = _reporteService.ObtenerArticuloMovimientoMensual(request);


                //var reporte = new ReportManager { ReportPath = HttpContext.Current.Server.MapPath("~/Reportes/Articulo/ArticuloMovimientoMensual.rdlc"), ReportFormat = "EXCEL" };

                ////*****Data Source******//
                //var ds = new Dictionary<string, object>();

                ////ds.Add("dsCabecera", listCabe);
                //ds.Add("dsDetalle", data);


                ////*****Parameters******//

                //var param = new Dictionary<string, string>();
                //param.Add("Sucursal", request.ID_SUCURSAL_NOMBRE);
                //param.Add("FechaInicio", request.FECHA_INICIO.Value.ToString("dd/MM/yyyy"));
                //param.Add("FechaFin", request.FECHA_FIN.Value.ToString("dd/MM/yyyy"));

                //var bytes = reporte.CargarByteFromReporteLocal(ds, param);
                ////*************************************************************************

                //HttpResponseMessage response = new HttpResponseMessage(HttpStatusCode.OK);
                //response.Content = new ByteArrayContent(bytes);
                //response.Content.Headers.ContentDisposition = new ContentDispositionHeaderValue("attachment");
                //response.Content.Headers.ContentType = new MediaTypeHeaderValue("application/vnd.openxmlformats-officedocument.spreadsheetml.sheet");
                //response.Content.Headers.ContentDisposition.FileName = string.Format("{0}-{1}.xls", "movimiento_mensual_articulos", DateTime.Now.ToString("dd-MM-yyyy"));

                //return response;

                var data = _reporteService.ObtenerArticuloMovimientoMensualByte(request);
                HttpResponseMessage response = new HttpResponseMessage(HttpStatusCode.OK);
                response.Content = new ByteArrayContent(data);
                response.Content.Headers.ContentDisposition = new ContentDispositionHeaderValue("attachment");
                response.Content.Headers.ContentType = new MediaTypeHeaderValue("application/vnd.openxmlformats-officedocument.spreadsheetml.sheet");
                response.Content.Headers.ContentDisposition.FileName = $"VentasArticuloPorVendedor-{DateTime.Now.ToString("mmss")}.xlsx";

                return response;

            }
            catch (Exception ex)
            {
                ex.WriteLogExeption();
                return new HttpResponseMessage(HttpStatusCode.BadRequest);
            }

        }
        #endregion

        #region ARTICULO MOVIMIENTO MENSUAL

        [HttpPost]
        [Route("ObtenerVentaArticulosTop")]
        public ResultEntityResponse<object> ObtenerVentaArticulosTop([FromBody]venta_articulos_top filter)
        {
            var response = new ResultEntityResponse<object>();
            try
            {
                response.Data = _reporteService.ObtenerVentaArticulosTop(filter);

            }
            catch (Exception ex)
            {
                response.SetError();
                ex.WriteLogExeption();
            }


            return response;
        }
        [HttpPost]
        [Route("ObtenerVentaArticulosTopDetalle")]
        public ResultEntityResponse<object> ObtenerVentaArticulosTopDetalle([FromBody]venta_articulos_top filter)
        {
            var response = new ResultEntityResponse<object>();
            try
            {
                response.Data = _reporteService.ObtenerVentaArticulosTopDetalle(filter);

            }
            catch (Exception ex)
            {
                response.SetError();
                ex.WriteLogExeption();
            }


            return response;
        }

        #endregion

        #region CREDITOS POR VENDEDOR
        [HttpPost]
        [Route("ListarCreditosPorVendedor")]
        public PaginadoResponse<vendedor_creditos> ListarCreditosPorVendedor([FromBody]PaginadoRequest<venta_rango_fecha> request)
        {
            var response = new PaginadoResponse<vendedor_creditos>();
            try
            {
                response = _reporteService.ListarCreditosPorVendedor(request);

            }
            catch (Exception ex)
            {
                response.SetError();
                ex.WriteLogExeption();
            }


            return response;
        }
        [HttpPost]
        [Route("ListarCreditosPorVendedorDescargar")]
        public HttpResponseMessage ListarCreditosPorVendedorDescargar([FromBody]venta_rango_fecha request)
        {
            try
            {

                var data = _reporteService.CreditosPorVendedorExcelByte(request);
                HttpResponseMessage response = new HttpResponseMessage(HttpStatusCode.OK);
                response.Content = new ByteArrayContent(data);
                response.Content.Headers.ContentDisposition = new ContentDispositionHeaderValue("attachment");
                response.Content.Headers.ContentType = new MediaTypeHeaderValue("application/vnd.openxmlformats-officedocument.spreadsheetml.sheet");
                response.Content.Headers.ContentDisposition.FileName = $"ResporteCreditosVendedor-{DateTime.Now.ToString("mmss")}.xlsx";

                return response;

            }
            catch (Exception ex)
            {
                ex.WriteLogExeption();
                return new HttpResponseMessage(HttpStatusCode.BadRequest);
            }

        }
        #endregion
    }
}
