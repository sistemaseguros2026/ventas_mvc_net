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
		public class ClienteService:IClienteService
		{
			
			private IClienteRepository _clienteRepository;
            private IPersonaRepository _personaRepository;
            public ClienteService(IClienteRepository clienteRepository, IPersonaRepository personaRepository)
			{
				_clienteRepository = clienteRepository;
                _personaRepository = personaRepository;
			}

            public TransactionEntityResponse<cliente_registrar> ClienteInsertar(TransactionEntityRequest<cliente_registrar> entidad)
            {
                var response = new TransactionEntityResponse<cliente_registrar>();
                try
                {
                    using (var transaction = new TransactionScope())
                    {
                        //buscamos la persona
                        var persona = _personaRepository.Dar(new persona()
                        {
                            NUMERO_DOCUMENTO = entidad.Data.NUMERO_DOCUMENTO,
                            ID_TIPO_DOCUMENTO = entidad.Data.ID_TIPO_DOCUMENTO
                        });

                        //2.Verificamos si existe
                        if (persona == null)
                        {
                            //2.1 Insertamos la Persona
                            entidad.Data.ID_PERSONA = string.Format("{0}{1}", DateTime.Now.ToString("yyyyMMddHHmmss"),Guid.NewGuid().ToString("N").ToUpper().Substring(0, 10));
                            entidad.Data.USUARIO_CREACION = entidad.UsuarioId;
                            _personaRepository.Insertar(entidad.Data);
                        }
                        else
                        {
                            //2.2 obtenemos el ID_PERSONA 
                            entidad.Data.ID_PERSONA = persona.ID_PERSONA;
                        }
                        

                        //3. Insertamos el cliente
                        entidad.Data.ID_CLIENTE = string.Format("{0}{1}", DateTime.Now.ToString("yyyyMMddHHmmss"), Guid.NewGuid().ToString("N").ToUpper().Substring(0, 10));
                        var resultCliente = _clienteRepository.Insertar(entidad);

                        if (resultCliente.StateResult)
                        {
                            transaction.Complete();
                            response.Data = entidad.Data;
                        }
                            

                    }

                }
                catch (Exception ex)
                {
                    response.SetError();
                    ex.WriteLogExeption();
                }
                return response;
            }

			public TransactionResponse ClienteActualizar(TransactionEntityRequest<cliente> entidad)
			{
				var response = new TransactionResponse();
				try
				{
					using (var transaction = new TransactionScope())
					{
						response = _clienteRepository.Actualizar(entidad);
					}

				}
				catch (Exception ex)
				{
                response.SetError();
                ex.WriteLogExeption();
				}
				return response;
			}
			public TransactionResponse ClienteEliminar(TransactionEntityRequest<cliente> entidad)
			{
				var response = new TransactionResponse();
				try
				{
					using (var transaction = new TransactionScope())
					{
						response = _clienteRepository.Eliminar(entidad);
					}

				}
				catch (Exception ex)
				{
                response.SetError();
                ex.WriteLogExeption();
				}
				return response;
			}
			public ResultEntityResponse<cliente> ClienteDar(cliente entidad)
			{
				var response = new ResultEntityResponse<cliente>();
				try
				{
					response = _clienteRepository.Dar(entidad);
				}
				catch (Exception ex)
				{
                response.SetError();
                ex.WriteLogExeption();
				}
				return response;
			}
			public ResultEntityResponse<IEnumerable<cliente>> ClienteListar(cliente entidad)
			{
				var response = new ResultEntityResponse<IEnumerable<cliente>>();
				try
				{
					response = _clienteRepository.Listar(entidad);
				}
				catch (Exception ex)
				{
                response.SetError();
                ex.WriteLogExeption();
				}
				return response;
			}

            public PaginadoResponse<cliente_registrar> ClienteListarPaginado(PaginadoRequest<cliente_registrar> entidad)
			{
                var response = new PaginadoResponse<cliente_registrar>();
				try
				{
					response = _clienteRepository.ListarPaginado(entidad);
				}
				catch (Exception ex)
				{
                response.SetError();
                ex.WriteLogExeption();
				}
				return response;
			}

            public ResultEntityResponse<IEnumerable<cliente_registrar>> ClienteListarAutoComplete(cliente_registrar entidad)
            {
                var response = new ResultEntityResponse<IEnumerable<cliente_registrar>>();
                try
                {
                    response.Data = _clienteRepository.ListarAutoComplete(entidad);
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
	
