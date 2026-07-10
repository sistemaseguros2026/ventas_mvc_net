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
		
		public class Tipo_operacionRepository:ITipo_operacionRepository
		{
			
			public TransactionResponse Insertar(TransactionEntityRequest<tipo_operacion> entidad)
			{
				var response = new TransactionResponse() { StateResult = false };
				var sqlAdapter = new SqlAdapter();
				try
				{

					
					var result = sqlAdapter.ExecuteQuery("USP_INS_TIPO_OPERACION",
											entidad.Data.ID_TIPO_OPERACION,
											entidad.Data.ID_TIPO_FLUJO,
											entidad.Data.NOMBRE,
											entidad.Data.DESCRIPCION,
											entidad.Data.FECHA_REGISTRO,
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

           public TransactionResponse Actualizar(TransactionEntityRequest<tipo_operacion> entidad)
			{
				var response = new TransactionResponse() { StateResult = false };
				var sqlAdapter = new SqlAdapter();
				try
				{

					
					var id = sqlAdapter.ExecuteQuery("USP_UPD_TIPO_OPERACION",
											entidad.Data.ID_TIPO_OPERACION,
											entidad.Data.ID_TIPO_FLUJO,
											entidad.Data.NOMBRE,
											entidad.Data.DESCRIPCION,
											entidad.Data.FECHA_REGISTRO,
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

           public TransactionResponse Eliminar(TransactionEntityRequest<tipo_operacion> entidad)
			{
				var response = new TransactionResponse() { StateResult = false };
				var sqlAdapter = new SqlAdapter();
				try
				{

					var id = sqlAdapter.ExecuteQueryTransaction("USP_DEL_TIPO_OPERACION",
											entidad.Data.ID_TIPO_OPERACION,
											entidad.Data.ID_TIPO_FLUJO,
											entidad.Data.NOMBRE,
											entidad.Data.DESCRIPCION,
											entidad.Data.FECHA_REGISTRO,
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

            public ResultEntityResponse<tipo_operacion> Dar(tipo_operacion entidad)
			{
				var response = new ResultEntityResponse<tipo_operacion>();
				try
				{
					var data = new SqlAdapter().Dar<tipo_operacion>("USP_SEL_TIPO_OPERACION",
											entidad.ID_TIPO_OPERACION,
											entidad.ID_TIPO_FLUJO,
											entidad.NOMBRE,
											entidad.DESCRIPCION,
											entidad.FECHA_REGISTRO,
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

			public ResultEntityResponse<IEnumerable<tipo_operacion>> Listar(tipo_operacion entidad)
			{
				var response = new ResultEntityResponse<IEnumerable<tipo_operacion>>();
				try
				{
					var data = new SqlAdapter().Listar<tipo_operacion>("USP_SEL_TIPO_OPERACION_LISTAR",
											entidad.ID_TIPO_FLUJO,
											entidad.NOMBRE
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
				
			public PaginadoResponse<tipo_operacion> ListarPaginado(PaginadoRequest<tipo_operacion> entidad)
			{
				var response = new PaginadoResponse<tipo_operacion>() { StateResult = true };
				try
				{
					var result = new SqlAdapter().Paginar<tipo_operacion>("USP_SEL_TIPO_OPERACION_PAGINAR",
											entidad.Data.ID_TIPO_OPERACION,
											entidad.Data.ID_TIPO_FLUJO,
											entidad.Data.NOMBRE,
											entidad.Data.DESCRIPCION,
											entidad.Data.FECHA_REGISTRO,
											entidad.Data.ESTADO,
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
			
		}
	}
	
