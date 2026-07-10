using System;
using System.Data;
using System.Data.SqlClient;
using System.Collections.Generic;
using VENTAS.Dominio.Entidades;
using VENTAS.Dominio.EntidadesTransaccionales;
using VENTAS.Infraestructura.Dao;
using VENTAS.Infraestructura.Helper;
using VENTAS.Dominio.Interfaces;

namespace VENTAS.Infraestructura.Repositorio
{

    public class CreditoRepository : ICreditoRepository
    {

        public ResultEntityResponse<IEnumerable<venta_forma_pago>> ListarPagos(venta entidad)
        {
            var response = new ResultEntityResponse<IEnumerable<venta_forma_pago>>();
            try
            {
                var data = new SqlAdapter().Listar<venta_forma_pago>("USP_SEL_VENTA_FORMA_PAGO_LISTAR",entidad.ID_VENTA);

                response.Data = data;
            }
            catch (Exception ex)
            {
                response.SetError();
                ex.WriteLogExeption();

            }
            return response;
        }

        public ResultEntityResponse<IEnumerable<venta_listar>> Listar(venta_listar entidad)
        {
            var response = new ResultEntityResponse<IEnumerable<venta_listar>>();
            try
            {
                var data = new SqlAdapter().Listar<venta_listar>("USP_SEL_VENTA_CREDITO_LISTAR",
                                        entidad.ID_SUCURSAL,
                                        entidad.ID_TIPO_COMPROBANTE_VENTA,
                                        entidad.NUMERO_PEDIDO,
                                        entidad.SERIE_COMPROBANTE,
                                        entidad.NUMERO_COMPROBANTE,
                                        entidad.FECHA_VENTA
                                    );

                response.Data = data;
            }
            catch (Exception ex)
            {
                response.SetError();
                ex.WriteLogExeption();

            }
            return response;
        }

        public PaginadoResponse<venta_listar> ListarPaginado(PaginadoRequest<venta_listar> entidad)
        {
            var response = new PaginadoResponse<venta_listar>() { StateResult = true };
            try
            {
                var result = new SqlAdapter().Paginar<venta_listar>("USP_SEL_VENTA_CREDITO_PAGINAR",
                                        entidad.Data.ID_SUCURSAL,
                                        entidad.Data.ID_TIPO_COMPROBANTE_VENTA,
                                        entidad.Data.NUMERO_PEDIDO,
                                        entidad.Data.SERIE_COMPROBANTE,
                                        entidad.Data.NUMERO_COMPROBANTE,
                                        entidad.Data.FECHA_VENTA,
                                        entidad.Data.ESTADO_PAGO,
                                        entidad.PageNumber, entidad.PageSize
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


        public ResultEntityResponse<IEnumerable<venta_listar>> ListarCreditosPorCobrar(venta_listar entidad)
        {
            var response = new ResultEntityResponse<IEnumerable<venta_listar>>();
            try
            {
                var data = new SqlAdapter().Listar<venta_listar>("USP_SEL_CREDITO_POR_COBRAR_LISTAR",
                                        entidad.ID_SUCURSAL,
                                        entidad.CLIENTE_NOMBRE
                                    );

                response.Data = data;
            }
            catch (Exception ex)
            {
                response.SetError();
                ex.WriteLogExeption();

            }
            return response;
        }
        public ResultEntityResponse<IEnumerable<venta_listar>> ListarCreditosPorCobrarDetalle(venta_listar entidad)
        {
            var response = new ResultEntityResponse<IEnumerable<venta_listar>>();
            try
            {
                var data = new SqlAdapter().Listar<venta_listar>("USP_SEL_CREDITO_POR_COBRAR_LISTAR_DETALLE",
                                        entidad.ID_SUCURSAL,
                                        entidad.CLIENTE_NOMBRE,
                                        entidad.ID_CLIENTE
                                    );

                response.Data = data;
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

