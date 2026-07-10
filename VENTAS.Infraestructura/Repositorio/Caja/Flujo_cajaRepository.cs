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

    public class Flujo_cajaRepository : IFlujo_cajaRepository
    {

        public bool Insertar(flujo_caja entidad)
        {
            var response = false;
            var sqlAdapter = new SqlAdapter();
            try
            {
                var result = sqlAdapter.ExecuteQuery("USP_INS_FLUJO_CAJA",
                                        entidad.ID_FLUJO_CAJA,
                                        entidad.ID_SUCURSAL,
                                        entidad.ID_TIPO_OPERACION,
                                        entidad.ID_OPERACION,
                                        entidad.FECHA_CAJA,
                                        entidad.DESCRIPCION,
                                        entidad.MONTO_ENTRADA,
                                        entidad.MONTO_SALIDA,
                                        entidad.USUARIO_REGISTRO,
                                        entidad.NRO_PAGO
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

        public bool Actualizar(flujo_caja entidad)
        {
            var response = false;
            var sqlAdapter = new SqlAdapter();
            try
            {

                var result = sqlAdapter.ExecuteQuery("USP_UPD_FLUJO_CAJA",
                                            entidad.ID_FLUJO_CAJA,
                                            entidad.FECHA_CAJA,
                                            entidad.DESCRIPCION,
                                            entidad.MONTO_ENTRADA,
                                            entidad.MONTO_SALIDA,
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

        public bool Eliminar(flujo_caja entidad)
        {
            var response = false;
            var sqlAdapter = new SqlAdapter();
            try
            {

                var result = sqlAdapter.ExecuteQuery("USP_DEL_FLUJO_CAJA",
                                        entidad.ID_FLUJO_CAJA,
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

        public ResultEntityResponse<flujo_caja> Dar(flujo_caja entidad)
        {
            var response = new ResultEntityResponse<flujo_caja>();
            try
            {
                var data = new SqlAdapter().Dar<flujo_caja>("USP_SEL_FLUJO_CAJA",
                                        entidad.ID_FLUJO_CAJA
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

        public ResultEntityResponse<IEnumerable<flujo_caja_listar>> Listar(flujo_caja_listar entidad)
        {
            var response = new ResultEntityResponse<IEnumerable<flujo_caja_listar>>();
            try
            {
                var data = new SqlAdapter().Listar<flujo_caja_listar>("USP_SEL_FLUJO_CAJA_LISTAR",
                                        entidad.ID_SUCURSAL,
                                        entidad.DESCRIPCION,
                                        entidad.ID_TIPO_FLUJO,
                                        entidad.ID_TIPO_OPERACION,
                                        entidad.FECHA_CAJA == null ? null : entidad.FECHA_CAJA.Value.ToString("yyyyMMdd")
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

        public PaginadoResponse<flujo_caja_listar> ListarPaginado(PaginadoRequest<flujo_caja_listar> entidad)
        {
            var response = new PaginadoResponse<flujo_caja_listar>() { StateResult = true };
            try
            {
                var result = new SqlAdapter().Paginar<flujo_caja_listar>("USP_SEL_FLUJO_CAJA_PAGINAR",
                                        entidad.Data.ID_SUCURSAL,
                                        entidad.Data.DESCRIPCION,
                                        entidad.Data.ID_TIPO_FLUJO,
                                        entidad.Data.ID_TIPO_OPERACION,
                                        entidad.Data.FECHA_CAJA == null ? null : entidad.Data.FECHA_CAJA.Value.ToString("yyyyMMdd"),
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

        public ResultEntityResponse<flujo_caja_dar> DarFlujoDiarioTotal(flujo_caja entidad)
        {
            var response = new ResultEntityResponse<flujo_caja_dar>();
            try
            {
                var data = new SqlAdapter().Dar<flujo_caja_dar>("USP_SEL_FLUJO_CAJA_DIARIO_TOTAL", entidad.ID_SUCURSAL, entidad.FECHA_CAJA);

                response.Data = data;
            }
            catch (Exception ex)
            {
                response.SetError();
                ex.WriteLogExeption();

            }
            return response;
        }

        public ResultEntityResponse<IEnumerable<flujo_caja_ventas_contado>> VentasContado(flujo_caja_listar entidad)
        {
            var response = new ResultEntityResponse<IEnumerable<flujo_caja_ventas_contado>>();
            try
            {
                var data = new SqlAdapter().Listar<flujo_caja_ventas_contado>("USP_SEL_FLUJO_CAJA_VENTAS_CONTADO",
                                        entidad.ID_SUCURSAL,
                                        entidad.FECHA_CAJA == null ? DateTime.Now.ToString("yyyyMMdd") : entidad.FECHA_CAJA.Value.ToString("yyyyMMdd")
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
        public ResultEntityResponse<IEnumerable<flujo_caja_ventas_contado>> VentasContadoEfectivo(flujo_caja_listar entidad)
        {
            var response = new ResultEntityResponse<IEnumerable<flujo_caja_ventas_contado>>();
            try
            {
                var data = new SqlAdapter().Listar<flujo_caja_ventas_contado>("USP_SEL_FLUJO_CAJA_VENTAS_CONTADO_EFECTIVO",
                                        entidad.ID_SUCURSAL,
                                        entidad.FECHA_CAJA == null ? DateTime.Now.ToString("yyyyMMdd") : entidad.FECHA_CAJA.Value.ToString("yyyyMMdd")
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
        public ResultEntityResponse<IEnumerable<flujo_caja_ventas_contado>> VentasContadoOtros(flujo_caja_listar entidad)
        {
            var response = new ResultEntityResponse<IEnumerable<flujo_caja_ventas_contado>>();
            try
            {
                var data = new SqlAdapter().Listar<flujo_caja_ventas_contado>("USP_SEL_FLUJO_CAJA_VENTAS_CONTADO_OTROS",
                                        entidad.ID_SUCURSAL,
                                        entidad.FECHA_CAJA == null ? DateTime.Now.ToString("yyyyMMdd") : entidad.FECHA_CAJA.Value.ToString("yyyyMMdd")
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
        public ResultEntityResponse<IEnumerable<flujo_caja_amortizaciones>> Amortizaciones(flujo_caja_listar entidad)
        {
            var response = new ResultEntityResponse<IEnumerable<flujo_caja_amortizaciones>>();
            try
            {
                var data = new SqlAdapter().Listar<flujo_caja_amortizaciones>("USP_SEL_FLUJO_CAJA_VENTAS_AMORTIZACION",
                                        entidad.ID_SUCURSAL,
                                        entidad.FECHA_CAJA == null ? DateTime.Now.ToString("yyyyMMdd") : entidad.FECHA_CAJA.Value.ToString("yyyyMMdd")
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
        public ResultEntityResponse<IEnumerable<flujo_caja_amortizaciones>> AmortizacionesDepositos(flujo_caja_listar entidad)
        {
            var response = new ResultEntityResponse<IEnumerable<flujo_caja_amortizaciones>>();
            try
            {
                var data = new SqlAdapter().Listar<flujo_caja_amortizaciones>("USP_SEL_FLUJO_CAJA_VENTAS_AMORTIZACION_DEPOSITO",
                                        entidad.ID_SUCURSAL,
                                        entidad.FECHA_CAJA == null ? DateTime.Now.ToString("yyyyMMdd") : entidad.FECHA_CAJA.Value.ToString("yyyyMMdd")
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
        public ResultEntityResponse<IEnumerable<flujo_caja_ventas_credito>> VentasCredito(flujo_caja_listar entidad)
        {
            var response = new ResultEntityResponse<IEnumerable<flujo_caja_ventas_credito>>();
            try
            {
                var data = new SqlAdapter().Listar<flujo_caja_ventas_credito>("USP_SEL_FLUJO_CAJA_VENTAS_CREDITO",
                                        entidad.ID_SUCURSAL,
                                        entidad.FECHA_CAJA == null ? DateTime.Now.ToString("yyyyMMdd") : entidad.FECHA_CAJA.Value.ToString("yyyyMMdd")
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
        public ResultEntityResponse<IEnumerable<flujo_caja_listar>> OtrasOperaciones(flujo_caja_listar entidad)
        {
            var response = new ResultEntityResponse<IEnumerable<flujo_caja_listar>>();
            try
            {
                var data = new SqlAdapter().Listar<flujo_caja_listar>("USP_SEL_FLUJO_CAJA_OTRAS_OPERACIONES",
                                        entidad.ID_SUCURSAL,
                                        entidad.FECHA_CAJA == null ? DateTime.Now.ToString("yyyyMMdd") : entidad.FECHA_CAJA.Value.ToString("yyyyMMdd")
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

