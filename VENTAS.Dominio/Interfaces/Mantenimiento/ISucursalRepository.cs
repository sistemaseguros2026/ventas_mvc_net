using System.Collections.Generic;
using VENTAS.Dominio.Entidades;
using VENTAS.Dominio.EntidadesTransaccionales;

namespace VENTAS.Dominio.Interfaces
{

    public interface ISucursalRepository
    {
        TransactionResponse Insertar(TransactionEntityRequest<sucursal> entidad);
        TransactionResponse Actualizar(TransactionEntityRequest<sucursal> entidad);
        TransactionResponse Eliminar(TransactionEntityRequest<sucursal> entidad);
        sucursal Dar(sucursal entidad);
        IEnumerable<sucursal> Listar(sucursal entidad);
        PaginadoResponse<sucursal> ListarPaginado(PaginadoRequest<sucursal> entidad);
        string Validar(sucursal entidad);

    }
}

