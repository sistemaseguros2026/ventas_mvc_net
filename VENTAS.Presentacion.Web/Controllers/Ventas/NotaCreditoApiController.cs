using VENTAS.Dominio.Entidades;
using VENTAS.Dominio.EntidadesTransaccionales;
using VENTAS.Infraestructura.Helper;
using VENTAS.Servicio.Interfaces;
using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Web.Http;
using System.Web.UI;
using VENTAS.Helper;
using VENTAS.Presentacion.Web.Helper;
using System.Linq;
using System.Web;
using Microsoft.Reporting.WebForms;
using System.Threading.Tasks;

namespace VENTAS.Presentacion.Web.Controllers
{
    [RoutePrefix("Ventas/NotaCredito")]
    public class NotaCreditoController : ApiController
    {
        private readonly INota_creditoService _nota_creditoService;
        public NotaCreditoController(INota_creditoService nota_creditoService)
        {
            _nota_creditoService = nota_creditoService;
        }

       
        [HttpPost]
        [Route("ListarPaginado")]
        public PaginadoResponse<nota_credito_listar> ListarPaginado([FromBody]PaginadoRequest<nota_credito_filtro> request)
        {
            var response = new PaginadoResponse<nota_credito_listar>();
            try
            {
                response = _nota_creditoService.ListarPaginado(request);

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
        public ResultEntityResponse<venta_listar> ObtenerVenta([FromBody]nota_credito_filtro data)
        {
            var response = new ResultEntityResponse<venta_listar>();
            try
            {
                response = _nota_creditoService.ObtenerVenta(data);

            }
            catch (Exception ex)
            {
                response.SetError();
                ex.WriteLogExeption();
            }


            return response;
        }
        [HttpPost]
        [Route("ObtenerVentaDetalle")]
        public ResultEntityResponse<venta_listar> ObtenerVentaDetalle([FromBody]venta request)
        {
            var response = new ResultEntityResponse<venta_listar>();
            try
            {
                response = _nota_creditoService.ObtenerVentaDetalle(request);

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
        public TransactionResponse Insert([FromBody]nota_credito_registrar request)
        {
            var response = new TransactionResponse();
            try
            {
                var usuarioSesion = HelperSession.UsuarioLogin.Usuario;
                var requestTransaction = new TransactionEntityRequest<nota_credito_registrar>();
                requestTransaction.Data = request;
                requestTransaction.UsuarioId = usuarioSesion.ID_USUARIO;


                response = _nota_creditoService.NotaCreditoElectronicaInsert(requestTransaction);

            }
            catch (Exception ex)
            {
                response.SetError();
                ex.WriteLogExeption();
            }


            return response;
        }

        [HttpPost]
        [Route("InsertTemp")]
        public TransactionResponse InsertTemp([FromBody]nota_credito_registrar request)
        {
            var response = new TransactionResponse();
            try
            {
                var usuarioSesion = HelperSession.UsuarioLogin.Usuario;
                var requestTransaction = new TransactionEntityRequest<nota_credito_registrar>();
                requestTransaction.Data = request;
                requestTransaction.UsuarioId = usuarioSesion.ID_USUARIO;


                response = _nota_creditoService.NotaCreditoElectronicaInsertTemp(requestTransaction);

            }
            catch (Exception ex)
            {
                response.SetError();
                ex.WriteLogExeption();
            }


            return response;
        }

        [HttpPost]
        [Route("ImprimirComprobante")]
        public HttpResponseMessage ImprimirComprobante([FromBody]nota_credito request)
        {
            try
            {
                var data = _nota_creditoService.GetDatosImprimir(request.ID_NOTA_CREDITO);

                if (data.StateResult == false && data.Data.Cabecera.CodigoHash == null)
                {
                    var responseSunat = Request.CreateResponse<ResultResponse>(HttpStatusCode.OK, new ResultResponse() { Message = data.Message }, "application/json");
                    return responseSunat;
                }

                var reporte = new ReportManager { ReportPath = HttpContext.Current.Server.MapPath("~/Reportes/Comprobantes/NotaCredito.rdlc"), ReportFormat = "PDF" };

                //*****Data Source******//
                var listCabe = new List<boleta_nota_credito_cabecera>();//Esto necesisata ir como lista
                listCabe.Add(data.Data.Cabecera);

                var ds = new Dictionary<string, object>();

                ds.Add("dsCabecera", listCabe);
                ds.Add("dsDetalle", data.Data.Detalle);

                //*****Parameters******//
                var param = new Dictionary<string, string>();
                param.Add("TOTAL_VENTA_STRING", Funciones.ConvertNumericToGlosa(data.Data.Cabecera.TOTAL_VENTA.Value));
                param.Add("CodigoHash", data.Data.Cabecera.CodigoHash);
                param.Add("CodigoBarra", data.Data.Cabecera.CodigoBarra);

                var bytes = reporte.CargarByteFromReporteLocal(ds, param);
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

