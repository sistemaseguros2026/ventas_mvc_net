using VENTAS.Dominio.Entidades;
using VENTAS.Dominio.EntidadesTransaccionales;
using VENTAS.Infraestructura.Helper;
using VENTAS.Servicio.Interfaces;
using System;
using System.Collections.Generic;
using System.Web.Http;
using VENTAS.Presentacion.Web.Helper;
using System.Net.Http;
using System.Net;

namespace VENTAS.Presentacion.Web.Controllers
{
    [RoutePrefix("Ventas/Cliente")]
    public class ClienteController : ApiController
    {
        private readonly IClienteService _clienteService;
        public ClienteController(IClienteService clienteService)
        {
            _clienteService = clienteService;
        }

        //[HttpGet]
        //[Route("Index")]
        //public HelperActionResult Cliente()
        //{
        //    return new HelperActionResult("Views/Cliente/View.cshtml");
        //}
        [HttpGet]
        [Route("Index")]
        public HttpResponseMessage Index()
        {
            var response = new HttpResponseMessage(HttpStatusCode.OK);
            var parsedView = HelperViewRender.RenderPartialView("~/Views/Cliente/View.cshtml");
            response.Content = new StringContent(parsedView, System.Text.Encoding.UTF8, "text/html");
            return response;
        }
        [HttpPost]
        [Route("ListarPaginado")]
        public PaginadoResponse<cliente_registrar> ListarPaginado([FromBody]PaginadoRequest<cliente_registrar> request)
        {
            var response = new PaginadoResponse<cliente_registrar>();
            try
            {
                response = _clienteService.ClienteListarPaginado(request);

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
        public ResultEntityResponse<cliente> Dar([FromBody]cliente request)
        {
            var response = new ResultEntityResponse<cliente>();
            try
            {
                response = _clienteService.ClienteDar(request);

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
        public ResultEntityResponse<IEnumerable<cliente>> Listar([FromBody]cliente request)
        {
            var response = new ResultEntityResponse<IEnumerable<cliente>>();
            try
            {
                response = _clienteService.ClienteListar(request);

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
        public TransactionResponse Insert([FromBody]cliente_registrar request)
        {
            var response = new TransactionResponse();
            try
            {
                var requestTransaction = new TransactionEntityRequest<cliente_registrar>();
                requestTransaction.Data = request;
                requestTransaction.UsuarioId = HelperSession.UsuarioLogin.Usuario.ID_USUARIO;
                response = _clienteService.ClienteInsertar(requestTransaction);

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
        public TransactionResponse Update([FromBody]cliente request)
        {
            var response = new TransactionResponse();
            try
            {
                var requestTransaction = new TransactionEntityRequest<cliente>();
                requestTransaction.Data = request;
                requestTransaction.UsuarioId = HelperSession.UsuarioLogin.Usuario.ID_USUARIO;
                response = _clienteService.ClienteActualizar(requestTransaction);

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
        public TransactionResponse Delete([FromBody]cliente request)
        {
            var response = new TransactionResponse();
            try
            {
                var requestTransaction = new TransactionEntityRequest<cliente>();
                requestTransaction.Data = request;
                requestTransaction.UsuarioId = HelperSession.UsuarioLogin.Usuario.ID_USUARIO;
                response = _clienteService.ClienteEliminar(requestTransaction);

            }
            catch (Exception ex)
            {
                response.SetError();
                ex.WriteLogExeption();
            }


            return response;
        }


        [HttpPost]
        [Route("ListarAutoComplete")]
        public ResultEntityResponse<IEnumerable<cliente_registrar>> ListarAutoComplete([FromBody]cliente_registrar request)
        {
            var response = new ResultEntityResponse<IEnumerable<cliente_registrar>>();
            try
            {
                response = _clienteService.ClienteListarAutoComplete(request);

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

