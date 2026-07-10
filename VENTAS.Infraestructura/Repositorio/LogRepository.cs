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

    public class LogRepository : ILogRepository
    {

        public TransactionResponse Insertar(TransactionEntityRequest<log> entidad)
        {
            var response = new TransactionResponse() { StateResult = false };
            var sqlAdapter = new SqlAdapter();
            try
            {


                var result = sqlAdapter.ExecuteQuery("USP_INS_LOG",
                                        entidad.Data.ID_LOG,
                                        entidad.Data.ID_USUARIO,
                                        entidad.Data.ACCION,
                                        entidad.Data.TABLA,
                                        entidad.Data.DATOS_ACTUAL,
                                        entidad.Data.DATOS_ANTERIOR,
                                        entidad.Data.ESTADO,
                                        entidad.UsuarioId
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

        public TransactionResponse Actualizar(TransactionEntityRequest<log> entidad)
        {
            var response = new TransactionResponse() { StateResult = false };
            var sqlAdapter = new SqlAdapter();
            try
            {


                var id = sqlAdapter.ExecuteQuery("USP_UPD_LOG",
                                        entidad.Data.ID_LOG,
                                        entidad.Data.ID_USUARIO,
                                        entidad.Data.ACCION,
                                        entidad.Data.TABLA,
                                        entidad.Data.DATOS_ACTUAL,
                                        entidad.Data.DATOS_ANTERIOR,
                                        entidad.Data.ESTADO,
                                    entidad.UsuarioId
            );

                bool idResult = Convert.ToBoolean(id);
                if (idResult)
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

        public TransactionResponse Eliminar(TransactionEntityRequest<log> entidad)
        {
            var response = new TransactionResponse() { StateResult = false };
            var sqlAdapter = new SqlAdapter();
            try
            {

                var id = sqlAdapter.ExecuteQueryTransaction("USP_DEL_LOG",
                                        entidad.Data.ID_LOG,
                                        entidad.Data.ID_USUARIO,
                                        entidad.Data.ACCION,
                                        entidad.Data.TABLA,
                                        entidad.Data.DATOS_ACTUAL,
                                        entidad.Data.DATOS_ANTERIOR,
                                        entidad.Data.ESTADO,
                                    entidad.UsuarioId
            );

                bool idResult = Convert.ToBoolean(id);
                if (idResult)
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

        public ResultEntityResponse<log> Dar(log entidad)
        {
            var response = new ResultEntityResponse<log>();
            try
            {
                var data = new SqlAdapter().Dar<log>("USP_SEL_LOG",
                                        entidad.ID_LOG,
                                        entidad.ID_USUARIO,
                                        entidad.ACCION,
                                        entidad.TABLA,
                                        entidad.DATOS_ACTUAL,
                                        entidad.DATOS_ANTERIOR,
                                        entidad.ESTADO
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

        public ResultEntityResponse<IEnumerable<log>> Listar(log entidad)
        {
            var response = new ResultEntityResponse<IEnumerable<log>>();
            try
            {
                var data = new SqlAdapter().Listar<log>("USP_SEL_LOG_LISTAR",
                                        entidad.ID_LOG,
                                        entidad.ID_USUARIO,
                                        entidad.ACCION,
                                        entidad.TABLA,
                                        entidad.DATOS_ACTUAL,
                                        entidad.DATOS_ANTERIOR,
                                        entidad.ESTADO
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

        public PaginadoResponse<log> ListarPaginado(PaginadoRequest<log> entidad)
        {
            var response = new PaginadoResponse<log>() { StateResult = true };
            try
            {
                var result = new SqlAdapter().Paginar<log>("USP_SEL_LOG_PAGINAR",
                                        entidad.Data.ID_LOG,
                                        entidad.Data.ID_USUARIO,
                                        entidad.Data.ACCION,
                                        entidad.Data.TABLA,
                                        entidad.Data.DATOS_ACTUAL,
                                        entidad.Data.DATOS_ANTERIOR,
                                        entidad.Data.ESTADO,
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

        public int ExsiteRegistroReferencia(string tabla, string id_registro)
        {
            int existeReferencia = 0;
            var sqlAdapter = new SqlAdapter();
            try
            {
                existeReferencia = sqlAdapter.DarScalar<int>("USP_SEL_ID_REGISTRO_REFERENCIA", tabla, id_registro);


            }
            catch (Exception ex)
            {
                ex.WriteLogExeption();

            }
            return existeReferencia;
        }
    }
}

