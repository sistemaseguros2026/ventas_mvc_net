using System.Collections.Generic;
using VENTAS.Dominio.EntidadesTransaccionales;
using VENTAS.Dominio.Entidades;

namespace VENTAS.Servicio.Interfaces
{

    public interface IProveedorService
    {
        TransactionResponse ProveedorInsertar(TransactionEntityRequest<proveedor> entidad);
        TransactionResponse ProveedorActualizar(TransactionEntityRequest<proveedor> entidad);
        TransactionResponse ProveedorEliminar(TransactionEntityRequest<proveedor> entidad);
        ResultEntityResponse<proveedor> ProveedorDar(proveedor entidad);
        ResultEntityResponse<IEnumerable<proveedor>> ProveedorListar(proveedor entidad);
        ResultEntityResponse<IEnumerable<proveedor>> ProveedorListarAutocomplete(proveedor entidad);
        PaginadoResponse<proveedor> ProveedorListarPaginado(PaginadoRequest<proveedor> entidad);

    }
}

