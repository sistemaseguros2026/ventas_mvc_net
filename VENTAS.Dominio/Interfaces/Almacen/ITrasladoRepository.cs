using System.Collections.Generic;
using System.Threading.Tasks;
using VENTAS.Dominio.Entidades;
using VENTAS.Dominio.EntidadesTransaccionales;

namespace VENTAS.Dominio.Interfaces
{

    public interface ITrasladoRepository
    {
        traslado_listar SalidaDar(traslado data);
        IEnumerable<traslado_detalle_registrar> DetalleListar(traslado data);
        #region SALIDA
        #region  LISTAR/OBTENER
        PaginadoResponse<traslado_listar> SalidaListarPaginado(PaginadoRequest<traslado_filtro> filtro);
        bool SalidaValidaNumeroGuia(traslado data);
        bool SalidaValidaNumeroVenta(traslado data);
        venta_listar SalidaVenta(traslado data);
        #endregion

        #region  INSERT/UPDATE/DELETE
        bool Insertar(TransactionEntityRequest<traslado_registrar> entidad);
        bool Actualizar(TransactionEntityRequest<traslado_registrar> entidad);
        bool Eliminar(TransactionEntityRequest<traslado_registrar> entidad);
        bool Entregado(TransactionEntityRequest<traslado_registrar> entidad);
        bool DetalleInsertar(TransactionEntityRequest<traslado_detalle> entidad);
        bool DetalleActualizar(TransactionEntityRequest<traslado_detalle> entidad);
        bool DetalleEliminar(TransactionEntityRequest<traslado_detalle> entidad);
        #endregion

        #endregion

        #region INGRESO
        #region LISTAR/OBTENER
        traslado_listar IngresoDar(traslado data);
        traslado_listar DestinoDar(traslado data);
        PaginadoResponse<traslado_listar> IngresoListarPaginado(PaginadoRequest<traslado_filtro> filtro);
        bool ActualizarIngreso(TransactionEntityRequest<traslado_registrar> entidad);

        #endregion

        #endregion

        #region GUIA REMISION

        Task<guia_remision_cabecera> GuiaRemisionCabecera(traslado data);
        Task<IEnumerable<traslado_detalle_registrar>> GuiaRemisionDetalle(traslado data);

        #endregion
    }
}

