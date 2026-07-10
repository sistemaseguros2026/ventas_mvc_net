using VENTAS.Dominio.Entidades;
using VENTAS.Dominio.EntidadesTransaccionales;
using VENTAS.Infraestructura.Helper;
using VENTAS.Servicio.Interfaces;
using System;
using System.Web.Http;
using System.Collections.Generic;

namespace VENTAS.Presentacion.Web.Controllers
{
    [RoutePrefix("Caja/TipoOperacion")]
    public class TipoOperacionController : ApiController
    {
        private readonly ITipo_operacionService _tipo_operacionService;
        public TipoOperacionController(ITipo_operacionService tipo_operacionService)
        {
            _tipo_operacionService = tipo_operacionService;
        }



        [HttpPost]
        public PaginadoResponse<tipo_operacion> ListarPaginado([FromBody]PaginadoRequest<tipo_operacion> request)
        {
            var response = new PaginadoResponse<tipo_operacion>();
            try
            {
                response = _tipo_operacionService.Tipo_operacionListarPaginado(request);

            }
            catch (Exception ex)
            {
                response.SetError();
                ex.WriteLogExeption();
            }


            return response;
        }
        [HttpPost]
        public ResultEntityResponse<tipo_operacion> Dar([FromBody]tipo_operacion request)
        {
            var response = new ResultEntityResponse<tipo_operacion>();
            try
            {
                response = _tipo_operacionService.Tipo_operacionDar(request);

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
        public ResultEntityResponse<IEnumerable<tipo_operacion>> Listar([FromBody]tipo_operacion request)
        {
            var response = new ResultEntityResponse<IEnumerable<tipo_operacion>>();
            try
            {
                response = _tipo_operacionService.Tipo_operacionListar(request);

            }
            catch (Exception ex)
            {
                response.SetError();
                ex.WriteLogExeption();
            }


            return response;
        }

        [HttpPost]
        public TransactionResponse Insert([FromBody]TransactionEntityRequest<tipo_operacion> request)
        {
            var response = new TransactionResponse();
            try
            {

                response = _tipo_operacionService.Tipo_operacionInsertar(request);

            }
            catch (Exception ex)
            {
                response.SetError();
                ex.WriteLogExeption();
            }


            return response;
        }
        [HttpPost]
        public TransactionResponse Update([FromBody]TransactionEntityRequest<tipo_operacion> request)
        {
            var response = new TransactionResponse();
            try
            {

                response = _tipo_operacionService.Tipo_operacionActualizar(request);

            }
            catch (Exception ex)
            {
                response.SetError();
                ex.WriteLogExeption();
            }


            return response;
        }
        [HttpPost]
        public TransactionResponse Delete([FromBody]TransactionEntityRequest<tipo_operacion> request)
        {
            var response = new TransactionResponse();
            try
            {

                response = _tipo_operacionService.Tipo_operacionEliminar(request);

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

