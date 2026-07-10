using System.Collections.Generic;
using VENTAS.Dominio.EntidadesTransaccionales;
using VENTAS.Dominio.Entidades;

namespace VENTAS.Servicio.Interfaces
{

    public interface IIngresoService
    {
        TransactionEntityResponse<ingreso_registrar> IngresoInsertar(TransactionEntityRequest<ingreso_registrar> entidad);
        TransactionEntityResponse<ingreso_registrar> IngresoActualizar(TransactionEntityRequest<ingreso_registrar> entidad);
        TransactionEntityResponse<ingreso_registrar> IngresoEliminar(TransactionEntityRequest<ingreso_registrar> entidad);
        TransactionEntityResponse<ingreso_registrar> IngresoCerrar(TransactionEntityRequest<ingreso_registrar> entidad);

        
        ResultEntityResponse<ingreso_dar> IngresoDar(ingreso entidad);
        ResultEntityResponse<IEnumerable<ingreso_listar>> IngresoListar(ingreso_listar entidad);
        PaginadoResponse<ingreso_listar> IngresoListarPaginado(PaginadoRequest<ingreso_listar> entidad);
        PaginadoResponse<articulo_stock_listar> ArticuloListarPaginado(PaginadoRequest<articulo_stock_listar> entidad);
        ResultEntityResponse<IEnumerable<ingreso_detalle_listar>> IngresoDetalleListar(ingreso entidad);
    }
}

