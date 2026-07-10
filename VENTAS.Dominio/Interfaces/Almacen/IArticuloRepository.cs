using System.Collections.Generic;
using System.IO;
using VENTAS.Dominio.Entidades;
using VENTAS.Dominio.EntidadesTransaccionales;

namespace VENTAS.Dominio.Interfaces
{

    public interface IArticuloRepository
    {
        TransactionResponse Insertar(TransactionEntityRequest<articulo> entidad);
        TransactionResponse Actualizar(TransactionEntityRequest<articulo> entidad);
        TransactionResponse Eliminar(TransactionEntityRequest<articulo> entidad);
        ResultEntityResponse<articulo> Dar(articulo entidad);
        ResultEntityResponse<IEnumerable<articulo_listar>> Listar(articulo entidad);
        PaginadoResponse<articulo_listar> ListarPaginado(PaginadoRequest<articulo> entidad);

        string Validar(articulo entidad);

        PaginadoResponse<articulo_stock_listar> StockArticuloPaginado(PaginadoRequest<articulo_stock_listar> entidad);
        ResultEntityResponse<IEnumerable<articulo_stock_listar>> StockArticuloListar(articulo_stock_listar entidad);
        TransactionResponse ActualizarStock(TransactionEntityRequest<articulo_stock> entidad);
        TransactionResponse ActualizarStockIngreso(TransactionEntityRequest<articulo_stock> entidad);
        TransactionResponse ActualizarStockSalida(TransactionEntityRequest<articulo_stock> entidad);
        IEnumerable<articulo_kardex> Kardex(articulo_stock entidad);
        byte[] KardexByte(articulo_kardex_filter cabecera, IEnumerable<articulo_kardex> detalle, Stream sfile);
    }
}

