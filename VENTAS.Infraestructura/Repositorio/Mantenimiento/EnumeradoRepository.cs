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

    public class EnumeradoRepository : IEnumeradoRepository
    {

        public TransactionResponse Insertar(TransactionEntityRequest<enumerado> entidad)
        {
            var response = new TransactionResponse() { StateResult = false };
            var sqlAdapter = new SqlAdapter();
            try
            {


                var result = sqlAdapter.ExecuteQuery("USP_INS_ENUMERADO",
                                        entidad.Data.CODIGO_ENUMERADO,
                                        entidad.Data.VALOR_ENUMERADO,
                                        entidad.Data.TEXTO_ENUMERADO,
                                        entidad.Data.DESCRIPCION,
                                        entidad.Data.FECHA_INICIO,
                                        entidad.Data.FECHA_FIN,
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

        public TransactionResponse Actualizar(TransactionEntityRequest<enumerado> entidad)
        {
            var response = new TransactionResponse() { StateResult = false };
            var sqlAdapter = new SqlAdapter();
            try
            {


                var id = sqlAdapter.ExecuteQuery("USP_UPD_ENUMERADO",
                                        entidad.Data.CODIGO_ENUMERADO,
                                        entidad.Data.VALOR_ENUMERADO,
                                        entidad.Data.TEXTO_ENUMERADO,
                                        entidad.Data.DESCRIPCION,
                                        entidad.Data.FECHA_INICIO,
                                        entidad.Data.FECHA_FIN,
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

        public TransactionResponse Eliminar(TransactionEntityRequest<enumerado> entidad)
        {
            var response = new TransactionResponse() { StateResult = false };
            var sqlAdapter = new SqlAdapter();
            try
            {

                var id = sqlAdapter.ExecuteQueryTransaction("USP_DEL_ENUMERADO",
                                        
                                        entidad.Data.CODIGO_ENUMERADO,
                                        entidad.Data.VALOR_ENUMERADO,
                                        entidad.Data.TEXTO_ENUMERADO,
                                        entidad.Data.DESCRIPCION,
                                        entidad.Data.FECHA_INICIO,
                                        entidad.Data.FECHA_FIN,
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

        public ResultEntityResponse<enumerado> Dar(enumerado entidad)
        {
            var response = new ResultEntityResponse<enumerado>();
            try
            {
                var data = new SqlAdapter().Dar<enumerado>("USP_SEL_ENUMERADO",
                                        
                                        entidad.CODIGO_ENUMERADO,
                                        entidad.VALOR_ENUMERADO,
                                        entidad.TEXTO_ENUMERADO,
                                        entidad.DESCRIPCION,
                                        entidad.FECHA_INICIO,
                                        entidad.FECHA_FIN,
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

        public ResultEntityResponse<IEnumerable<enumerado>> Listar(enumerado entidad)
        {
            var response = new ResultEntityResponse<IEnumerable<enumerado>>();
            try
            {
                var data = new SqlAdapter().Listar<enumerado>("USP_SEL_ENUMERADO_LISTAR",
                                        entidad.CODIGO_ENUMERADO,
                                        entidad.TEXTO_ENUMERADO,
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
        public ResultEntityResponse<IEnumerable<bancos>> BancosListar()
        {
            var response = new ResultEntityResponse<IEnumerable<bancos>>();
            try
            {
                var data = new SqlAdapter().Listar<bancos>("USP_SEL_BANCOS");

                response.Data = data;
            }
            catch (Exception ex)
            {
                response.SetError();
                ex.WriteLogExeption();

            }
            return response;
        }

        public PaginadoResponse<enumerado> ListarPaginado(PaginadoRequest<enumerado> entidad)
        {
            var response = new PaginadoResponse<enumerado>() { StateResult = true };
            try
            {
                var result = new SqlAdapter().Paginar<enumerado>("USP_SEL_ENUMERADO_PAGINAR",
                                        entidad.Data.CODIGO_ENUMERADO,
                                        entidad.Data.VALOR_ENUMERADO,
                                        entidad.Data.TEXTO_ENUMERADO,
                                        entidad.Data.DESCRIPCION,
                                        entidad.Data.FECHA_INICIO,
                                        entidad.Data.FECHA_FIN,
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

    }
}

