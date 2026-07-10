using System.Collections.Generic;
using VENTAS.Dominio.EntidadesTransaccionales;
using VENTAS.Dominio.Entidades;

namespace VENTAS.Servicio.Interfaces
{

    public interface IMenuService
    {
        ResultEntityResponse<IEnumerable<menu>> MenuListar(menu entidad);
        ResultEntityResponse<IEnumerable<menuArbol>> MenuArbolListar();

        PaginadoResponse<menu> MenuListarPaginado(PaginadoRequest<menu> entidad);

    }
}

