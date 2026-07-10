using VENTAS.Dominio.Entidades;
using VENTAS.Dominio.EntidadesTransaccionales;
using VENTAS.Infraestructura.Helper;
using VENTAS.Servicio.Interfaces;
using System;
using System.Web.Http;
using System.Net.Http;
using System.Net;
using System.Linq;
using System.Collections.Generic;
using VENTAS.Presentacion.Web.Helper;
using static VENTAS.Infraestructura.Helper.Funciones;
using System.Net.Http.Headers;

namespace VENTAS.Presentacion.Web.Controllers
{
    [RoutePrefix("Ventas/Credito")]
    public class CreditoController : ApiController
    {
        private readonly ICreditoService _creditoService;
        public CreditoController(ICreditoService creditoService)
        {
            _creditoService = creditoService;
        }
        [HttpGet]
        [Route("Credito")]
        public HttpResponseMessage Index()
        {
            var response = new HttpResponseMessage(HttpStatusCode.OK);
            var parsedView = HelperViewRender.RenderPartialView("~/Views/Ventas/Venta/Credito.cshtml");
            response.Content = new StringContent(parsedView, System.Text.Encoding.UTF8, "text/html");
            return response;
        }
        
        [HttpPost]
        [Route("ListarPaginado")]
        public PaginadoResponse<venta_listar> ListarPaginado([FromBody]PaginadoRequest<venta_listar> request)
        {
            var response = new PaginadoResponse<venta_listar>();
            try
            {
                response = _creditoService.CreditoListarPaginado(request);

            }
            catch (Exception ex)
            {
                response.SetError();
                ex.WriteLogExeption();
            }


            return response;
        }
        [HttpPost]
        [Route("Pagar")]
        public TransactionResponse Pagar([FromBody]venta_registrar request)
        {
            var response = new TransactionResponse();
            try
            {

                var requestTransaction = new TransactionEntityRequest<venta_registrar>();
                requestTransaction.Data = request;
                requestTransaction.UsuarioId = HelperSession.UsuarioLogin.Usuario.ID_USUARIO;
                response = _creditoService.CreditoPagar(requestTransaction);

            }
            catch (Exception ex)
            {
                response.SetError();
                ex.WriteLogExeption();
            }


            return response;
        }
        [HttpPost]
        [Route("ActualizarPago")]
        public TransactionResponse ActualizarPago([FromBody]venta_registrar request)
        {
            var response = new TransactionResponse();
            try
            {

                var requestTransaction = new TransactionEntityRequest<venta_registrar>();
                requestTransaction.Data = request;
                requestTransaction.UsuarioId = HelperSession.UsuarioLogin.Usuario.ID_USUARIO;
                response = _creditoService.CreditoPagoActualizar(requestTransaction);

            }
            catch (Exception ex)
            {
                response.SetError();
                ex.WriteLogExeption();
            }


            return response;
        }

        [HttpPost]
        [Route("EliminarPago")]
        public TransactionResponse EliminarPago([FromBody]venta_registrar request)
        {
            var response = new TransactionResponse();
            try
            {

                var requestTransaction = new TransactionEntityRequest<venta_registrar>();
                requestTransaction.Data = request;
                requestTransaction.UsuarioId = HelperSession.UsuarioLogin.Usuario.ID_USUARIO;
                response = _creditoService.CreditoPagoEliminar(requestTransaction);

            }
            catch (Exception ex)
            {
                response.SetError();
                ex.WriteLogExeption();
            }


            return response;
        }
        [HttpPost]
        [Route("ListarPagos")]
        public ResultEntityResponse<IEnumerable<venta_forma_pago>> ListarPagos([FromBody]venta request)
        {
            var response = new ResultEntityResponse<IEnumerable<venta_forma_pago>>();
            try
            {
                response = _creditoService.ListarPagos(request);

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
        public HttpResponseMessage Excel([FromBody]venta_listar request)
        {
            try
            {
                var lista = _creditoService.CreditoListarPaginado(new PaginadoRequest<venta_listar>()
                {
                    Data = request,
                    PageNumber = 1,
                    PageSize = 0
                });

                if (lista.Data.Data.Any())
                {
                    var templateColumns = new List<TemplateColumnsExport>();
                    templateColumns.Add(new TemplateColumnsExport { Field = "CLIENTE_NOMBRE", Name = "CLIENTE", Width = 200 });
                    templateColumns.Add(new TemplateColumnsExport { Field = "ID_TIPO_COMPROBANTE_NOMBRE", Name = "COMPROBANTE", Width = 100 });
                    templateColumns.Add(new TemplateColumnsExport { Field = "SERIE_COMPROBANTE", Name = "SERIE", Width = 50 });
                    templateColumns.Add(new TemplateColumnsExport { Field = "NUMERO_COMPROBANTE", Name = "N° COMPROBANTE", Width = 100 });
                    templateColumns.Add(new TemplateColumnsExport { Field = "FECHA_VENTA", Name = "FECHA_VENTA", Width = 80, Format = "dd/MM/YYY" });
                    templateColumns.Add(new TemplateColumnsExport { Field = "TOTAL_VENTA", Name = "TOTAL VENTA", Width = 100, Format = "###,###,##0.00" });

                    templateColumns.Add(new TemplateColumnsExport { Field = "DIAS_CREDITO", Name = "NRO. DIAS CREDITO", Width = 100 });
                    templateColumns.Add(new TemplateColumnsExport { Field = "FECHA_PLAZO_CREDITO", Name = "FECHA DE VENCIMIENTO", Width = 100, Format = "dd/MM/YYY" });
                    templateColumns.Add(new TemplateColumnsExport { Field = "DIAS_FUERA_CREDITO", Name = "DIAS TRANSCURRIDOS", Width = 100 });

                    templateColumns.Add(new TemplateColumnsExport { Field = "TOTAL_PAGADO", Name = "TOTAL PAGADO", Width = 100, Format = "###,###,##0.00" });
                    templateColumns.Add(new TemplateColumnsExport { Field = "TOTAL_PAGO_PENDIENTE", Name = "MONTO PENDIENTE", Width = 100, Format = "###,###,##0.00" });



                    var bytes = Funciones.GetExcelFromObject<venta_listar>("LISTADO DE VENTAS A CREDITO", "CREDITOS", "", lista.Data.Data, templateColumns);

                    HttpResponseMessage response = new HttpResponseMessage(HttpStatusCode.OK);
                    response.Content = new ByteArrayContent(bytes);
                    response.Content.Headers.ContentDisposition = new ContentDispositionHeaderValue("attachment");
                    response.Content.Headers.ContentType = new MediaTypeHeaderValue("application/vnd.openxmlformats-officedocument.spreadsheetml.sheet");
                    response.Content.Headers.ContentDisposition.FileName = "CreditosPorPagar.xlsx";

                    return response;
                }
                else
                {
                    return new HttpResponseMessage(HttpStatusCode.NoContent);
                }

            }
            catch (Exception ex)
            {
                ex.WriteLogExeption();
                return new HttpResponseMessage(HttpStatusCode.BadRequest);
            }

        }


    }
}

