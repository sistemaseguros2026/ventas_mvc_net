using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using VENTAS.Dominio.Entidades;
using VENTAS.Dominio.EntidadesTransaccionales;
using VENTAS.Infraestructura.Dao;
using VENTAS.Infraestructura.Helper;
using VENTAS.Dominio.Interfaces;

namespace VENTAS.Infraestructura.Repositorio
{

    public class TrasladoRepository : ITrasladoRepository
    {

        public IEnumerable<traslado_detalle_registrar> DetalleListar(traslado data)
        {
            IEnumerable<traslado_detalle_registrar> response = null;
            try
            {
                var result = new SqlAdapter().Listar<traslado_detalle_registrar>("USP_SEL_TRASLADO_DETALLE_LISTAR", data.ID_TRASLADO);

                response = result;
            }
            catch (Exception ex)
            {
                ex.WriteLogExeption();
            }
            return response;
        }
        #region SALIDA
        #region  LISTAR/OBTENER
        public traslado_listar SalidaDar(traslado data)
        {
            var response = new traslado_listar();
            try
            {
                var result = new SqlAdapter().Dar<traslado_listar>("USP_SEL_TRASLADO_SALIDA", data.ID_TRASLADO);

                response = result;
            }
            catch (Exception ex)
            {
                ex.WriteLogExeption();
            }
            return response;
        }
        public PaginadoResponse<traslado_listar> SalidaListarPaginado(PaginadoRequest<traslado_filtro> filtro)
        {
            var response = new PaginadoResponse<traslado_listar>() { StateResult = true };
            try
            {
                var result = new SqlAdapter().Paginar<traslado_listar>("USP_SEL_TRASLADO_SALIDA_PAGINAR",
                                        filtro.Data.ID_SUCURSAL,
                                        filtro.Data.FILTRO,
                                        filtro.Data.FECHA_FILTRO,
                                        filtro.PageNumber,
                                        filtro.PageSize
                );

                response.Data = result;

            }
            catch (Exception ex)
            {
                response.StateResult = false;
                ex.WriteLogExeption();

            }
            return response;
        }
        public bool SalidaValidaNumeroGuia(traslado data)
        {
            var response = false;
            try
            {
                var result = new SqlAdapter().DarScalar<int>("USP_SEL_TRASLADO_SALIDA_VALIDA_NUMERO_GUIA",
                                        data.ID_SUCURSAL,
                                        data.SERIE_COMPROBANTE,
                                        data.NUMERO_COMPROBANTE,
                                        data.ID_TRASLADO
                );

                response = result <= 0;

            }
            catch (Exception ex)
            {
                ex.WriteLogExeption();

            }
            return response;
        }
        public bool SalidaValidaNumeroVenta(traslado data)
        {
            var response = false;
            try
            {
                var result = new SqlAdapter().DarScalar<bool>("USP_SEL_TRASLADO_SALIDA_VALIDA_NUMERO_VENTA",
                                        data.ID_SUCURSAL,
                                        data.SERIE_COMPROBANTE,
                                        data.NUMERO_COMPROBANTE,
                                        data.ID_TRASLADO
                );

                response = result;

            }
            catch (Exception ex)
            {
                ex.WriteLogExeption();

            }
            return response;
        }
        public venta_listar SalidaVenta(traslado data)
        {
            var response = new venta_listar();
            try
            {
                var result = new SqlAdapter().Dar<venta_listar>("USP_SEL_TRASLADO_SALIDA_VENTA", data.ID_SUCURSAL,
                                        data.SERIE_COMPROBANTE,
                                        data.NUMERO_COMPROBANTE);

                response = result;
            }
            catch (Exception ex)
            {
                ex.WriteLogExeption();
            }
            return response;
        }
        #endregion
        #region  INSERT/UPDATE/DELETE
        public bool Insertar(TransactionEntityRequest<traslado_registrar> entidad)
        {
            var response = false;
            var sqlAdapter = new SqlAdapter();
            try
            {

                var id = sqlAdapter.ExecuteQuery("USP_INS_TRASLADO",
                                        entidad.Data.ID_TRASLADO,
                                        entidad.Data.ID_SUCURSAL,
                                        entidad.Data.ID_TIPO_TRASLADO,
                                        entidad.Data.ID_MODALIDAD_TRASLADO,
                                        entidad.Data.ID_TIPO_COMPROBANTE_TRASLADO,
                                        entidad.Data.ID_MOTIVO_TRASLADO,
                                        entidad.Data.SERIE_COMPROBANTE,
                                        entidad.Data.NUMERO_COMPROBANTE,
                                        entidad.Data.FECHA_EMISION,
                                        entidad.Data.FECHA_TRASLADO,
                                        entidad.Data.FECHA_INGRESO,
                                        entidad.Data.ID_CLIENTE,
                                        entidad.Data.PARTIDA_DIRECCION,
                                        entidad.Data.PARTIDA_UBIGEO,
                                        entidad.Data.LLEGADA_DIRECCION,
                                        entidad.Data.LLEGADA_UBIGEO,
                                        entidad.Data.TRANSPORTE_PLACA,
                                        entidad.Data.TRANSPORTE_LICENCIA,
                                        entidad.Data.TRANSPORTE_CERTIFICADO,
                                        entidad.Data.TRANSPORTE_RUC,
                                        entidad.Data.TRANSPORTE_NOMBRE,
                                        entidad.Data.PESO,
                                        entidad.Data.BULTOS,
                                        entidad.Data.OBSERVACIONES,
                                        entidad.Data.ID_TRASLADO_SALIDA,
                                        entidad.Data.ID_VENTA,
                                        entidad.Data.ID_TRASLADO_ESTADO,
                                        entidad.Data.IMAGEN,
                                        entidad.UsuarioId
                );

                response = id > 0;

            }
            catch (Exception ex)
            {
                ex.WriteLogExeption();
            }
            return response;
        }
        public bool Actualizar(TransactionEntityRequest<traslado_registrar> entidad)
        {
            var response = false;
            var sqlAdapter = new SqlAdapter();
            try
            {


                var id = sqlAdapter.ExecuteQuery("USP_UPD_TRASLADO",
                                        entidad.Data.ID_TRASLADO,
                                        entidad.Data.ID_SUCURSAL,
                                        entidad.Data.ID_TIPO_TRASLADO,
                                        entidad.Data.ID_MODALIDAD_TRASLADO,
                                        entidad.Data.ID_TIPO_COMPROBANTE_TRASLADO,
                                        entidad.Data.ID_MOTIVO_TRASLADO,
                                        entidad.Data.SERIE_COMPROBANTE,
                                        entidad.Data.NUMERO_COMPROBANTE,
                                        entidad.Data.FECHA_EMISION,
                                        entidad.Data.FECHA_TRASLADO,
                                        entidad.Data.FECHA_INGRESO,
                                        entidad.Data.ID_CLIENTE,
                                        entidad.Data.PARTIDA_DIRECCION,
                                        entidad.Data.PARTIDA_UBIGEO,
                                        entidad.Data.LLEGADA_DIRECCION,
                                        entidad.Data.LLEGADA_UBIGEO,
                                        entidad.Data.TRANSPORTE_PLACA,
                                        entidad.Data.TRANSPORTE_LICENCIA,
                                        entidad.Data.TRANSPORTE_CERTIFICADO,
                                        entidad.Data.TRANSPORTE_RUC,
                                        entidad.Data.TRANSPORTE_NOMBRE,
                                        entidad.Data.PESO,
                                        entidad.Data.BULTOS,
                                        entidad.Data.OBSERVACIONES,
                                        entidad.Data.ID_TRASLADO_SALIDA,
                                        entidad.Data.ID_VENTA,
                                        entidad.Data.ID_TRASLADO_ESTADO,
                                        entidad.Data.IMAGEN,
                                        entidad.UsuarioId
            );

                response = id > 0;


            }
            catch (Exception ex)
            {
                ex.WriteLogExeption();
            }
            return response;
        }
        public bool ActualizarIngreso(TransactionEntityRequest<traslado_registrar> entidad)
        {
            var response = false;
            var sqlAdapter = new SqlAdapter();
            try
            {


                var id = sqlAdapter.ExecuteQuery("USP_UPD_TRASLADO_INGRESO",
                                        entidad.Data.ID_TRASLADO,
                                        entidad.Data.FECHA_INGRESO,
                                        entidad.Data.PESO,
                                        entidad.Data.BULTOS,
                                        entidad.Data.OBSERVACIONES,
                                        entidad.Data.ID_TRASLADO_ESTADO,
                                        entidad.Data.ID_TRASLADO_SALIDA,
                                        entidad.UsuarioId
            );

                response = id > 0;


            }
            catch (Exception ex)
            {
                ex.WriteLogExeption();
            }
            return response;
        }
        public bool Eliminar(TransactionEntityRequest<traslado_registrar> entidad)
        {
            var response = false;
            var sqlAdapter = new SqlAdapter();
            try
            {


                var id = sqlAdapter.ExecuteQuery("USP_DEL_TRASLADO",
                                        entidad.Data.ID_TRASLADO,
                                        entidad.Data.ELIMINAR_SUSTENTO,
                                        entidad.UsuarioId
            );

                response = id > 0;


            }
            catch (Exception ex)
            {
                ex.WriteLogExeption();
            }
            return response;
        }
        public bool Entregado(TransactionEntityRequest<traslado_registrar> entidad)
        {
            var response = false;
            var sqlAdapter = new SqlAdapter();
            try
            {


                var id = sqlAdapter.ExecuteQuery("USP_DEL_TRASLADO_SALIDA_ENTREGADO",
                                        entidad.Data.ID_TRASLADO,
                                        entidad.UsuarioId
            );

                response = id > 0;


            }
            catch (Exception ex)
            {
                ex.WriteLogExeption();
            }
            return response;
        }
        public bool DetalleInsertar(TransactionEntityRequest<traslado_detalle> entidad)
        {
            var response = false;
            var sqlAdapter = new SqlAdapter();
            try
            {


                var id = sqlAdapter.ExecuteQuery("USP_INS_TRASLADO_DETALLE",
                                        entidad.Data.ID_TRASLADO_DETALLE,
                                        entidad.Data.ID_TRASLADO,
                                        entidad.Data.ID_ARTICULO,
                                        entidad.Data.DETALLE,
                                        entidad.Data.CANTIDAD,
                                        entidad.Data.PRECIO_UNITARIO,
                                        entidad.Data.PESO,
                                        entidad.UsuarioId,
                                        entidad.Data.ORDEN
                );

                response = id > 0;


            }
            catch (Exception ex)
            {
                ex.WriteLogExeption();
            }
            return response;
        }
        
        public bool DetalleActualizar(TransactionEntityRequest<traslado_detalle> entidad)
        {
            var response = false;
            var sqlAdapter = new SqlAdapter();
            try
            {


                var id = sqlAdapter.ExecuteQuery("USP_UPD_TRASLADO_DETALLE",
                                                entidad.Data.ID_TRASLADO_DETALLE,
                                                entidad.Data.ID_ARTICULO,
                                                entidad.Data.DETALLE,
                                                entidad.Data.CANTIDAD,
                                                entidad.Data.PRECIO_UNITARIO,
                                                entidad.Data.PESO,
                                                entidad.UsuarioId,
                                                entidad.Data.ORDEN
                                            );

                response = id > 0;


            }
            catch (Exception ex)
            {
                ex.WriteLogExeption();
            }
            return response;
        }
        public bool DetalleEliminar(TransactionEntityRequest<traslado_detalle> entidad)
        {
            var response = false;
            var sqlAdapter = new SqlAdapter();
            try
            {


                var id = sqlAdapter.ExecuteQuery("USP_DEL_TRASLADO_DETALLE",
                                                entidad.Data.ID_TRASLADO,
                                                entidad.Data.ID_TRASLADO_DETALLE,
                                                entidad.UsuarioId
                                                );

                response = id > 0;


            }
            catch (Exception ex)
            {
                ex.WriteLogExeption();
            }
            return response;
        }
        #endregion

        #endregion

        #region INGRESO
        #region  LISTAR/OBTENER
        public traslado_listar IngresoDar(traslado data)
        {
            var response = new traslado_listar();
            try
            {
                var result = new SqlAdapter().Dar<traslado_listar>("USP_SEL_TRASLADO_INGRESO", data.ID_TRASLADO);

                response = result;
            }
            catch (Exception ex)
            {
                ex.WriteLogExeption();
            }
            return response;
        }
        public traslado_listar DestinoDar(traslado data)
        {
            var response = new traslado_listar();
            try
            {
                var result = new SqlAdapter().Dar<traslado_listar>("USP_SEL_TRASLADO_VALIDA_DESTINO_INSERT", data.ID_TRASLADO_SALIDA,data.ID_SUCURSAL);

                response = result;
            }
            catch (Exception ex)
            {
                ex.WriteLogExeption();
            }
            return response;
        }
        public PaginadoResponse<traslado_listar> IngresoListarPaginado(PaginadoRequest<traslado_filtro> filtro)
        {
            var response = new PaginadoResponse<traslado_listar>() { StateResult = true };
            try
            {
                var result = new SqlAdapter().Paginar<traslado_listar>("USP_SEL_TRASLADO_INGRESO_PAGINAR",
                                        filtro.Data.ID_SUCURSAL,
                                        filtro.Data.FILTRO,
                                        filtro.Data.FECHA_FILTRO,
                                        filtro.PageNumber,
                                        filtro.PageSize
                );

                response.Data = result;

            }
            catch (Exception ex)
            {
                response.StateResult = false;
                ex.WriteLogExeption();

            }
            return response;
        }

        #endregion
        #endregion

        #region REPORTE    
        public async Task<guia_remision_cabecera> GuiaRemisionCabecera(traslado data)
        {
            var response = new guia_remision_cabecera();
            try
            {
                var result = new SqlAdapter().Dar<guia_remision_cabecera>("USP_RPT_GUIA_REMISION_CABECERA", data.ID_TRASLADO);

                response = result;
            }
            catch (Exception ex)
            {
                ex.WriteLogExeption();
            }
            return await Task.FromResult(response);
        }
        public async Task<IEnumerable<traslado_detalle_registrar>> GuiaRemisionDetalle(traslado data)
        {
            IEnumerable<traslado_detalle_registrar> response = null;
            try
            {
                var result = new SqlAdapter().Listar<traslado_detalle_registrar>("USP_RPT_GUIA_REMISION_DETALLE", data.ID_TRASLADO);

                response = result;
            }
            catch (Exception ex)
            {
                ex.WriteLogExeption();
            }
            return await Task.FromResult(response);
        }
        #endregion
    }
}

