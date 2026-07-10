using VENTAS.Dominio.Entidades;
using VENTAS.Dominio.EntidadesTransaccionales;
using VENTAS.Infraestructura.Helper;
using VENTAS.Servicio.Interfaces;
using System;
using System.Web.Http;
using VENTAS.Presentacion.Web.Helper;
using System.IO;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;

namespace VENTAS.Presentacion.Web.Controllers
{
    [RoutePrefix("Compras/Proveedor")]
    public class ProveedorController : ApiController
    {
        private readonly IProveedorService _proveedorService;
        public ProveedorController(IProveedorService proveedorService)
        {
            _proveedorService = proveedorService;
        }

        //[HttpGet]
        //[Route("Index")]
        //public HelperActionResult Proveedor()
        //{
        //    return new HelperActionResult("Views/Compras/Proveedor/Index.cshtml");
        //}
        [HttpGet]
        [Route("Index")]
        public HttpResponseMessage Index()
        {
            var response = new HttpResponseMessage(HttpStatusCode.OK);
            var parsedView = HelperViewRender.RenderPartialView("~/Views/Compras/Proveedor/Index.cshtml");
            response.Content = new StringContent(parsedView, System.Text.Encoding.UTF8, "text/html");
            return response;
        }

        [HttpPost]
        [Route("ListarPaginado")]
        public PaginadoResponse<proveedor> ListarPaginado([FromBody]PaginadoRequest<proveedor> request)
        {
            var response = new PaginadoResponse<proveedor>();
            try
            {
                response = _proveedorService.ProveedorListarPaginado(request);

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
        public ResultEntityResponse<proveedor> Dar([FromBody]proveedor request)
        {
            var response = new ResultEntityResponse<proveedor>();
            try
            {
                response = _proveedorService.ProveedorDar(request);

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
        public TransactionResponse Insert([FromBody]proveedor request)
        {
            var response = new TransactionResponse();
            try
            {
                var requestTransaction = new TransactionEntityRequest<proveedor>();
                requestTransaction.Data = request;
                requestTransaction.UsuarioId = HelperSession.UsuarioLogin.Usuario.ID_USUARIO;
                response = _proveedorService.ProveedorInsertar(requestTransaction);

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
        public TransactionResponse Update([FromBody]proveedor request)
        {
            var response = new TransactionResponse();
            try
            {
                var requestTransaction = new TransactionEntityRequest<proveedor>();
                requestTransaction.Data = request;
                requestTransaction.UsuarioId = HelperSession.UsuarioLogin.Usuario.ID_USUARIO;
                response = _proveedorService.ProveedorActualizar(requestTransaction);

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
        public TransactionResponse Delete([FromBody]proveedor request)
        {
            var response = new TransactionResponse();
            try
            {
                var requestTransaction = new TransactionEntityRequest<proveedor>();
                requestTransaction.Data = request;
                requestTransaction.UsuarioId = HelperSession.UsuarioLogin.Usuario.ID_USUARIO;
                response = _proveedorService.ProveedorEliminar(requestTransaction);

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
        public ResultEntityResponse<IEnumerable<proveedor>> Listar(proveedor request)
        {
            var response = new ResultEntityResponse<IEnumerable<proveedor>>();
            try
            {
                response = _proveedorService.ProveedorListar(request);

            }
            catch (Exception ex)
            {
                response.SetError();
                ex.WriteLogExeption();
            }


            return response;
        }
        [HttpPost]
        [Route("ListarAutocomplete")]
        public ResultEntityResponse<IEnumerable<proveedor>> ListarAutocomplete(proveedor request)
        {
            var response = new ResultEntityResponse<IEnumerable<proveedor>>();
            try
            {
                response = _proveedorService.ProveedorListarAutocomplete(request);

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
        public HttpResponseMessage Excel([FromBody]proveedor request)
        {
            try
            {
                var lista = _proveedorService.ProveedorListar(request);

                if (lista.Data.Any())
                {
                    var templateColumns = new List<Funciones.TemplateColumnsExport>();
                    templateColumns.Add(new Funciones.TemplateColumnsExport { Field = "NOMBRE", Name = "NOMBRE", Width = 100 });
                    templateColumns.Add(new Funciones.TemplateColumnsExport { Field = "NUMERO_DOCUMENTO", Name = "NUMERO DOCUMENTO", Width = 100 });
                    templateColumns.Add(new Funciones.TemplateColumnsExport { Field = "DIRECCION", Name = "DIRECCION", Width = 200 });
                    templateColumns.Add(new Funciones.TemplateColumnsExport { Field = "TELEFONO", Name = "TELEFONO", Width = 100 });
                    templateColumns.Add(new Funciones.TemplateColumnsExport { Field = "EMAIL", Name = "EMAIL", Width = 150 });

                    var bytes = Funciones.GetExcelFromObject<proveedor>("LISTADO DE PROVEEDOR", "DATOS", null, lista.Data, templateColumns);

                    HttpResponseMessage response = new HttpResponseMessage(HttpStatusCode.OK);
                    response.Content = new ByteArrayContent(bytes);
                    response.Content.Headers.ContentDisposition = new ContentDispositionHeaderValue("attachment");
                    response.Content.Headers.ContentType = new MediaTypeHeaderValue("application/vnd.openxmlformats-officedocument.spreadsheetml.sheet");
                    response.Content.Headers.ContentDisposition.FileName = "Proveedor.xlsx";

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

