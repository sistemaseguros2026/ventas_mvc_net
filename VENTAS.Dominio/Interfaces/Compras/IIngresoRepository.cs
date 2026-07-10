

using System.Collections.Generic;
using VENTAS.Dominio.Entidades;
using VENTAS.Dominio.EntidadesTransaccionales;

namespace VENTAS.Dominio.Interfaces
{

    public interface IIngresoRepository
    {
        TransactionResponse Insertar(TransactionEntityRequest<ingreso_registrar> entidad);
        TransactionResponse Actualizar(TransactionEntityRequest<ingreso_registrar> entidad);
        TransactionResponse Eliminar(TransactionEntityRequest<ingreso_registrar> entidad);
        
        ingreso_dar Dar(ingreso entidad);
        IEnumerable<ingreso_listar> Listar(ingreso_listar entidad);
        PaginadoResponse<ingreso_listar> ListarPaginado(PaginadoRequest<ingreso_listar> entidad);
        PaginadoResponse<articulo_stock_listar> ArticuloListarPaginado(PaginadoRequest<articulo_stock_listar> entidad);
    }
}

