using System.Collections.Generic;
using VENTAS.Dominio.EntidadesTransaccionales;
using VENTAS.Dominio.Entidades;

namespace VENTAS.Servicio.Interfaces
{

    public interface ITrasladoService
    {

        #region SALIDA
        ResultEntityResponse<traslado_listar> SalidaDar(traslado data);
        PaginadoResponse<traslado_listar> SalidaListarPaginado(PaginadoRequest<traslado_filtro> filtro);
        ResultEntityResponse<bool> SalidaValidaNumeroGuia(traslado data);
        ResultEntityResponse<venta_listar> SalidaValidaNumeroVenta(traslado data);

        TransactionEntityResponse<traslado_registrar> TrasladoInsert(TransactionEntityRequest<traslado_registrar> entidad);
        TransactionEntityResponse<traslado_registrar> TrasladoUpdate(TransactionEntityRequest<traslado_registrar> entidad);
        TransactionEntityResponse<traslado_registrar> TrasladoDelete(TransactionEntityRequest<traslado_registrar> entidad);
        TransactionEntityResponse<traslado_registrar> TrasladoEntrega(TransactionEntityRequest<traslado_registrar> entidad);
        #endregion


        #region INGRESO

        ResultEntityResponse<traslado_listar> IngresoDar(traslado data);
        PaginadoResponse<traslado_listar> IngresoListarPaginado(PaginadoRequest<traslado_filtro> filtro);

        TransactionEntityResponse<traslado_registrar> TrasladoIngresoUpdate(TransactionEntityRequest<traslado_registrar> entidad);

        TransactionEntityResponse<traslado_registrar> TrasladoIngresoDelete(TransactionEntityRequest<traslado_registrar> entidad);
        #endregion

        #region REPORTE
        ResultEntityResponse<guia_remision> GetDatosGuiaRemision(traslado data);

        #endregion
    }
}

