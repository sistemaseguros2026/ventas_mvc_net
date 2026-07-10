using System.Collections.Generic;
using VENTAS.Dominio.Entidades;
using VENTAS.Dominio.EntidadesTransaccionales;
				
	namespace VENTAS.Dominio.Interfaces
	{
		
		public interface IMenuRepository
		{
        TransactionResponse Insertar(TransactionEntityRequest<menu> entidad);
        TransactionResponse Actualizar(TransactionEntityRequest<menu> entidad);
        TransactionResponse Eliminar(TransactionEntityRequest<menu> entidad);
        menu Dar(menu entidad);
        IEnumerable<menu> Listar(menu entidad);
        PaginadoResponse<menu> ListarPaginado(PaginadoRequest<menu> entidad);

    }
	}
	
