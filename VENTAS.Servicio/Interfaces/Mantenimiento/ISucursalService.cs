using System.Collections.Generic;
using VENTAS.Dominio.EntidadesTransaccionales;
using VENTAS.Dominio.Entidades;

namespace VENTAS.Servicio.Interfaces
{

    public interface ISucursalService
    {
        TransactionResponse SucursalInsertar(TransactionEntityRequest<sucursal> entidad);
        TransactionResponse SucursalActualizar(TransactionEntityRequest<sucursal> entidad);
        TransactionResponse SucursalEliminar(TransactionEntityRequest<sucursal> entidad);
        ResultEntityResponse<sucursal> SucursalDar(sucursal entidad);
        ResultEntityResponse<IEnumerable<sucursal>> SucursalListar(sucursal entidad);
        PaginadoResponse<sucursal> SucursalListarPaginado(PaginadoRequest<sucursal> entidad);

    }
}

