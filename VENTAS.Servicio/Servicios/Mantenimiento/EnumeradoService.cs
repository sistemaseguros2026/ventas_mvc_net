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
		public class EnumeradoService:IEnumeradoService
		{
			
			private IEnumeradoRepository _enumeradoRepository;
			public EnumeradoService(IEnumeradoRepository enumeradoRepository)
			{
				_enumeradoRepository = enumeradoRepository;
			}
			
			public ResultEntityResponse<IEnumerable<enumerado>> EnumeradoListar(enumerado entidad)
			{
				var response = new ResultEntityResponse<IEnumerable<enumerado>>();
				try
				{
					response = _enumeradoRepository.Listar(entidad);
				}
				catch (Exception ex)
				{
                response.SetError();
                ex.WriteLogExeption();
				}
				return response;
			}

        public ResultEntityResponse<IEnumerable<bancos>> BancosListar()
        {
            var response = new ResultEntityResponse<IEnumerable<bancos>>();
            try
            {
                response = _enumeradoRepository.BancosListar();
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
	
