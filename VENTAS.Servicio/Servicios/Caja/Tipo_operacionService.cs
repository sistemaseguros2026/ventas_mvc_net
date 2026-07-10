using System;
using System.Collections.Generic;
using System.Transactions;
using VENTAS.Servicio.Interfaces;
using VENTAS.Infraestructura.Helper;
using VENTAS.Dominio.Entidades;
using VENTAS.Dominio.EntidadesTransaccionales;
using VENTAS.Dominio.Interfaces;
				
	namespace VENTAS.Servicio.Servicios
	{
		public class Tipo_operacionService:ITipo_operacionService
		{
			
			private ITipo_operacionRepository _tipo_operacionRepository;
			public Tipo_operacionService(ITipo_operacionRepository tipo_operacionRepository)
			{
				_tipo_operacionRepository = tipo_operacionRepository;
			}
			public TransactionResponse Tipo_operacionInsertar(TransactionEntityRequest<tipo_operacion> entidad)
			{
				var response = new TransactionResponse();
				try
				{
					using (var transaction = new TransactionScope())
					{
						response = _tipo_operacionRepository.Insertar(entidad);
					}

				}
				catch (Exception ex)
				{
                response.SetError();
                ex.WriteLogExeption();
				}
				return response;
			}
			public TransactionResponse Tipo_operacionActualizar(TransactionEntityRequest<tipo_operacion> entidad)
			{
				var response = new TransactionResponse();
				try
				{
					using (var transaction = new TransactionScope())
					{
						response = _tipo_operacionRepository.Actualizar(entidad);
					}

				}
				catch (Exception ex)
				{
                response.SetError();
                ex.WriteLogExeption();
				}
				return response;
			}
			public TransactionResponse Tipo_operacionEliminar(TransactionEntityRequest<tipo_operacion> entidad)
			{
				var response = new TransactionResponse();
				try
				{
					using (var transaction = new TransactionScope())
					{
						response = _tipo_operacionRepository.Eliminar(entidad);
					}

				}
				catch (Exception ex)
				{
                response.SetError();
                ex.WriteLogExeption();
				}
				return response;
			}
			public ResultEntityResponse<tipo_operacion> Tipo_operacionDar(tipo_operacion entidad)
			{
				var response = new ResultEntityResponse<tipo_operacion>();
				try
				{
					response = _tipo_operacionRepository.Dar(entidad);
				}
				catch (Exception ex)
				{
                response.SetError();
                ex.WriteLogExeption();
				}
				return response;
			}
			public ResultEntityResponse<IEnumerable<tipo_operacion>> Tipo_operacionListar(tipo_operacion entidad)
			{
				var response = new ResultEntityResponse<IEnumerable<tipo_operacion>>();
				try
				{
					response = _tipo_operacionRepository.Listar(entidad);
				}
				catch (Exception ex)
				{
                response.SetError();
                ex.WriteLogExeption();
				}
				return response;
			}
			public PaginadoResponse<tipo_operacion> Tipo_operacionListarPaginado(PaginadoRequest<tipo_operacion> entidad)
			{
				var response = new PaginadoResponse<tipo_operacion>();
				try
				{
					response = _tipo_operacionRepository.ListarPaginado(entidad);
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
	
