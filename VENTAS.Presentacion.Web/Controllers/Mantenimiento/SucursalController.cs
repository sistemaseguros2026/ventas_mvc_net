using VENTAS.Dominio.Entidades;
using VENTAS.Dominio.EntidadesTransaccionales;
using VENTAS.Infraestructura.Helper;
using VENTAS.Servicio.Interfaces;
using System;
using System.Web.Http;
using VENTAS.Presentacion.Web.Helper;
using System.Collections.Generic;
using System.Net.Http;
using System.Net;
using System.Net.Http.Headers;
using System.Linq;
using static VENTAS.Infraestructura.Helper.Funciones;

namespace VENTAS.Presentacion.Web.Controllers
{
    [RoutePrefix("Mantenimiento/Sucursal")]
    public class SucursalController : ApiController
    {
        private readonly ISucursalService _sucursalService;
        public SucursalController(ISucursalService sucursalService)
        {
            _sucursalService = sucursalService;
        }
        //[HttpGet]
        //[Route("Index")]
        //public HelperActionResult Sucursal()
        //{
        //    return new HelperActionResult("Views/Mantenimiento/Sucursal/View.cshtml");
        //}
        [HttpGet]
        [Route("Index")]
        public HttpResponseMessage Index()
        {
            var response = new HttpResponseMessage(HttpStatusCode.OK);
            var parsedView = HelperViewRender.RenderPartialView("~/Views/Mantenimiento/Sucursal/View.cshtml");
            response.Content = new StringContent(parsedView, System.Text.Encoding.UTF8, "text/html");
            return response;
        }
        [HttpPost]
        [Route("ListarPaginado")]
        public PaginadoResponse<sucursal> ListarPaginado([FromBody]PaginadoRequest<sucursal> request)
        {
            var response = new PaginadoResponse<sucursal>();
            try
            {
                response = _sucursalService.SucursalListarPaginado(request);

            }
            catch (Exception ex)
            {
                response.SetError();
                ex.WriteLogExeption();
            }


            return response;
        }
        [HttpPost]
        [Route("Dar")]
        public ResultEntityResponse<sucursal> Dar([FromBody]sucursal request)
        {
            var response = new ResultEntityResponse<sucursal>();
            try
            {
                response = _sucursalService.SucursalDar(request);

            }
            catch (Exception ex)
            {
                response.SetError();
                ex.WriteLogExeption();
            }


            return response;
        }
        [HttpPost]
        [Route("Listar")]
        public ResultEntityResponse<IEnumerable<sucursal>> Listar([FromBody]sucursal request)
        {
            var response = new ResultEntityResponse<IEnumerable<sucursal>>();
            try
            {
                response = _sucursalService.SucursalListar(request);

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
        public TransactionResponse Insert([FromBody]sucursal request)
        {
            var response = new TransactionResponse();
            try
            {
                var requestTransaction = new TransactionEntityRequest<sucursal>();
                requestTransaction.Data = request;
                requestTransaction.UsuarioId = HelperSession.UsuarioLogin.Usuario.ID_USUARIO;
                response = _sucursalService.SucursalInsertar(requestTransaction);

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
        public TransactionResponse Update([FromBody]sucursal request)
        {
            var response = new TransactionResponse();
            try
            {
                var requestTransaction = new TransactionEntityRequest<sucursal>();
                requestTransaction.Data = request;
                requestTransaction.UsuarioId = HelperSession.UsuarioLogin.Usuario.ID_USUARIO;
                response = _sucursalService.SucursalActualizar(requestTransaction);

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
        public TransactionResponse Delete([FromBody]sucursal request)
        {
            var response = new TransactionResponse();
            try
            {
                var requestTransaction = new TransactionEntityRequest<sucursal>();
                requestTransaction.Data = request;
                requestTransaction.UsuarioId = HelperSession.UsuarioLogin.Usuario.ID_USUARIO;
                response = _sucursalService.SucursalEliminar(requestTransaction);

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
        public HttpResponseMessage Excel([FromBody]sucursal request)
        {
            try
            {
                var lista = _sucursalService.SucursalListar(request);

                if (lista.Data.Any())
                {
                    var templateColumns = new List<TemplateColumnsExport>();
                    templateColumns.Add(new TemplateColumnsExport { Field = "RAZON_SOCIAL", Name = "RAZON SOCIAL", Width = 150 });
                    templateColumns.Add(new TemplateColumnsExport { Field = "RUC", Name = "RUC SOCIAL", Width = 80 });
                    templateColumns.Add(new TemplateColumnsExport { Field = "DIRECCION", Name = "DIRECCION", Width = 80 });
                    templateColumns.Add(new TemplateColumnsExport { Field = "RUC", Name = "RUC SOCIAL", Width = 80 });
                    templateColumns.Add(new TemplateColumnsExport { Field = "TELEFONO", Name = "TELEFONO", Width = 80 });
                    templateColumns.Add(new TemplateColumnsExport { Field = "EMAIL", Name = "EMAIL", Width = 100 });
                    templateColumns.Add(new TemplateColumnsExport { Field = "IMPUESTO", Name = "IMPUESTO %", Width = 80 });
                    templateColumns.Add(new TemplateColumnsExport { Field = "LOGO", Name = "LOGO", Width = 150 });
                    
                    var bytes = Funciones.GetExcelFromObject<sucursal>("LISTADO DE SUCURSALES", "DATOS", request.LOGO, lista.Data, templateColumns);

                    HttpResponseMessage response = new HttpResponseMessage(HttpStatusCode.OK);
                    response.Content = new ByteArrayContent(bytes);
                    response.Content.Headers.ContentDisposition = new ContentDispositionHeaderValue("attachment");
                    response.Content.Headers.ContentType = new MediaTypeHeaderValue("application/vnd.openxmlformats-officedocument.spreadsheetml.sheet");
                    response.Content.Headers.ContentDisposition.FileName = "Sucursales.xlsx";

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

