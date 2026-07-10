using VENTAS.Dominio.Entidades;
using VENTAS.Dominio.EntidadesTransaccionales;
using VENTAS.Infraestructura.Helper;
using VENTAS.Servicio.Interfaces;
using System;
using System.Web.Http;
using System.Collections.Generic;

namespace VENTAS.Presentacion.Web.Controllers
{
    [RoutePrefix("Mantenimiento/Enumerado")]
    public class EnumeradoController : ApiController
    {
        private readonly IEnumeradoService _enumeradoService;
        public EnumeradoController(IEnumeradoService enumeradoService)
        {
            _enumeradoService = enumeradoService;
        }


        
        [HttpPost]
        [Route("Listar")]
        public ResultEntityResponse<IEnumerable<enumerado>> Listar(enumerado request)
        {
            var response = new ResultEntityResponse<IEnumerable<enumerado>>();
            try
            {
                response = _enumeradoService.EnumeradoListar(request);

            }
            catch (Exception ex)
            {
                response.SetError();
                ex.WriteLogExeption();
            }


            return response;
        }
        [HttpPost]
        [Route("BancosListar")]
        public ResultEntityResponse<IEnumerable<bancos>> BancosListar()
        {
            var response = new ResultEntityResponse<IEnumerable<bancos>>();
            try
            {
                response = _enumeradoService.BancosListar();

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

