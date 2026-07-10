using System;
using System.Collections.Generic;
using VENTAS.Dominio.Entidades;
using VENTAS.Dominio.EntidadesTransaccionales;
using VENTAS.Infraestructura.Dao;
using VENTAS.Infraestructura.Helper;
using VENTAS.Dominio.Interfaces;

namespace VENTAS.Infraestructura.Repositorio
{

    public class Ingreso_detalleRepository : IIngreso_detalleRepository
    {

        public bool Insertar(ingreso_detalle_registrar entidad)
        {
            bool response = false;
            var sqlAdapter = new SqlAdapter();
            try
            {
                var result = sqlAdapter.ExecuteQuery("USP_INS_INGRESO_DETALLE",
                                        entidad.ID_INGRESO_DETALLE,
                                        entidad.ID_INGRESO,
                                        entidad.ID_SUCURSAL,
                                        entidad.ID_ARTICULO,
                                        entidad.STOCK_INGRESO,
                                        entidad.STOCK_ACTUAL,
                                        entidad.PRECIO_COMPRA,
                                        entidad.ID_ARTICULO_STOCK,
                                        entidad.STOCK_TOTAL,
                                        entidad.STOCK_MINIMO,
                                        entidad.PRECIO_VENTA_PUBLICO,
                                        entidad.PRECIO_VENTA_DISTRIBUIDOR,
                                        entidad.PRECIO_VENTA_CREDITO,
                                        entidad.USUARIO_REGISTRO,
                                        entidad.ORDEN
                );

                if (result > 0)
                {
                    response = true;


                }

            }
            catch (Exception ex)
            {
                ex.WriteLogExeption();
                throw;
            }
            return response;
        }
        public bool Actualizar(ingreso_detalle_registrar entidad)
        {
            bool response = false;
            var sqlAdapter = new SqlAdapter();
            try
            {
                var result = sqlAdapter.ExecuteQuery("USP_UPD_INGRESO_DETALLE",
                                       entidad.ID_INGRESO_DETALLE,
                                        entidad.ID_INGRESO,
                                        entidad.ID_SUCURSAL,
                                        entidad.ID_ARTICULO,
                                        entidad.STOCK_INGRESO,
                                        entidad.STOCK_ACTUAL,
                                        entidad.PRECIO_COMPRA,

                                        entidad.ID_ARTICULO_STOCK,
                                        entidad.STOCK_TOTAL,
                                        entidad.STOCK_MINIMO,
                                        entidad.PRECIO_VENTA_PUBLICO,
                                        entidad.PRECIO_VENTA_DISTRIBUIDOR,
                                        entidad.PRECIO_VENTA_CREDITO,
                                        entidad.USUARIO_REGISTRO
                                        ,entidad.ORDEN
            );

                if (result > 0)
                {
                    response = true;


                }


            }
            catch (Exception ex)
            {
                ex.WriteLogExeption();
                throw;
            }
            return response;
        }

        public bool Eliminar(ingreso_detalle entidad)
        {
            
            bool response = false;
            var sqlAdapter = new SqlAdapter();
            try
            {
                var result = sqlAdapter.ExecuteQuery("USP_DEL_INGRESO_DETALLE",
                                       entidad.ID_INGRESO_DETALLE,
                                        entidad.USUARIO_REGISTRO
            );

                if (result > 0)
                {
                    response = true;


                }


            }
            catch (Exception ex)
            {
                ex.WriteLogExeption();
                throw;
            }
            return response;
        }

        public ingreso_detalle Dar(ingreso_detalle entidad)
        {
            var response = new ingreso_detalle();
            try
            {
                var data = new SqlAdapter().Dar<ingreso_detalle>("USP_SEL_INGRESO_DETALLE", entidad.ID_INGRESO);

                response = data;
            }
            catch (Exception ex)
            {
                ex.WriteLogExeption();
                throw ex;

            }
            return response;
        }

        public IEnumerable<ingreso_detalle_listar> Listar(ingreso entidad)
        {
            IEnumerable<ingreso_detalle_listar> response = null;
            try
            {
                var data = new SqlAdapter().Listar<ingreso_detalle_listar>("USP_SEL_INGRESO_DETALLE_LISTAR", entidad.ID_INGRESO);

                response = data;
            }
            catch (Exception ex)
            {
                ex.WriteLogExeption();
                throw ex;

            }
            return response;
        }

        public PaginadoResponse<ingreso_detalle> ListarPaginado(PaginadoRequest<ingreso_detalle> entidad)
        {
            var response = new PaginadoResponse<ingreso_detalle>() { StateResult = true };
            try
            {
                var result = new SqlAdapter().Paginar<ingreso_detalle>("USP_SEL_INGRESO_DETALLE_PAGINAR",
                                        entidad.Data.ID_INGRESO_DETALLE,
                                        entidad.Data.ID_INGRESO,
                                        entidad.Data.ID_ARTICULO,
                                        entidad.Data.STOCK_INGRESO,
                                        entidad.Data.STOCK_ACTUAL,
                                        entidad.Data.PRECIO_COMPRA,
                                        entidad.Data.ESTADO,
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

    }
}

