using System.Collections.Generic;
using VENTAS.Dominio.Entidades;
using VENTAS.Dominio.EntidadesTransaccionales;

namespace VENTAS.Dominio.Interfaces
{

    public interface IProveedorRepository
    {

        TransactionResponse Insertar(TransactionEntityRequest<proveedor> entidad);
        TransactionResponse Actualizar(TransactionEntityRequest<proveedor> entidad);
        TransactionResponse Eliminar(TransactionEntityRequest<proveedor> entidad);
        ResultEntityResponse<proveedor> Dar(proveedor entidad);
        ResultEntityResponse<IEnumerable<proveedor>> Listar(proveedor entidad);
        ResultEntityResponse<IEnumerable<proveedor>> ListarAutocomplete(proveedor entidad);
        PaginadoResponse<proveedor> ListarPaginado(PaginadoRequest<proveedor> entidad);
        string Validar(proveedor entidad);
    }
}

