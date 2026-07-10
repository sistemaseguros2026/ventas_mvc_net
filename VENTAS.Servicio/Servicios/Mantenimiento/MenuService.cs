using System;
using System.Collections.Generic;
using System.Transactions;
using VENTAS.Servicio.Interfaces;
using VENTAS.Infraestructura.Helper;
using VENTAS.Dominio.Entidades;
using VENTAS.Dominio.EntidadesTransaccionales;
using VENTAS.Dominio.Interfaces;
using System.Linq;

namespace VENTAS.Servicio.Servicios
{
    public class MenuService : IMenuService
    {

        private IMenuRepository _menuRepository;
        public MenuService(IMenuRepository menuRepository)
        {
            _menuRepository = menuRepository;
        }

        
        
        
        public ResultEntityResponse<IEnumerable<menu>> MenuListar(menu entidad)
        {
            var response = new ResultEntityResponse<IEnumerable<menu>>();
            try
            {
                response.Data = _menuRepository.Listar(entidad);
            }
            catch (Exception ex)
            {
                response.SetError();
                ex.WriteLogExeption();
            }
            return response;
        }
        public ResultEntityResponse<IEnumerable<menuArbol>> MenuArbolListar()
        {
            var response = new ResultEntityResponse<IEnumerable<menuArbol>>();
            try
            {
                var padres = new List<menuArbol>();
                var menu = _menuRepository.Listar(new menu());
                var menuArbol = menu.Where(x => x.NIVEL == 1).Select(x => new menuArbol()
                {
                    ID_MENU = x.ID_MENU,
                    ID_MENU_PADRE = x.ID_MENU_PADRE,
                    NOMBRE = x.NOMBRE,
                    NIVEL = x.NIVEL,
                }).ToList();

                foreach (var item in menuArbol)
                {
                    var hijos = menu.Where(x => x.ID_MENU_PADRE == item.ID_MENU).Select(x => new menuHijo()
                    {
                        ID_MENU = x.ID_MENU,
                        ID_MENU_PADRE = x.ID_MENU_PADRE,
                        NOMBRE = x.NOMBRE,
                        NIVEL = x.NIVEL,
                    }).AsEnumerable();

                    item.HIJOS = new List<menuHijo>();
                    item.HIJOS.AddRange(hijos);

                }

                response.Data = menuArbol;
            }
            catch (Exception ex)
            {
                response.SetError();
                ex.WriteLogExeption();
            }
            return response;
        }

        public PaginadoResponse<menu> MenuListarPaginado(PaginadoRequest<menu> entidad)
        {
            var response = new PaginadoResponse<menu>();
            try
            {
                response = _menuRepository.ListarPaginado(entidad);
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

