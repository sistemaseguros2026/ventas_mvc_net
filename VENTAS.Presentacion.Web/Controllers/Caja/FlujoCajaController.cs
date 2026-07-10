using VENTAS.Dominio.Entidades;
using VENTAS.Dominio.EntidadesTransaccionales;
using VENTAS.Infraestructura.Helper;
using VENTAS.Servicio.Interfaces;
using System;
using System.Web.Http;
using System.Net.Http;
using System.Net;
using VENTAS.Presentacion.Web.Helper;
using VENTAS.Helper;
using System.Web;
using System.Collections.Generic;
using System.Net.Http.Headers;

namespace VENTAS.Presentacion.Web.Controllers
{
    [RoutePrefix("Caja/Flujo")]
    public class FlujoCajaController : ApiController
    {
        private readonly IFlujo_cajaService _flujo_cajaService;
        public FlujoCajaController(IFlujo_cajaService flujo_cajaService)
        {
            _flujo_cajaService = flujo_cajaService;
        }
        //[HttpGet]
        //[Route("Index")]
        //public HttpResponseMessage Index()
        //{
        //    var response = new HttpResponseMessage(HttpStatusCode.OK);
        //    var parsedView = HelperViewRender.RenderPartialView("~/Views/Caja/Flujo.cshtml");
        //    response.Content = new StringContent(parsedView, System.Text.Encoding.UTF8, "text/html");
        //    return response;
        //}

        [HttpPost]
        [Route("ListarPaginado")]
        public PaginadoResponse<flujo_caja_listar> ListarPaginado([FromBody]PaginadoRequest<flujo_caja_listar> request)
        {
            var response = new PaginadoResponse<flujo_caja_listar>();
            try
            {
                response = _flujo_cajaService.Flujo_cajaListarPaginado(request);

            }
            catch (Exception ex)
            {
                response.SetError();
                ex.WriteLogExeption();
            }


            return response;
        }

        [HttpPost]
        public ResultEntityResponse<flujo_caja> Dar([FromBody]flujo_caja request)
        {
            var response = new ResultEntityResponse<flujo_caja>();
            try
            {
                response = _flujo_cajaService.Flujo_cajaDar(request);

            }
            catch (Exception ex)
            {
                response.SetError();
                ex.WriteLogExeption();
            }


            return response;
        }

        [HttpPost]
        [Route("Insert")]
        public TransactionResponse Insert([FromBody]flujo_caja request)
        {
            var response = new TransactionResponse();
            try
            {
                var requestTransaction = new TransactionEntityRequest<flujo_caja>();
                requestTransaction.Data = request;
                requestTransaction.UsuarioId = HelperSession.UsuarioLogin.Usuario.ID_USUARIO;
                response = _flujo_cajaService.Flujo_cajaInsertar(requestTransaction);

            }
            catch (Exception ex)
            {
                response.SetError();
                ex.WriteLogExeption();
            }


            return response;
        }

        [HttpPost]
        [Route("Update")]
        public TransactionResponse Update([FromBody]flujo_caja request)
        {
            var response = new TransactionResponse();
            try
            {
                var requestTransaction = new TransactionEntityRequest<flujo_caja>();
                requestTransaction.Data = request;
                requestTransaction.UsuarioId = HelperSession.UsuarioLogin.Usuario.ID_USUARIO;
                response = _flujo_cajaService.Flujo_cajaActualizar(requestTransaction);

            }
            catch (Exception ex)
            {
                response.SetError();
                ex.WriteLogExeption();
            }


            return response;
        }

        [HttpPost]
        [Route("Delete")]
        public TransactionResponse Delete([FromBody]flujo_caja request)
        {
            var response = new TransactionResponse();
            try
            {
                var requestTransaction = new TransactionEntityRequest<flujo_caja>();
                requestTransaction.Data = request;
                requestTransaction.UsuarioId = HelperSession.UsuarioLogin.Usuario.ID_USUARIO;
                response = _flujo_cajaService.Flujo_cajaEliminar(requestTransaction);

            }
            catch (Exception ex)
            {
                response.SetError();
                ex.WriteLogExeption();
            }


            return response;
        }

        [HttpPost]
        [Route("DarFlujoDiarioTotal")]
        public ResultEntityResponse<flujo_caja_dar> DarFlujoDiarioTotal([FromBody]flujo_caja request)
        {
            var response = new ResultEntityResponse<flujo_caja_dar>();
            try
            {
                response = _flujo_cajaService.DarFlujoDiarioTotal(request);

            }
            catch (Exception ex)
            {
                response.SetError();
                ex.WriteLogExeption();
            }


            return response;
        }

        [HttpPost]
        [Route("Excel")]
        public HttpResponseMessage VentaManualImprimir([FromBody]flujo_caja_listar request)
        {
            try
            {
                var dsContado = _flujo_cajaService.VentasContado(request);
                var dsContadoEfectivo = _flujo_cajaService.VentasContadoEfectivo(request);
                var dsContadoOtros = _flujo_cajaService.VentasContadoOtros(request);
                var dsAmortizacion = _flujo_cajaService.Amortizaciones(request);
                var dsAmortizacionDepositos = _flujo_cajaService.AmortizacionesDepositos(request);
                var dsCredito = _flujo_cajaService.VentasCredito(request);
                var dsOtros = _flujo_cajaService.OtrasOperaciones(request);

                var reporte = new ReportManager { ReportPath = HttpContext.Current.Server.MapPath("~/Reportes/FlujoCaja/FlujoDiario.rdlc"), ReportFormat = "EXCEL" };

                //*****Data Source******//


                var ds = new Dictionary<string, object>();

                ds.Add("dsContado", dsContado.Data);
                ds.Add("dsContadoEfectivo", dsContadoEfectivo.Data);
                ds.Add("dsContadoOtros", dsContadoOtros.Data);
                ds.Add("dsAmortizacion", dsAmortizacion.Data);
                ds.Add("dsAmotizacionDepositos", dsAmortizacionDepositos.Data);
                ds.Add("dsCredito", dsCredito.Data);
                ds.Add("dsOtros", dsOtros.Data);

                //*****Parameters******//
                var param = new Dictionary<string, string>();
                param.Add("FECHA_CAJA", request.FECHA_CAJA.Value.ToString("dd/MM/yyyy"));

                var bytes = reporte.CargarByteFromReporteLocal(ds, param);
                //*************************************************************************

                HttpResponseMessage response = new HttpResponseMessage(HttpStatusCode.OK);
                response.Content = new ByteArrayContent(bytes);
                response.Content.Headers.ContentDisposition = new ContentDispositionHeaderValue("attachment");
                response.Content.Headers.ContentType = new MediaTypeHeaderValue("application/vnd.openxmlformats-officedocument.spreadsheetml.sheet");
                response.Content.Headers.ContentDisposition.FileName = string.Format("{0}-{1}.xls", "flujo_diario", request.FECHA_CAJA.Value.ToString("dd-MM-yyyy"));

                return response;


            }
            catch (Exception ex)
            {
                ex.WriteLogExeption();
                return new HttpResponseMessage(HttpStatusCode.BadRequest);
            }

        }

    }
}

