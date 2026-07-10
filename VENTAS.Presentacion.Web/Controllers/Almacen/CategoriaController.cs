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
    [RoutePrefix("Almacen/Categoria")]
    public class CategoriaController : ApiController
    {
        private readonly ICategoriaService _categoriaService;
        public CategoriaController(ICategoriaService categoriaService)
        {
            _categoriaService = categoriaService;
        }

        //[HttpGet]
        //[Route("Index")]
        //public HelperActionResult UnidadMedida()
        //{
        //    return new HelperActionResult("Views/Almacen/Categoria/Index.cshtml");
        //}
        [HttpGet]
        [Route("Index")]
        public HttpResponseMessage Index()
        {
            var response = new HttpResponseMessage(HttpStatusCode.OK);
            var parsedView = HelperViewRender.RenderPartialView("~/Views/Almacen/Categoria/Index.cshtml");
            response.Content = new StringContent(parsedView, System.Text.Encoding.UTF8, "text/html");
            return response;
        }
        [HttpPost]
        [Route("ListarPaginado")]
        public PaginadoResponse<categoria_listar> ListarPaginado([FromBody]PaginadoRequest<categoria> request)
        {
            var response = new PaginadoResponse<categoria_listar>();
            try
            {
                response = _categoriaService.CategoriaListarPaginado(request);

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
        public ResultEntityResponse<categoria> Dar([FromBody]categoria request)
        {
            var response = new ResultEntityResponse<categoria>();
            try
            {
                response = _categoriaService.CategoriaDar(request);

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
        public ResultEntityResponse<IEnumerable<categoria_listar>> Listar()
        {
            var response = new ResultEntityResponse<IEnumerable<categoria_listar>>();
            try
            {
                response = _categoriaService.CategoriaListar(new categoria());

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
        public TransactionResponse Insert([FromBody]categoria request)
        {
            var response = new TransactionResponse();
            try
            {
                var requestTransaction = new TransactionEntityRequest<categoria>();
                requestTransaction.Data = request;
                requestTransaction.UsuarioId = HelperSession.UsuarioLogin.Usuario.ID_USUARIO;
                response = _categoriaService.CategoriaInsertar(requestTransaction);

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
        public TransactionResponse Update([FromBody]categoria request)
        {
            var response = new TransactionResponse();
            try
            {
                var requestTransaction = new TransactionEntityRequest<categoria>();
                requestTransaction.Data = request;
                requestTransaction.UsuarioId = HelperSession.UsuarioLogin.Usuario.ID_USUARIO;
                response = _categoriaService.CategoriaActualizar(requestTransaction);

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
        public TransactionResponse Delete([FromBody]categoria request)
        {
            var response = new TransactionResponse();
            try
            {
                var requestTransaction = new TransactionEntityRequest<categoria>();
                requestTransaction.Data = request;
                requestTransaction.UsuarioId = HelperSession.UsuarioLogin.Usuario.ID_USUARIO;
                response = _categoriaService.CategoriaEliminar(requestTransaction);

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
        public HttpResponseMessage Excel([FromBody]categoria request)
        {
            try
            {
                var lista = _categoriaService.CategoriaListar(request);

                if (lista.Data.Any())
                {
                    var templateColumns = new List<Funciones.TemplateColumnsExport>();
                    templateColumns.Add(new Funciones.TemplateColumnsExport { Field = "NOMBRE", Name = "NOMBRE", Width = 100 });
                    templateColumns.Add(new Funciones.TemplateColumnsExport { Field = "ESTADO_NOMBRE", Name = "ESTADO", Width = 100 });

                    var bytes = Funciones.GetExcelFromObject<categoria_listar>("LISTADO DE CATEGORIA", "DATOS", null, lista.Data, templateColumns);

                    HttpResponseMessage response = new HttpResponseMessage(HttpStatusCode.OK);
                    response.Content = new ByteArrayContent(bytes);
                    response.Content.Headers.ContentDisposition = new ContentDispositionHeaderValue("attachment");
                    response.Content.Headers.ContentType = new MediaTypeHeaderValue("application/vnd.openxmlformats-officedocument.spreadsheetml.sheet");
                    response.Content.Headers.ContentDisposition.FileName = "Categoria.xlsx";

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

