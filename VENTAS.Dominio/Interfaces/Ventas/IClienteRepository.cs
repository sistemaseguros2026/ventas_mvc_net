using System.Collections.Generic;
using VENTAS.Dominio.Entidades;
using VENTAS.Dominio.EntidadesTransaccionales;
				
	namespace VENTAS.Dominio.Interfaces
	{
		
		public interface IClienteRepository
		{
            TransactionResponse Insertar(TransactionEntityRequest<cliente_registrar> entidad);
            TransactionResponse Actualizar(TransactionEntityRequest<cliente> entidad);
            TransactionResponse Eliminar(TransactionEntityRequest<cliente> entidad);
            ResultEntityResponse<cliente> Dar(cliente entidad);
            ResultEntityResponse<IEnumerable<cliente>> Listar(cliente entidad);
            PaginadoResponse<cliente_registrar> ListarPaginado(PaginadoRequest<cliente_registrar> entidad);
            IEnumerable<cliente_registrar> ListarAutoComplete(cliente_registrar entidad);
		}
	}
	
