using System.Collections.Generic;
using VENTAS.Dominio.Entidades;
using VENTAS.Dominio.EntidadesTransaccionales;

namespace VENTAS.Dominio.Interfaces
{

    public interface IUsuarioRepository 
    {
        TransactionResponse Insertar(TransactionEntityRequest<usuario> entidad);
        bool InsertarSucursal(usuario_sucursal entidad);
        bool ActualizarSucursal(usuario_sucursal entidad);
        bool InsertarMenu(usuario_sucursal_menu entidad);
        TransactionResponse Actualizar(TransactionEntityRequest<usuario> entidad);
        TransactionResponse Eliminar(TransactionEntityRequest<usuario> entidad);
        usuario Dar(usuario entidad);
        PaginadoResponse<usuario_listar> ListarPaginado(PaginadoRequest<usuario_listar> entidad);
        IEnumerable<usuario_listar> Listar(usuario_listar entidad);

        usuario Autenticar(usuario entidad);
        IEnumerable<usuario_sucursal_autenticar> SucursalesAutenticar(usuario entidad);
        IEnumerable<usuario_sucursal_listar> SucursalesListar(usuario entidad);
        IEnumerable<menu> MenuAutenticar(usuario_sucursal entidad);
        IEnumerable<menu> MenuListar(usuario_sucursal entidad);
        bool ValidarNombreUsuario(usuario entidad);

        TransactionResponse CambiarContrasenia(TransactionEntityRequest<usuario> entidad);
    }
}

