using System;
using System.Data;
using System.Data.SqlClient;
using System.Collections.Generic;
using System.Linq;
using VENTAS.Dominio.Entidades;
using VENTAS.Dominio.EntidadesTransaccionales;
using VENTAS.Infraestructura.Dao;
using VENTAS.Infraestructura.Helper;
using VENTAS.Dominio.Interfaces;


namespace VENTAS.Infraestructura.Repositorio
{

    public class UsuarioRepository : IUsuarioRepository
    {

        public TransactionResponse Insertar(TransactionEntityRequest<usuario> entidad)
        {
            var response = new TransactionResponse() { StateResult = false };
            var sqlAdapter = new SqlAdapter();
            try
            {


                var result = sqlAdapter.ExecuteQuery("USP_INS_USUARIO",
                                        entidad.Data.ID_USUARIO,
                                        entidad.Data.ID_PERSONA,
                                        entidad.Data.ID_ROL,
                                        entidad.Data.USUARIO,
                                        entidad.Data.CONTRASENIA,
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
        public bool InsertarSucursal(usuario_sucursal entidad)
        {
            bool response = false;
            var sqlAdapter = new SqlAdapter();
            try
            {


                var result = sqlAdapter.ExecuteQuery("USP_INS_USUARIO_SUCURSAL",
                                        entidad.ID_USUARIO_SUCURSAL,
                                        entidad.ID_USUARIO,
                                        entidad.ID_SUCURSAL,
                                        entidad.PRINCIPAL,
                                        entidad.USUARIO_REGISTRO
                );

                if (result > 0)
                {
                    response = true;
                }


            }
            catch (Exception ex)
            {
                response = false;
                ex.WriteLogExeption();
            }
            return response;
        }
        public bool ActualizarSucursal(usuario_sucursal entidad)
        {
            bool response = false;
            var sqlAdapter = new SqlAdapter();
            try
            {

                var result = sqlAdapter.ExecuteQuery("USP_UPD_USUARIO_SUCURSAL",
                                        entidad.ID_USUARIO_SUCURSAL,
                                        entidad.ID_USUARIO,
                                        entidad.PRINCIPAL,
                                        entidad.ESTADO,
                                        entidad.USUARIO_REGISTRO
                );

                if (result > 0)
                {
                    response = true;
                }




            }
            catch (Exception ex)
            {
                response = false;
                ex.WriteLogExeption();
            }
            return response;
        }
        public bool InsertarMenu(usuario_sucursal_menu entidad)
        {
            bool response = false;
            var sqlAdapter = new SqlAdapter();
            try
            {
                var result = sqlAdapter.ExecuteQuery("USP_INS_USUARIO_SUCURSAL_MENU",
                                        entidad.ID_USUARIO_SUCURSAL,
                                        entidad.ID_MENU,
                                        entidad.ESTADO,
                                        entidad.USUARIO_CREACION
                );


                if (result > 0)
                {
                    response = true;
                }


            }
            catch (Exception ex)
            {
                response = false;
                ex.WriteLogExeption();
            }
            return response;
        }
        public TransactionResponse Actualizar(TransactionEntityRequest<usuario> entidad)
        {
            var response = new TransactionResponse() { StateResult = false };
            var sqlAdapter = new SqlAdapter();
            try
            {


                var result = sqlAdapter.ExecuteQuery("USP_UPD_USUARIO",
                                        entidad.Data.ID_USUARIO,
                                        entidad.Data.ID_PERSONA,
                                        entidad.Data.ID_ROL,
                                        entidad.Data.ESTADO,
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

        public TransactionResponse Eliminar(TransactionEntityRequest<usuario> entidad)
        {
            var response = new TransactionResponse() { StateResult = false };
            var sqlAdapter = new SqlAdapter();
            try
            {

                var id = sqlAdapter.ExecuteQuery("USP_DEL_USUARIO",
                                        entidad.Data.ID_USUARIO,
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

        public usuario Dar(usuario entidad)
        {
            var response = new usuario();
            try
            {
                var data = new SqlAdapter().Dar<usuario>("USP_SEL_USUARIO",
                                        entidad.ID_USUARIO,
                                        entidad.ID_PERSONA,
                                        entidad.USUARIO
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

        public PaginadoResponse<usuario_listar> ListarPaginado(PaginadoRequest<usuario_listar> entidad)
        {
            var response = new PaginadoResponse<usuario_listar>() { StateResult = true };
            try
            {
                var result = new SqlAdapter().Paginar<usuario_listar>("USP_SEL_USUARIO_PAGINAR",
                                        entidad.Data.USUARIO,
                                        entidad.Data.NOMBRES,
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
        public IEnumerable<usuario_listar> Listar(usuario_listar entidad)
        {
            IEnumerable<usuario_listar> response = null;
            try
            {
                response = new SqlAdapter().Listar<usuario_listar>("USP_SEL_USUARIO_LISTAR", entidad.USUARIO,
                                        entidad.NOMBRES,
                                        entidad.NUMERO_DOCUMENTO,
                                        entidad.ESTADO);
            }
            catch (Exception ex)
            {
                ex.WriteLogExeption();
                throw ex;

            }
            return response;
        }
        public usuario Autenticar(usuario entidad)
        {
            usuario response = null;
            try
            {
                response = new SqlAdapter().Dar<usuario>("USP_SEL_USUARIO_AUTENTICAR", entidad.USUARIO, entidad.CONTRASENIA);

            }
            catch (Exception ex)
            {
                ex.WriteLogExeption();
                throw ex;
            }
            return response;
        }
        public IEnumerable<usuario_sucursal_autenticar> SucursalesAutenticar(usuario entidad)
        {
            IEnumerable<usuario_sucursal_autenticar> response = null;
            try
            {
                response = new SqlAdapter().Listar<usuario_sucursal_autenticar>("USP_SEL_USUARIO_SUCURSAL_AUTENTICAR", entidad.ID_USUARIO);
            }
            catch (Exception ex)
            {
                ex.WriteLogExeption();
                throw ex;

            }
            return response;
        }
        public IEnumerable<usuario_sucursal_listar> SucursalesListar(usuario entidad)
        {
            IEnumerable<usuario_sucursal_listar> response = null;
            try
            {
                response = new SqlAdapter().Listar<usuario_sucursal_listar>("USP_SEL_USUARIO_SUCURSAL_LISTAR", entidad.ID_USUARIO);
            }
            catch (Exception ex)
            {
                ex.WriteLogExeption();
                throw ex;

            }
            return response;
        }
        public IEnumerable<menu> MenuAutenticar(usuario_sucursal entidad)
        {
            IEnumerable<menu> response = null;
            try
            {
                response = new SqlAdapter().Listar<menu>("USP_SEL_USUARIO_MENU_AUTENTICAR", entidad.ID_USUARIO_SUCURSAL);

            }
            catch (Exception ex)
            {
                ex.WriteLogExeption();
                throw ex;

            }
            return response;
        }
        public IEnumerable<menu> MenuListar(usuario_sucursal entidad)
        {
            IEnumerable<menu> response = null;
            try
            {
                response = new SqlAdapter().Listar<menu>("USP_SEL_USUARIO_MENU_LISTAR", entidad.ID_USUARIO_SUCURSAL);

            }
            catch (Exception ex)
            {
                ex.WriteLogExeption();
                throw ex;

            }
            return response;
        }
        public bool ValidarNombreUsuario(usuario entidad)
        {
            bool response;
            try
            {
                var data = new SqlAdapter().DarScalar<int>("USP_SEL_USUARIO_VALIDAR_NOMBRE_USUARIO",
                                        entidad.USUARIO
                                    );

                response = data == 0;
            }
            catch (Exception ex)
            {
                ex.WriteLogExeption();
                throw ex;

            }
            return response;
        }

        public TransactionResponse CambiarContrasenia(TransactionEntityRequest<usuario> entidad)
        {
            var response = new TransactionResponse() { StateResult = false };
            var sqlAdapter = new SqlAdapter();
            try
            {

                var result = sqlAdapter.ExecuteQuery("USP_UPD_USUARIO_CAMBIAR_CONTRASENIA",
                                        entidad.UsuarioId,
                                        entidad.Data.CONTRASENIA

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
    }
}

