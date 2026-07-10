using VENTAS.Dominio.Entidades;
using VENTAS.Dominio.EntidadesTransaccionales;
using VENTAS.Infraestructura.Helper;
using VENTAS.Servicio.Interfaces;
using System;
using System.Web.Http;
using System.Collections.Generic;

namespace VENTAS.Presentacion.Web.Controllers
{
    [RoutePrefix("Mantenimiento/Menu")]
    public class MenuController : ApiController
    {
        private readonly IMenuService _menuService;
        public MenuController(IMenuService menuService)
        {
            _menuService = menuService;
        }


        

        [HttpPost]
        [Route("Listar")]
        public ResultEntityResponse<IEnumerable<menu>> Listar()
        {
            var response = new ResultEntityResponse<IEnumerable<menu>>();
            try
            {
                response = _menuService.MenuListar(new menu());

            }
            catch (Exception ex)
            {
                response.SetError();
                ex.WriteLogExeption();
            }


            return response;
        }
        [HttpPost]
        [Route("ListarArbol")]
        public ResultEntityResponse<IEnumerable<menuArbol>> ListarArbol()
        {
            var response = new ResultEntityResponse<IEnumerable<menuArbol>>();
            try
            {
                response = _menuService.MenuArbolListar();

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

