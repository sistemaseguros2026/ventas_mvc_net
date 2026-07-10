using System.Collections.Generic;
using VENTAS.Dominio.EntidadesTransaccionales;
using VENTAS.Dominio.Entidades;

namespace VENTAS.Servicio.Interfaces
{

    public interface IClienteService
    {
        TransactionEntityResponse<cliente_registrar> ClienteInsertar(TransactionEntityRequest<cliente_registrar> entidad);
        TransactionResponse ClienteActualizar(TransactionEntityRequest<cliente> entidad);
        TransactionResponse ClienteEliminar(TransactionEntityRequest<cliente> entidad);
        ResultEntityResponse<cliente> ClienteDar(cliente entidad);
        ResultEntityResponse<IEnumerable<cliente>> ClienteListar(cliente entidad);
        PaginadoResponse<cliente_registrar> ClienteListarPaginado(PaginadoRequest<cliente_registrar> entidad);
        ResultEntityResponse<IEnumerable<cliente_registrar>> ClienteListarAutoComplete(cliente_registrar entidad);

        
    }
}

