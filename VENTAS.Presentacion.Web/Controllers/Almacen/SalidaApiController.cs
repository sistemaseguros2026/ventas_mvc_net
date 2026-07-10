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
using VENTAS.Helper;
using VENTAS.Infraestructura.Helper;
using VENTAS.Presentacion.Web.Helper;
using VENTAS.Servicio.Interfaces;

namespace VENTAS.Presentacion.Web.Controllers
{
    [RoutePrefix("Almacen/Salida")]
    public class SalidaApiController : ApiController
    {
        private readonly ITrasladoService _trasladoService;
        public SalidaApiController(ITrasladoService trasladoService)
        {
            _trasladoService = trasladoService;
        }
        #region LISTAR
        [HttpPost]
        [Route("SalidaDar")]
        public ResultEntityResponse<traslado_listar> SalidaDar([FromBody]traslado data)
        {
            var response = new ResultEntityResponse<traslado_listar>();
            try
            {
                response = _trasladoService.SalidaDar(data);

            }
            catch (Exception ex)
            {
                response.SetError();
                ex.WriteLogExeption();
            }


            return response;
        }
        [HttpPost]
        [Route("SalidaListarPaginado")]
        public PaginadoResponse<traslado_listar> SalidaListarPaginado([FromBody]PaginadoRequest<traslado_filtro> filtro)
        {
            var response = new PaginadoResponse<traslado_listar>();
            try
            {
                response = _trasladoService.SalidaListarPaginado(filtro);

            }
            catch (Exception ex)
            {
                response.SetError();
                ex.WriteLogExeption();
            }


            return response;
        }

        [HttpPost]
        [Route("ValidaNumeroGuia")]
        public ResultEntityResponse<bool> ValidaNumeroGuia([FromBody]traslado data)
        {
            var response = new ResultEntityResponse<bool>();
            try
            {
                response = _trasladoService.SalidaValidaNumeroGuia(data);

            }
            catch (Exception ex)
            {
                response.SetError();
                ex.WriteLogExeption();
            }


            return response;
        }

        [HttpPost]
        [Route("ValidaNumeroVenta")]
        public ResultEntityResponse<venta_listar> ValidaNumeroVenta([FromBody]traslado data)
        {
            var response = new ResultEntityResponse<venta_listar>();
            try
            {
                response = _trasladoService.SalidaValidaNumeroVenta(data);

            }
            catch (Exception ex)
            {
                response.SetError();
                ex.WriteLogExeption();
            }


            return response;
        }
        #endregion

        #region INSERT/UPDATE/DELETE
        [HttpPost]
        [Route("Insert")]
        public TransactionResponse Insert([FromBody]traslado_registrar request)
        {
            var response = new TransactionResponse();
            try
            {
                var usuarioSesion = HelperSession.UsuarioLogin.Usuario;
                var requestTransaction = new TransactionEntityRequest<traslado_registrar>();
                requestTransaction.Data = request;
                requestTransaction.UsuarioId = usuarioSesion.ID_USUARIO;

                response = _trasladoService.TrasladoInsert(requestTransaction);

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
        public TransactionResponse Update([FromBody]traslado_registrar request)
        {
            var response = new TransactionResponse();
            try
            {
                var usuarioSesion = HelperSession.UsuarioLogin.Usuario;
                var requestTransaction = new TransactionEntityRequest<traslado_registrar>();
                requestTransaction.Data = request;
                requestTransaction.UsuarioId = usuarioSesion.ID_USUARIO;

                response = _trasladoService.TrasladoUpdate(requestTransaction);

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
        public TransactionResponse Delete([FromBody]traslado_registrar request)
        {
            var response = new TransactionResponse();
            try
            {
                var usuarioSesion = HelperSession.UsuarioLogin.Usuario;
                var requestTransaction = new TransactionEntityRequest<traslado_registrar>();
                requestTransaction.Data = request;
                requestTransaction.UsuarioId = usuarioSesion.ID_USUARIO;

                response = _trasladoService.TrasladoDelete(requestTransaction);

            }
            catch (Exception ex)
            {
                response.SetError();
                ex.WriteLogExeption();
            }


            return response;
        }
        [HttpPost]
        [Route("Entrega")]
        public TransactionResponse Entrega([FromBody]traslado_registrar request)
        {
            var response = new TransactionResponse();
            try
            {
                var usuarioSesion = HelperSession.UsuarioLogin.Usuario;
                var requestTransaction = new TransactionEntityRequest<traslado_registrar>();
                requestTransaction.Data = request;
                requestTransaction.UsuarioId = usuarioSesion.ID_USUARIO;

                response = _trasladoService.TrasladoEntrega(requestTransaction);

            }
            catch (Exception ex)
            {
                response.SetError();
                ex.WriteLogExeption();
            }


            return response;
        }
        #endregion

        [HttpPost]
        [Route("GuiaRemisionImprimir")]
        public HttpResponseMessage GuiaRemisionImprimir([FromBody]traslado request)
        {
            try
            {
                var data = _trasladoService.GetDatosGuiaRemision(request);

               

                var reporte = new ReportManager { ReportPath = HttpContext.Current.Server.MapPath("~/Reportes/Traslado/GuiaRemision.rdlc"), ReportFormat = "PDF" };

                //*****Data Source******//
                var listCabe = new List<guia_remision_cabecera>();//Esto necesisata ir como lista
                listCabe.Add(data.Data.Cabecera);

                var ds = new Dictionary<string, object>();

                ds.Add("dsCabecera", listCabe);
                ds.Add("dsDetalle", data.Data.Detalle);

                //*****Parameters******//
                //var param = new Dictionary<string, string>();
                //param.Add("TOTAL_VENTA_STRING", Funciones.ConvertNumericToGlosa(data.Data.Cabecera.TOTAL_VENTA.Value));
                //param.Add("CodigoHash", data.Data.Cabecera.CodigoHash);
                //param.Add("CodigoBarra", data.Data.Cabecera.CodigoBarra);

                var bytes = reporte.CargarByteFromReporteLocal(ds);
                //*************************************************************************

                HttpResponseMessage response = new HttpResponseMessage(HttpStatusCode.OK);
                response.Content = new ByteArrayContent(bytes);
                response.Content.Headers.ContentDisposition = new ContentDispositionHeaderValue("attachment");
                response.Content.Headers.ContentType = new MediaTypeHeaderValue("application/pdf");
                response.Content.Headers.ContentDisposition.FileName = string.Format("{0}-{1}.pdf", data.Data.Cabecera.SERIE_COMPROBANTE, data.Data.Cabecera.NUMERO_COMPROBANTE);

                return response;


            }
            catch (Exception ex)
            {
                ex.WriteLogExeption();
                return new HttpResponseMessage(HttpStatusCode.OK);


            }

        }
    }
}
