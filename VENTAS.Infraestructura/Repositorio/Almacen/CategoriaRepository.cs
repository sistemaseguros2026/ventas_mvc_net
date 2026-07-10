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

    public class CategoriaRepository : ICategoriaRepository
    {

        public TransactionResponse Insertar(TransactionEntityRequest<categoria> entidad)
        {
            var response = new TransactionResponse() { StateResult = false };
            var sqlAdapter = new SqlAdapter();
            try
            {


                var result = sqlAdapter.ExecuteQuery("USP_INS_CATEGORIA",
                                        //entidad.Data.ID_CATEGORIA,
                                        entidad.Data.NOMBRE,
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

        public TransactionResponse Actualizar(TransactionEntityRequest<categoria> entidad)
        {
            var response = new TransactionResponse() { StateResult = false };
            var sqlAdapter = new SqlAdapter();
            try
            {


                var result = sqlAdapter.ExecuteQuery("USP_UPD_CATEGORIA",
                                        entidad.Data.ID_CATEGORIA,
                                        entidad.Data.NOMBRE,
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

        public TransactionResponse Eliminar(TransactionEntityRequest<categoria> entidad)
        {
            var response = new TransactionResponse() { StateResult = false };
            var sqlAdapter = new SqlAdapter();
            try
            {

                var result = sqlAdapter.ExecuteQuery("USP_DEL_CATEGORIA",
                                        entidad.Data.ID_CATEGORIA,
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

        public ResultEntityResponse<categoria> Dar(categoria entidad)
        {
            var response = new ResultEntityResponse<categoria>();
            try
            {
                var data = new SqlAdapter().Dar<categoria>("USP_SEL_CATEGORIA",entidad.ID_CATEGORIA);

                response.Data = data;
            }
            catch (Exception ex)
            {
                response.SetError();
                ex.WriteLogExeption();

            }
            return response;
        }

        public ResultEntityResponse<IEnumerable<categoria_listar>> Listar(categoria entidad)
        {
            var response = new ResultEntityResponse<IEnumerable<categoria_listar>>();
            try
            {
                var data = new SqlAdapter().Listar<categoria_listar>("USP_SEL_CATEGORIA_LISTAR",
                                        entidad.NOMBRE,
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

        public PaginadoResponse<categoria_listar> ListarPaginado(PaginadoRequest<categoria> entidad)
        {
            var response = new PaginadoResponse<categoria_listar>() { StateResult = true };
            try
            {
                var result = new SqlAdapter().Paginar<categoria_listar>("USP_SEL_CATEGORIA_PAGINAR",
                                        entidad.Data.NOMBRE,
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

        public string Validar(categoria entidad)
        {
            string response = "";
            try
            {
                var data = new SqlAdapter().DarScalar<string>("USP_SEL_CATEGORIA_VALIDAR", entidad.ID_CATEGORIA, entidad.NOMBRE);

                response = data;
            }
            catch (Exception ex)
            {
                ex.WriteLogExeption();
                throw ex;

            }
            return response;
        }

    }
}

