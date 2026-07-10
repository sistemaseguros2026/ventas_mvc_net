using System;
using System.Collections.Generic;
using VENTAS.Dominio.Entidades;
using VENTAS.Dominio.EntidadesTransaccionales;
using VENTAS.Infraestructura.Dao;
using VENTAS.Infraestructura.Helper;
using VENTAS.Dominio.Interfaces;

namespace VENTAS.Infraestructura.Repositorio
{

    public class IngresoRepository : IIngresoRepository
    {
        public TransactionResponse Insertar(TransactionEntityRequest<ingreso_registrar> entidad)
        {
            var response = new TransactionResponse() { StateResult = false };
            var sqlAdapter = new SqlAdapter();
            try
            {
                var result = sqlAdapter.ExecuteQuery("USP_INS_INGRESO",
                                        entidad.Data.ID_INGRESO,
                                        entidad.Data.ID_SUCURSAL,
                                        entidad.Data.ID_PROVEEDOR,
                                        entidad.Data.ID_TIPO_COMPROBANTE,
                                        entidad.Data.SERIE_COMPROBANTE,
                                        entidad.Data.NUMERO_COMPROBANTE,
                                        entidad.Data.FECHA_INGRESO,
                                        entidad.Data.IMPUESTO,
                                        entidad.Data.TOTAL,
                                        entidad.UsuarioId,
                                        entidad.Data.DESCUENTO,
                                        entidad.Data.FECHA_COMPRA,
                                        entidad.Data.ESTADO_INGRESO,
                                        entidad.Data.ID_TIPO_MONEDA,
                                        entidad.Data.ID_FORMA_PAGO_COMPRA,
                                        entidad.Data.TIPO_CAMBIO,
                                        entidad.Data.TOTAL_SOLES,
                                        entidad.Data.TOTAL_GASTO
                );

                if (result > 0)
                {
                    response.StateResult = true;
                    response.Data = result.ToString();

                }

            }
            catch (Exception ex)
            {
                response.SetError();
                ex.WriteLogExeption();
            }
            return response;
        }
        public TransactionResponse Actualizar(TransactionEntityRequest<ingreso_registrar> entidad)
        {
            var response = new TransactionResponse() { StateResult = false };
            var sqlAdapter = new SqlAdapter();
            try
            {
                var result = sqlAdapter.ExecuteQuery("USP_UPD_INGRESO",
                                        entidad.Data.ID_INGRESO,
                                        entidad.Data.ID_PROVEEDOR,
                                        entidad.Data.ID_TIPO_COMPROBANTE,
                                        entidad.Data.SERIE_COMPROBANTE,
                                        entidad.Data.NUMERO_COMPROBANTE,
                                        entidad.Data.FECHA_INGRESO,
                                        entidad.Data.IMPUESTO,
                                        entidad.Data.TOTAL,
                                        entidad.UsuarioId,
                                        entidad.Data.DESCUENTO,
                                        entidad.Data.FECHA_COMPRA,
                                        entidad.Data.ESTADO_INGRESO,
                                        entidad.Data.ID_TIPO_MONEDA,
                                        entidad.Data.ID_FORMA_PAGO_COMPRA,
                                        entidad.Data.TIPO_CAMBIO,
                                        entidad.Data.TOTAL_SOLES,
                                        entidad.Data.TOTAL_GASTO
            );

                if (result > 0)
                {
                    response.StateResult = true;


                }
            }
            catch (Exception ex)
            {
                response.SetError();
                ex.WriteLogExeption();
            }
            return response;
        }
        public TransactionResponse Eliminar(TransactionEntityRequest<ingreso_registrar> entidad)
        {
            var response = new TransactionResponse() { StateResult = false };
            var sqlAdapter = new SqlAdapter();
            try
            {

                var result = sqlAdapter.ExecuteQuery("USP_DEL_INGRESO",
                                        entidad.Data.ID_INGRESO,
                                        entidad.UsuarioId
            );

                if (result > 0)
                {
                    response.StateResult = true;


                }


            }
            catch (Exception ex)
            {
                response.SetError();
                ex.WriteLogExeption();
            }
            return response;
        }
        public ingreso_dar Dar(ingreso entidad)
        {
            var response = new ingreso_dar();
            try
            {
                var data = new SqlAdapter().Dar<ingreso_dar>("USP_SEL_INGRESO", entidad.ID_INGRESO, entidad.ID_SUCURSAL);

                response = data;
            }
            catch (Exception ex)
            {
                ex.WriteLogExeption();
                throw ex;

            }
            return response;
        }
        public IEnumerable<ingreso_listar> Listar(ingreso_listar entidad)
        {
            IEnumerable<ingreso_listar> response = null;
            try
            {
                var data = new SqlAdapter().Listar<ingreso_listar>("USP_SEL_INGRESO_LISTAR",
                                        entidad.ID_SUCURSAL,
                                        entidad.ID_PROVEEDOR_NOMBRE,
                                        entidad.ID_TIPO_COMPROBANTE,
                                        entidad.SERIE_COMPROBANTE,
                                        entidad.NUMERO_COMPROBANTE,
                                        entidad.FECHA_INGRESO
                                    );

                response = data;
            }
            catch (Exception ex)
            {
                ex.WriteLogExeption();
                throw ex;

            }
            return response;
        }
        public PaginadoResponse<ingreso_listar> ListarPaginado(PaginadoRequest<ingreso_listar> entidad)
        {
            var response = new PaginadoResponse<ingreso_listar>() { StateResult = true };
            try
            {
                var result = new SqlAdapter().Paginar<ingreso_listar>("USP_SEL_INGRESO_PAGINAR",
                                        entidad.Data.ID_SUCURSAL,
                                        entidad.Data.ID_PROVEEDOR_NOMBRE,
                                        entidad.Data.ID_TIPO_COMPROBANTE,
                                        entidad.Data.SERIE_COMPROBANTE,
                                        entidad.Data.NUMERO_COMPROBANTE,
                                        entidad.Data.FECHA_INGRESO,
                                    entidad.PageNumber, entidad.PageSize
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
        public PaginadoResponse<articulo_stock_listar> ArticuloListarPaginado(PaginadoRequest<articulo_stock_listar> entidad)
        {
            var response = new PaginadoResponse<articulo_stock_listar>() { StateResult = true };
            try
            {
                var result = new SqlAdapter().Paginar<articulo_stock_listar>("USP_SEL_INGRESO_ARTICULO_STOCK_PAGINAR",
                                        entidad.Data.NOMBRE, entidad.Data.ID_SUCURSAL, entidad.PageNumber, entidad.PageSize
                );

                response.Data = result;

            }
            catch (Exception ex)
            {
                response.SetError();
                ex.WriteLogExeption();

            }
            return response;
        }
    }
}

