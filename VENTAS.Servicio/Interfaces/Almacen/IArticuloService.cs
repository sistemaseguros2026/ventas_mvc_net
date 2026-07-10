using System.Collections.Generic;
using VENTAS.Dominio.EntidadesTransaccionales;
using VENTAS.Dominio.Entidades;

namespace VENTAS.Servicio.Interfaces
{

    public interface IArticuloService
    {
        TransactionResponse ArticuloInsertar(TransactionEntityRequest<articulo> entidad);
        TransactionResponse ArticuloActualizar(TransactionEntityRequest<articulo> entidad);
        TransactionResponse ArticuloEliminar(TransactionEntityRequest<articulo> entidad);
        ResultEntityResponse<articulo> ArticuloDar(articulo entidad);
        ResultEntityResponse<IEnumerable<articulo_listar>> ArticuloListar(articulo entidad);
        PaginadoResponse<articulo_listar> ArticuloListarPaginado(PaginadoRequest<articulo> entidad);

        PaginadoResponse<articulo_stock_listar> StockArticuloPaginado(PaginadoRequest<articulo_stock_listar> entidad);
        ResultEntityResponse<IEnumerable<articulo_stock_listar>> StockArticuloListar(articulo_stock_listar entidad);
        TransactionResponse ActualizarStock(TransactionEntityRequest<articulo_stock> entidad);
        ResultEntityResponse<byte[]> kardex(articulo_kardex_filter entidad);
    }
}

