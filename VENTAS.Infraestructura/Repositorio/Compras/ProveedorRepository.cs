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

    public class ProveedorRepository : IProveedorRepository
    {

        public TransactionResponse Insertar(TransactionEntityRequest<proveedor> entidad)
        {
            var response = new TransactionResponse() { StateResult = false };
            var sqlAdapter = new SqlAdapter();
            try
            {


                var result = sqlAdapter.ExecuteQuery("USP_INS_PROVEEDOR",
                                        entidad.Data.ID_PROVEEDOR,
                                        entidad.Data.NOMBRE,
                                        entidad.Data.NUMERO_DOCUMENTO,
                                        entidad.Data.DIRECCION,
                                        entidad.Data.TELEFONO,
                                        entidad.Data.EMAIL,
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

        public TransactionResponse Actualizar(TransactionEntityRequest<proveedor> entidad)
        {
            var response = new TransactionResponse() { StateResult = false };
            var sqlAdapter = new SqlAdapter();
            try
            {


                var result = sqlAdapter.ExecuteQuery("USP_UPD_PROVEEDOR",
                                        entidad.Data.ID_PROVEEDOR,
                                        entidad.Data.NOMBRE,
                                        entidad.Data.NUMERO_DOCUMENTO,
                                        entidad.Data.DIRECCION,
                                        entidad.Data.TELEFONO,
                                        entidad.Data.EMAIL,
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

        public TransactionResponse Eliminar(TransactionEntityRequest<proveedor> entidad)
        {
            var response = new TransactionResponse() { StateResult = false };
            var sqlAdapter = new SqlAdapter();
            try
            {

                var result = sqlAdapter.ExecuteQuery("USP_DEL_PROVEEDOR",
                                        entidad.Data.ID_PROVEEDOR,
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

        public ResultEntityResponse<proveedor> Dar(proveedor entidad)
        {
            var response = new ResultEntityResponse<proveedor>();
            try
            {
                var data = new SqlAdapter().Dar<proveedor>("USP_SEL_PROVEEDOR", entidad.ID_PROVEEDOR);

                response.Data = data;
            }
            catch (Exception ex)
            {
                response.SetError();
                ex.WriteLogExeption();

            }
            return response;
        }

        public ResultEntityResponse<IEnumerable<proveedor>> Listar(proveedor entidad)
        {
            var response = new ResultEntityResponse<IEnumerable<proveedor>>();
            try
            {
                var data = new SqlAdapter().Listar<proveedor>("USP_SEL_PROVEEDOR_LISTAR",
                                        entidad.NOMBRE,
                                        entidad.NUMERO_DOCUMENTO,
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
        public ResultEntityResponse<IEnumerable<proveedor>> ListarAutocomplete(proveedor entidad)
        {
            var response = new ResultEntityResponse<IEnumerable<proveedor>>();
            try
            {
                var data = new SqlAdapter().Listar<proveedor>("USP_SEL_PROVEEDOR_LISTAR_AUTOCOMPLETE", entidad.NOMBRE);

                response.Data = data;
            }
            catch (Exception ex)
            {
                response.SetError();
                ex.WriteLogExeption();

            }
            return response;
        }

        public PaginadoResponse<proveedor> ListarPaginado(PaginadoRequest<proveedor> entidad)
        {
            var response = new PaginadoResponse<proveedor>() { StateResult = true };
            try
            {
                var result = new SqlAdapter().Paginar<proveedor>("USP_SEL_PROVEEDOR_PAGINAR",
                                        entidad.Data.NOMBRE,
                                        entidad.Data.NUMERO_DOCUMENTO,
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

        public string Validar(proveedor entidad)
        {
            string response = "";
            try
            {
                var data = new SqlAdapter().DarScalar<string>("USP_SEL_PROVEEDOR_VALIDAR", entidad.ID_PROVEEDOR, entidad.NOMBRE, entidad.NUMERO_DOCUMENTO);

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

