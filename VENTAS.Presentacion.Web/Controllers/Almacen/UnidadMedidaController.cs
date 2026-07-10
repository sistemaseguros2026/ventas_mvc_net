using VENTAS.Dominio.Entidades;
using VENTAS.Dominio.EntidadesTransaccionales;
using VENTAS.Infraestructura.Helper;
using VENTAS.Servicio.Interfaces;
using System;
using System.Web.Http;
using VENTAS.Presentacion.Web.Helper;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;

namespace VENTAS.Presentacion.Web.Controllers
{
    [RoutePrefix("Almacen/UnidadMedida")]
    public class UnidadMedidaController : ApiController
    {
        private readonly IUnidad_medidaService _unidad_medidaService;
        public UnidadMedidaController(IUnidad_medidaService unidad_medidaService)
        {
            _unidad_medidaService = unidad_medidaService;
        }

        //[HttpGet]
        //[Route("Index")]
        //public HelperActionResult UnidadMedida()
        //{
        //    return new HelperActionResult("Views/Almacen/UnidadMedida/Index.cshtml");
        //}
        [HttpGet]
        [Route("Index")]
        public HttpResponseMessage Index()
        {
            var response = new HttpResponseMessage(HttpStatusCode.OK);
            var parsedView = HelperViewRender.RenderPartialView("~/Views/Almacen/UnidadMedida/Index.cshtml");
            response.Content = new StringContent(parsedView, System.Text.Encoding.UTF8, "text/html");
            return response;
        }

        [HttpPost]
        [Route("ListarPaginado")]
        public PaginadoResponse<unidad_medida_listar> ListarPaginado([FromBody]PaginadoRequest<unidad_medida> request)
        {
            var response = new PaginadoResponse<unidad_medida_listar>();
            try
            {
                response = _unidad_medidaService.Unidad_medidaListarPaginado(request);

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
        public ResultEntityResponse<unidad_medida> Dar([FromBody]unidad_medida request)
        {
            var response = new ResultEntityResponse<unidad_medida>();
            try
            {
                response = _unidad_medidaService.Unidad_medidaDar(request);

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
        public ResultEntityResponse<IEnumerable<unidad_medida_listar>> Listar()
        {
            var response = new ResultEntityResponse<IEnumerable<unidad_medida_listar>>();
            try
            {
                response = _unidad_medidaService.Unidad_medidaListar(new unidad_medida());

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
        public TransactionResponse Insert([FromBody]unidad_medida request)
        {
            var response = new TransactionResponse();
            try
            {
                var requestTransaction = new TransactionEntityRequest<unidad_medida>();
                requestTransaction.Data = request;
                requestTransaction.UsuarioId = HelperSession.UsuarioLogin.Usuario.ID_USUARIO;
                response = _unidad_medidaService.Unidad_medidaInsertar(requestTransaction);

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
        public TransactionResponse Update([FromBody]unidad_medida request)
        {
            var response = new TransactionResponse();
            try
            {
                var requestTransaction = new TransactionEntityRequest<unidad_medida>();
                requestTransaction.Data = request;
                requestTransaction.UsuarioId = HelperSession.UsuarioLogin.Usuario.ID_USUARIO;
                response = _unidad_medidaService.Unidad_medidaActualizar(requestTransaction);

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
        public TransactionResponse Delete([FromBody]unidad_medida request)
        {
            var response = new TransactionResponse();
            try
            {
                var requestTransaction = new TransactionEntityRequest<unidad_medida>();
                requestTransaction.Data = request;
                requestTransaction.UsuarioId = HelperSession.UsuarioLogin.Usuario.ID_USUARIO;
                response = _unidad_medidaService.Unidad_medidaEliminar(requestTransaction);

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
        public HttpResponseMessage Excel([FromBody]unidad_medida request)
        {
            try
            {
                var lista = _unidad_medidaService.Unidad_medidaListar(request);

                if (lista.Data.Any())
                {
                    var templateColumns = new List<Funciones.TemplateColumnsExport>();
                    templateColumns.Add(new Funciones.TemplateColumnsExport { Field = "NOMBRE", Name = "NOMBRE", Width = 100 });
                    templateColumns.Add(new Funciones.TemplateColumnsExport { Field = "PREFIJO", Name = "PREFIJO", Width = 100 });
                    templateColumns.Add(new Funciones.TemplateColumnsExport { Field = "ESTADO_NOMBRE", Name = "ESTADO", Width = 100 });

                    var bytes = Funciones.GetExcelFromObject<unidad_medida_listar>("LISTADO DE UNIDAD_MEDIDA", "DATOS", null, lista.Data, templateColumns);

                    HttpResponseMessage response = new HttpResponseMessage(HttpStatusCode.OK);
                    response.Content = new ByteArrayContent(bytes);
                    response.Content.Headers.ContentDisposition = new ContentDispositionHeaderValue("attachment");
                    response.Content.Headers.ContentType = new MediaTypeHeaderValue("application/vnd.openxmlformats-officedocument.spreadsheetml.sheet");
                    response.Content.Headers.ContentDisposition.FileName = "Unidad_medida.xlsx";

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

