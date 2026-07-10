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
		
		public class ClienteRepository:IClienteRepository
		{

            public TransactionResponse Insertar(TransactionEntityRequest<cliente_registrar> entidad)
			{
				var response = new TransactionResponse() { StateResult = false };
				var sqlAdapter = new SqlAdapter();
				try
				{

					
					var result = sqlAdapter.ExecuteQuery("USP_INS_CLIENTE",
											entidad.Data.ID_CLIENTE,
											entidad.Data.ID_PERSONA,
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

           public TransactionResponse Actualizar(TransactionEntityRequest<cliente> entidad)
			{
				var response = new TransactionResponse() { StateResult = false };
				var sqlAdapter = new SqlAdapter();
				try
				{

					
					var id = sqlAdapter.ExecuteQuery("USP_UPD_CLIENTE",
											entidad.Data.ID_CLIENTE,
											entidad.Data.ID_PERSONA,
											entidad.Data.USUARIO_REGISTRO,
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

           public TransactionResponse Eliminar(TransactionEntityRequest<cliente> entidad)
			{
				var response = new TransactionResponse() { StateResult = false };
				var sqlAdapter = new SqlAdapter();
				try
				{

					var id = sqlAdapter.ExecuteQueryTransaction("USP_DEL_CLIENTE",
											entidad.Data.ID_CLIENTE,
											entidad.Data.ID_PERSONA,
											entidad.Data.USUARIO_REGISTRO,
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

            public ResultEntityResponse<cliente> Dar(cliente entidad)
			{
				var response = new ResultEntityResponse<cliente>();
				try
				{
					var data = new SqlAdapter().Dar<cliente>("USP_SEL_CLIENTE",
											entidad.ID_CLIENTE,
											entidad.ID_PERSONA,
											entidad.USUARIO_REGISTRO,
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

			public ResultEntityResponse<IEnumerable<cliente>> Listar(cliente entidad)
			{
				var response = new ResultEntityResponse<IEnumerable<cliente>>();
				try
				{
					var data = new SqlAdapter().Listar<cliente>("USP_SEL_CLIENTE_LISTAR",
											entidad.ID_CLIENTE,
											entidad.ID_PERSONA,
											entidad.USUARIO_REGISTRO,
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

            public PaginadoResponse<cliente_registrar> ListarPaginado(PaginadoRequest<cliente_registrar> entidad)
			{
                var response = new PaginadoResponse<cliente_registrar>() { StateResult = true };
				try
				{
                    var result = new SqlAdapter().Paginar<cliente_registrar>("USP_SEL_CLIENTE_PAGINAR",
											entidad.Data.ID_TIPO_DOCUMENTO,
                                            entidad.Data.NUMERO_DOCUMENTO,
                                            entidad.Data.NOMBRES,
                                            entidad.Data.SEXO,
                                            entidad.Data.CELULAR,
                                            entidad.Data.EMAIL,
										entidad.PageNumber, entidad.PageSize
					);

					response.Data=result;

				}
				catch (Exception ex)
				{
                response.SetError();
                ex.WriteLogExeption();

				}
				return response;
			}
            public IEnumerable<cliente_registrar> ListarAutoComplete(cliente_registrar entidad)
            {
                IEnumerable<cliente_registrar> response = null;
                try
                {
                    var result = new SqlAdapter().Listar<cliente_registrar>("USP_SEL_CLIENTE_AUTOCOMPLETE",entidad.NOMBRES,entidad.ID_TIPO_DOCUMENTO);

                    response = result;

                }
                catch (Exception ex)
                {
                    ex.WriteLogExeption();

                }
                return response;
            }
		}
	}
	
