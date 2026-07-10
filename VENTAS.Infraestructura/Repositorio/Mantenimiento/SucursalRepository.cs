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

    public class SucursalRepository : ISucursalRepository
    {

        public TransactionResponse Insertar(TransactionEntityRequest<sucursal> entidad)
        {
            var response = new TransactionResponse() { StateResult = false };
            var sqlAdapter = new SqlAdapter();
            try
            {


                var result = sqlAdapter.ExecuteQuery("USP_INS_SUCURSAL",
                                        entidad.Data.ID_SUCURSAL,
                                        entidad.Data.RAZON_SOCIAL,
                                        entidad.Data.RUC,
                                        entidad.Data.DIRECCION,
                                        entidad.Data.TELEFONO,
                                        entidad.Data.EMAIL,
                                        entidad.Data.ID_REPRESENTANTE,
                                        entidad.Data.LOGO,
                                        entidad.Data.IMPUESTO,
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

        public TransactionResponse Actualizar(TransactionEntityRequest<sucursal> entidad)
        {
            var response = new TransactionResponse() { StateResult = false };
            var sqlAdapter = new SqlAdapter();
            try
            {


                var result = sqlAdapter.ExecuteQuery("USP_UPD_SUCURSAL",
                                        entidad.Data.ID_SUCURSAL,
                                        entidad.Data.RAZON_SOCIAL,
                                        entidad.Data.RUC,
                                        entidad.Data.DIRECCION,
                                        entidad.Data.TELEFONO,
                                        entidad.Data.EMAIL,
                                        entidad.Data.ID_REPRESENTANTE,
                                        entidad.Data.LOGO,
                                        entidad.Data.IMPUESTO,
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

        public TransactionResponse Eliminar(TransactionEntityRequest<sucursal> entidad)
        {
            var response = new TransactionResponse() { StateResult = false };
            var sqlAdapter = new SqlAdapter();
            try
            {
                
                var result = sqlAdapter.ExecuteQuery("USP_DEL_SUCURSAL",
                                        entidad.Data.ID_SUCURSAL,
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

        public sucursal Dar(sucursal entidad)
        {
            var response = new sucursal();
            try
            {
                var data = new SqlAdapter().Dar<sucursal>("USP_SEL_SUCURSAL", entidad.ID_SUCURSAL);

                response = data;
            }
            catch (Exception ex)
            {
                ex.WriteLogExeption();
                throw ex;

            }
            return response;
        }

        public IEnumerable<sucursal> Listar(sucursal entidad)
        {
            IEnumerable<sucursal> response = null;
            try
            {
                var data = new SqlAdapter().Listar<sucursal>("USP_SEL_SUCURSAL_LISTAR",
                                        entidad.RAZON_SOCIAL,
                                        entidad.RUC,
                                        entidad.ESTADO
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

        public PaginadoResponse<sucursal> ListarPaginado(PaginadoRequest<sucursal> entidad)
        {
            var response = new PaginadoResponse<sucursal>() { StateResult = true };
            try
            {
                var result = new SqlAdapter().Paginar<sucursal>("USP_SEL_SUCURSAL_PAGINAR",
                                        entidad.Data.RAZON_SOCIAL,
                                        entidad.PageNumber,
                                        entidad.PageSize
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

        public string Validar(sucursal entidad)
        {
            string response = "";
            try
            {
                var data = new SqlAdapter().DarScalar<string>("USP_SEL_SUCURSAL_VALIDAR", entidad.ID_SUCURSAL, entidad.RAZON_SOCIAL, entidad.RUC);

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

