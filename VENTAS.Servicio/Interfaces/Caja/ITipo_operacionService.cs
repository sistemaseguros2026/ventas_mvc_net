using System.Collections.Generic;
using VENTAS.Dominio.EntidadesTransaccionales;
using VENTAS.Dominio.Entidades;
				
	namespace VENTAS.Servicio.Interfaces
	{
		
		public interface ITipo_operacionService
		{
			TransactionResponse Tipo_operacionInsertar(TransactionEntityRequest<tipo_operacion> entidad);
			TransactionResponse Tipo_operacionActualizar(TransactionEntityRequest<tipo_operacion> entidad);
			TransactionResponse Tipo_operacionEliminar(TransactionEntityRequest<tipo_operacion> entidad);
			ResultEntityResponse<tipo_operacion> Tipo_operacionDar(tipo_operacion entidad);
			ResultEntityResponse<IEnumerable<tipo_operacion>> Tipo_operacionListar(tipo_operacion entidad);
			PaginadoResponse<tipo_operacion> Tipo_operacionListarPaginado(PaginadoRequest<tipo_operacion> entidad);
			
		}
	}
	
