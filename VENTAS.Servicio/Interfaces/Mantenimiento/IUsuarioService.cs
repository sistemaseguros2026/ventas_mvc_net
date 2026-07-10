using System.Collections.Generic;
using VENTAS.Dominio.EntidadesTransaccionales;
using VENTAS.Dominio.Entidades;

namespace VENTAS.Servicio.Interfaces
{

    public interface IUsuarioService
    {
        TransactionResponse UsuarioInsertar(TransactionEntityRequest<usuario> entidad);
        TransactionResponse UsuarioSucursalGuardar(TransactionEntityRequest<usuario_sucursal_registrar> entidad);
        TransactionResponse UsuarioSucursalMenuGuardar(TransactionEntityRequest<usuario_sucursal_menu> entidad);
        TransactionResponse UsuarioActualizar(TransactionEntityRequest<usuario> entidad);
        TransactionResponse UsuarioEliminar(TransactionEntityRequest<usuario> entidad);
        ResultEntityResponse<usuario> UsuarioDar(usuario entidad);
        ResultEntityResponse<IEnumerable<usuario_listar>> UsuarioListar(usuario_listar entidad);
        ResultEntityResponse<IEnumerable<usuario_sucursal_listar>> SucursalListar(usuario entidad);
        ResultEntityResponse<IEnumerable<menuArbol>> MenuListar(usuario_sucursal entidad);
        PaginadoResponse<usuario_listar> UsuarioListarPaginado(PaginadoRequest<usuario_listar> entidad);
        ResultEntityResponse<usuario_login> Autenticar(usuario entidad);
        TransactionResponse CambiarContrasenia(TransactionEntityRequest<usuario> entidad);
    }
}

