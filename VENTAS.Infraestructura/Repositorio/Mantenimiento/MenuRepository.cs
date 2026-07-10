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

    public class MenuRepository : IMenuRepository
    {

        public TransactionResponse Insertar(TransactionEntityRequest<menu> entidad)
        {
            var response = new TransactionResponse() { StateResult = false };
            var sqlAdapter = new SqlAdapter();
            try
            {


                var result = sqlAdapter.ExecuteQuery("USP_INS_MENU",
                                        entidad.Data.ID_MENU,
                                        entidad.Data.ID_MENU_PADRE,
                                        entidad.Data.NOMBRE,
                                        entidad.Data.URL,
                                        entidad.Data.NIVEL,
                                        entidad.Data.ORDEN,
                                        entidad.Data.ICONO,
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

        public TransactionResponse Actualizar(TransactionEntityRequest<menu> entidad)
        {
            var response = new TransactionResponse() { StateResult = false };
            var sqlAdapter = new SqlAdapter();
            try
            {


                var id = sqlAdapter.ExecuteQuery("USP_UPD_MENU",
                                        entidad.Data.ID_MENU,
                                        entidad.Data.ID_MENU_PADRE,
                                        entidad.Data.NOMBRE,
                                        entidad.Data.URL,
                                        entidad.Data.NIVEL,
                                        entidad.Data.ORDEN,
                                        entidad.Data.ICONO,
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

        public TransactionResponse Eliminar(TransactionEntityRequest<menu> entidad)
        {
            var response = new TransactionResponse() { StateResult = false };
            var sqlAdapter = new SqlAdapter();
            try
            {

                var id = sqlAdapter.ExecuteQueryTransaction("USP_DEL_MENU",
                                        entidad.Data.ID_MENU,
                                        entidad.Data.ID_MENU_PADRE,
                                        entidad.Data.NOMBRE,
                                        entidad.Data.URL,
                                        entidad.Data.NIVEL,
                                        entidad.Data.ORDEN,
                                        entidad.Data.ICONO,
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

        public menu Dar(menu entidad)
        {
            var response = new menu();
            try
            {
                var data = new SqlAdapter().Dar<menu>("USP_SEL_MENU",
                                        entidad.ID_MENU,
                                        entidad.ID_MENU_PADRE,
                                        entidad.NOMBRE,
                                        entidad.URL,
                                        entidad.NIVEL,
                                        entidad.ORDEN,
                                        entidad.ICONO,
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

        public IEnumerable<menu> Listar(menu entidad)
        {
            IEnumerable<menu> response = null;
            try
            {
                var data = new SqlAdapter().Listar<menu>("USP_SEL_MENU_LISTAR",
                                        entidad.ID_MENU_PADRE,
                                        entidad.NOMBRE,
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

        public PaginadoResponse<menu> ListarPaginado(PaginadoRequest<menu> entidad)
        {
            var response = new PaginadoResponse<menu>() { StateResult = true };
            try
            {
                var result = new SqlAdapter().Paginar<menu>("USP_SEL_MENU_PAGINAR",
                                        entidad.Data.ID_MENU,
                                        entidad.Data.ID_MENU_PADRE,
                                        entidad.Data.NOMBRE,
                                        entidad.Data.URL,
                                        entidad.Data.NIVEL,
                                        entidad.Data.ORDEN,
                                        entidad.Data.ICONO,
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

