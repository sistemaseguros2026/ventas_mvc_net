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

    public class PersonaRepository : IPersonaRepository
    {

        public TransactionResponse Insertar(persona entidad)
        {
            var response = new TransactionResponse() { StateResult = false };
            var sqlAdapter = new SqlAdapter();
            try
            {


                var result = sqlAdapter.ExecuteQuery("USP_INS_PERSONA",
                                        entidad.ID_PERSONA,
                                        entidad.ID_TIPO_PERSONA,
                                        entidad.ID_TIPO_DOCUMENTO,
                                        entidad.NUMERO_DOCUMENTO,
                                        entidad.NOMBRES,
                                        entidad.APELLIDO_PATERNO,
                                        entidad.APELLIDO_MATERNO,
                                        entidad.SEXO,
                                        entidad.FECHA_NACIMIENTO,
                                        entidad.DIRECCION,
                                        entidad.TELEFONO,
                                        entidad.CELULAR,
                                        entidad.EMAIL,
                                        //entidad.CON_NEGOCIO,
                                        //entidad.CON_NEGOCIO_RUC,
                                        //entidad.CON_NEGOCIO_NOMBRE,
                                        entidad.USUARIO_CREACION,
                                        entidad.VALIDADO_RENIEC,
                                        entidad.ID_VENDEDOR_SUCURSAL,
                                        entidad.ID_CLASIFICACION_CLIENTE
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

        public TransactionResponse Actualizar(TransactionEntityRequest<persona> entidad)
        {
            var response = new TransactionResponse() { StateResult = false };
            var sqlAdapter = new SqlAdapter();
            try
            {


                var id = sqlAdapter.ExecuteQuery("USP_UPD_PERSONA",
                                        entidad.Data.ID_PERSONA,
                                        entidad.Data.ID_TIPO_PERSONA,
                                        entidad.Data.ID_TIPO_DOCUMENTO,
                                        entidad.Data.NUMERO_DOCUMENTO,
                                        entidad.Data.NOMBRES,
                                        entidad.Data.APELLIDO_PATERNO,
                                        entidad.Data.APELLIDO_MATERNO,
                                        entidad.Data.SEXO,
                                        entidad.Data.FECHA_NACIMIENTO,
                                        entidad.Data.DIRECCION,
                                        entidad.Data.TELEFONO,
                                        entidad.Data.CELULAR,
                                        entidad.Data.EMAIL,
                                        //entidad.Data.CON_NEGOCIO,
                                        //entidad.Data.CON_NEGOCIO_RUC,
                                        //entidad.Data.CON_NEGOCIO_NOMBRE,
                                        entidad.UsuarioId,
                                        entidad.Data.VALIDADO_RENIEC,
                                        entidad.Data.ID_VENDEDOR_SUCURSAL,
                                        entidad.Data.ID_CLASIFICACION_CLIENTE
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

        public TransactionResponse Eliminar(TransactionEntityRequest<persona> entidad)
        {
            var response = new TransactionResponse() { StateResult = false };
            var sqlAdapter = new SqlAdapter();
            try
            {

                var id = sqlAdapter.ExecuteQuery("USP_DEL_PERSONA", entidad.Data.ID_PERSONA, entidad.UsuarioId);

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

        public persona_listar Dar(persona entidad)
        {
            persona_listar response = null;
            try
            {
                var data = new SqlAdapter().Dar<persona_listar>("USP_SEL_PERSONA", entidad.ID_PERSONA);

                response = data;
            }
            catch (Exception ex)
            {
                ex.WriteLogExeption();

            }
            return response;
        }
        public string Validar(persona entidad)
        {

            try
            {
                var response = new SqlAdapter().DarScalar<string>("USP_SEL_PERSONA_VALIDA_INSERT",
                                        entidad.ID_PERSONA,
                                        entidad.ID_TIPO_DOCUMENTO,
                                        entidad.NUMERO_DOCUMENTO
                                    //entidad.CON_NEGOCIO,
                                    //entidad.CON_NEGOCIO_RUC

                                    );


                return response;
            }
            catch (Exception ex)
            {
                ex.WriteLogExeption();
                throw;

            }

        }
        public ResultEntityResponse<IEnumerable<persona_domicilio>> ListarDomicilio(persona entidad)
        {
            var response = new ResultEntityResponse<IEnumerable<persona_domicilio>>();
            try
            {
                var data = new SqlAdapter().Listar<persona_domicilio>("USP_SEL_PERSONA_DOMICILIO_LISTAR", entidad.ID_PERSONA);

                response.Data = data;
            }
            catch (Exception ex)
            {
                response.SetError();
                ex.WriteLogExeption();

            }
            return response;
        }

        public ResultEntityResponse<IEnumerable<persona_listar>> Listar(persona entidad)
        {
            var response = new ResultEntityResponse<IEnumerable<persona_listar>>();
            try
            {
                var data = new SqlAdapter().Listar<persona_listar>("USP_SEL_PERSONA_LISTAR", entidad.NOMBRES,
                                                                entidad.CODIGO_DEPARTAMENTO,
                                                                entidad.CODIGO_PROVINCIA,
                                                                entidad.CODIGO_DISTRITO,
                                                                entidad.ID_CLASIFICACION_CLIENTE);

                response.Data = data;
            }
            catch (Exception ex)
            {
                response.SetError();
                ex.WriteLogExeption();

            }
            return response;
        }

        public PaginadoResponse<persona_listar> ListarPaginado(PaginadoRequest<persona> entidad)
        {
            var response = new PaginadoResponse<persona_listar>() { StateResult = true };
            try
            {
                var result = new SqlAdapter().Paginar<persona_listar>("USP_SEL_PERSONA_PAGINAR",
                                                                entidad.Data.NOMBRES,
                                                                entidad.Data.CODIGO_DEPARTAMENTO,
                                                                entidad.Data.CODIGO_PROVINCIA,
                                                                entidad.Data.CODIGO_DISTRITO,
                                                                entidad.Data.ID_CLASIFICACION_CLIENTE,
                                                                entidad.PageNumber,
                                                                entidad.PageSize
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

        public TransactionResponse EmpleadoInsertar(persona_listar entidad)
        {
            var response = new TransactionResponse() { StateResult = false };
            var sqlAdapter = new SqlAdapter();
            try
            {


                var result = sqlAdapter.ExecuteQuery("USP_INS_EMPLEADO_SUCURSAL"
                                        , entidad.ID_EMPLEADO_SUCURSAL
                                        , entidad.ID_SUCURSAL
                                        , entidad.ID_CARGO
                                        , entidad.ID_PERSONA
                                        , entidad.ESTADO_EMPLEADO
                                        , entidad.NOMBRE_ALIAS
                                        , entidad.USUARIO_CREACION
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

        public TransactionResponse EmpleadoActualizar(TransactionEntityRequest<persona_listar> entidad)
        {
            var response = new TransactionResponse() { StateResult = false };
            var sqlAdapter = new SqlAdapter();
            try
            {


                var id = sqlAdapter.ExecuteQuery("USP_UPD_EMPLEADO_SUCURSAL"
                                         , entidad.Data.ID_EMPLEADO_SUCURSAL
                                         , entidad.Data.ID_SUCURSAL
                                         , entidad.Data.ID_CARGO
                                         , entidad.Data.ESTADO_EMPLEADO
                                         , entidad.Data.NOMBRE_ALIAS
                                        , entidad.UsuarioId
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

        public ResultEntityResponse<IEnumerable<empleado_sucursal_listar>> EmpleadoSucursalListar(empleado_sucursal_listar entidad)
        {
            var response = new ResultEntityResponse<IEnumerable<empleado_sucursal_listar>>();
            try
            {
                var data = new SqlAdapter().Listar<empleado_sucursal_listar>("USP_SEL_EMPLEADO_SUCURSAL_LISTAR", entidad.ID_PERSONA, entidad.ID_SUCURSAL);

                response.Data = data;
            }
            catch (Exception ex)
            {
                response.SetError();
                ex.WriteLogExeption();

            }
            return response;
        }

        public TransactionResponse DomicilioInsertar(persona_domicilio entidad)
        {
            var response = new TransactionResponse() { StateResult = false };
            var sqlAdapter = new SqlAdapter();
            try
            {


                var result = sqlAdapter.ExecuteQuery("USP_INS_PERSONA_DIRECCION",
                                        entidad.ID_PERSONA_DOMICILIO,
                                        entidad.ID_PERSONA,
                                        entidad.DIRECCION,
                                        entidad.UBIGEO,
                                        entidad.REFERENCIA,
                                        entidad.USUARIO_CREACION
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
        public TransactionResponse DomicilioEliminar(persona_domicilio entidad)
        {
            var response = new TransactionResponse() { StateResult = false };
            var sqlAdapter = new SqlAdapter();
            try
            {


                var result = sqlAdapter.ExecuteQuery("USP_DEL_PERSONA_DIRECCION",
                                        entidad.DIRECCION,
                                        entidad.USUARIO_CREACION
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

        public TransactionResponse ActualizarTipoCliente(TransactionEntityRequest<persona> entidad)
        {
            var response = new TransactionResponse() { StateResult = false };
            var sqlAdapter = new SqlAdapter();
            try
            {


                var id = sqlAdapter.ExecuteQuery("USP_UPD_PERSONA_TIPO_CLIENTE",
                                        entidad.Data.ID_PERSONA,
                                        entidad.Data.ID_TIPO_CLIENTE,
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

        public persona_listar PersonarReniec(persona entidad)
        {
            persona_listar response = null;
            try
            {
                var proxy = new ServiciosExternosProxy.ServiciosExternosClient();
                var personaReniec = proxy.BuscarPersonaReniec(entidad.NUMERO_DOCUMENTO);
                if (personaReniec != null)
                {
                    response = new persona_listar
                    {
                        NOMBRES = personaReniec.Nombres,
                        APELLIDO_PATERNO = personaReniec.ApellidoPaterno,
                        APELLIDO_MATERNO = personaReniec.ApellidoMaterno,
                        FECHA_NACIMIENTO = personaReniec.FecNacimiento,
                        PERSONA_FALLECIDA = (personaReniec.FecFallecimiento.ToString("dd/MM/yyyy") != "01/01/0001"),
                        SEXO = personaReniec.CodSexo,
                        DIRECCION = personaReniec.DirDomicilio,
                        VALIDADO_RENIEC = true
                        //UBIGEO = personaReniec.
                    };

                }

            }
            catch (Exception ex)
            {
                ex.WriteLogExeption();

            }
            return response;
        }
    }
}

