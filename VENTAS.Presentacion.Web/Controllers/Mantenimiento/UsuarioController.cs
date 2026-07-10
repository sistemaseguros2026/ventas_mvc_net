using VENTAS.Dominio.Entidades;
using VENTAS.Dominio.EntidadesTransaccionales;
using VENTAS.Infraestructura.Helper;
using VENTAS.Servicio.Interfaces;
using VENTAS.Presentacion.Web.Helper;
using System;
using System.Web.Http;
using System.Collections.Generic;
using System.Net.Http;
using System.Linq;
using static VENTAS.Infraestructura.Helper.Funciones;
using System.Net;
using System.Net.Http.Headers;

namespace VENTAS.Presentacion.Web.Controllers
{
    [RoutePrefix("Mantenimiento/Usuario")]
    public class UsuarioController : ApiController
    {
        private readonly IUsuarioService _usuarioService;
        public UsuarioController(IUsuarioService usuarioService)
        {
            _usuarioService = usuarioService;
        }

        //[HttpGet]
        //[Route("Index")]
        //public HelperActionResult Usuario()
        //{
        //    return new HelperActionResult("Views/Mantenimiento/Usuario/View.cshtml");
        //}
        [HttpGet]
        [Route("Index")]
        public HttpResponseMessage Index()
        {
            var response = new HttpResponseMessage(HttpStatusCode.OK);
            var parsedView = HelperViewRender.RenderPartialView("~/Views/Mantenimiento/Usuario/View.cshtml");
            response.Content = new StringContent(parsedView, System.Text.Encoding.UTF8, "text/html");
            return response;
        }
        [HttpPost]
        [Route("ListarPaginado")]
        public PaginadoResponse<usuario_listar> ListarPaginado([FromBody]PaginadoRequest<usuario_listar> request)
        {
            var response = new PaginadoResponse<usuario_listar>();
            try
            {
                response = _usuarioService.UsuarioListarPaginado(request);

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
        public ResultEntityResponse<usuario> Dar([FromBody]usuario request)
        {
            var response = new ResultEntityResponse<usuario>();
            try
            {
                response = _usuarioService.UsuarioDar(request);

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
        public TransactionResponse Insert([FromBody]usuario request)
        {
            var response = new TransactionResponse();
            try
            {
                var requestTransaction = new TransactionEntityRequest<usuario>();
                requestTransaction.Data = request;
                requestTransaction.UsuarioId = HelperSession.UsuarioLogin.Usuario.ID_USUARIO;
                response = _usuarioService.UsuarioInsertar(requestTransaction);

            }
            catch (Exception ex)
            {
                response.SetError();
                ex.WriteLogExeption();
            }


            return response;
        }
        [HttpPost]
        [Route("SucursalGuardar")]
        public TransactionResponse SucursalGuardar([FromBody]usuario_sucursal_registrar request)
        {
            var response = new TransactionResponse();
            try
            {
                var requestTransaction = new TransactionEntityRequest<usuario_sucursal_registrar>();
                requestTransaction.Data = request;
                requestTransaction.UsuarioId = HelperSession.UsuarioLogin.Usuario.ID_USUARIO;
                response = _usuarioService.UsuarioSucursalGuardar(requestTransaction);

            }
            catch (Exception ex)
            {
                response.SetError();
                ex.WriteLogExeption();
            }


            return response;
        }
        [HttpPost]
        [Route("SucursalMenuGuardar")]
        public TransactionResponse SucursalMenuGuardar([FromBody]usuario_sucursal_menu request)
        {
            var response = new TransactionResponse();
            try
            {
                var requestTransaction = new TransactionEntityRequest<usuario_sucursal_menu>();
                requestTransaction.Data = request;
                requestTransaction.UsuarioId = HelperSession.UsuarioLogin.Usuario.ID_USUARIO;
                response = _usuarioService.UsuarioSucursalMenuGuardar(requestTransaction);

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
        public TransactionResponse Update([FromBody]usuario request)
        {
            var response = new TransactionResponse();
            try
            {
                var requestTransaction = new TransactionEntityRequest<usuario>();
                requestTransaction.Data = request;
                requestTransaction.UsuarioId = HelperSession.UsuarioLogin.Usuario.ID_USUARIO;
                response = _usuarioService.UsuarioActualizar(requestTransaction);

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
        public TransactionResponse Delete([FromBody]usuario request)
        {
            var response = new TransactionResponse();
            try
            {
                var requestTransaction = new TransactionEntityRequest<usuario>();
                requestTransaction.Data = request;
                requestTransaction.UsuarioId = HelperSession.UsuarioLogin.Usuario.ID_USUARIO;
                response = _usuarioService.UsuarioEliminar(requestTransaction);

            }
            catch (Exception ex)
            {
                response.SetError();
                ex.WriteLogExeption();
            }


            return response;
        }


        [HttpPost]
        [Route("SucursalListar")]
        public ResultEntityResponse<IEnumerable<usuario_sucursal_listar>> SucursalListar([FromBody]usuario request)
        {
            var response = new ResultEntityResponse<IEnumerable<usuario_sucursal_listar>>();
            try
            {
                response = _usuarioService.SucursalListar(request);

            }
            catch (Exception ex)
            {
                response.SetError();
                ex.WriteLogExeption();
            }


            return response;
        }
        [HttpPost]
        [Route("MenuListar")]
        public ResultEntityResponse<IEnumerable<menuArbol>> MenuListar([FromBody]usuario_sucursal request)
        {
            var response = new ResultEntityResponse<IEnumerable<menuArbol>>();
            try
            {
                response = _usuarioService.MenuListar(request);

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
        public HttpResponseMessage Excel([FromBody]usuario_listar request)
        {
            try
            {
                var lista = _usuarioService.UsuarioListar(request);

                if (lista.Data != null)
                {
                    if (lista.Data.Any())
                    {
                        var templateColumns = new List<TemplateColumnsExport>();
                        templateColumns.Add(new TemplateColumnsExport { Field = "USUARIO", Name = "USUARIO", Width = 150 });
                        templateColumns.Add(new TemplateColumnsExport { Field = "NRO_SUCURSALES", Name = "NRO SUCURSALES", Width = 80 });
                        templateColumns.Add(new TemplateColumnsExport { Field = "ESTADO_NOMBRE", Name = "ESTADO", Width = 80 });

                        var bytes = Funciones.GetExcelFromObject<usuario_listar>("LISTADO DE USUARIO", "DATOS", null, lista.Data, templateColumns);

                        HttpResponseMessage response = new HttpResponseMessage(HttpStatusCode.OK);
                        response.Content = new ByteArrayContent(bytes);
                        response.Content.Headers.ContentDisposition = new ContentDispositionHeaderValue("attachment");
                        response.Content.Headers.ContentType = new MediaTypeHeaderValue("application/vnd.openxmlformats-officedocument.spreadsheetml.sheet");
                        response.Content.Headers.ContentDisposition.FileName = "Usuario.xlsx";

                        return response;
                    }
                    else
                    {
                        return new HttpResponseMessage(HttpStatusCode.NoContent);
                    }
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

        [HttpPost]
        [Route("CambiarContrasenia")]
        public TransactionResponse CambiarContrasenia([FromBody]usuario request)
        {
            var response = new TransactionResponse();
            try
            {
                var requestTransaction = new TransactionEntityRequest<usuario>();
                requestTransaction.Data = request;
                requestTransaction.UsuarioId = HelperSession.UsuarioLogin.Usuario.ID_USUARIO;
                response = _usuarioService.CambiarContrasenia(requestTransaction);

            }
            catch (Exception ex)
            {
                response.SetError();
                ex.WriteLogExeption();
            }


            return response;
        }
    }
}

