using System.Collections.Generic;
using VENTAS.Dominio.Entidades;
using VENTAS.Dominio.EntidadesTransaccionales;
				
	namespace VENTAS.Dominio.Interfaces
	{
		
		public interface ICategoriaRepository
		{
        TransactionResponse Insertar(TransactionEntityRequest<categoria> entidad);
        TransactionResponse Actualizar(TransactionEntityRequest<categoria> entidad);
        TransactionResponse Eliminar(TransactionEntityRequest<categoria> entidad);
        ResultEntityResponse<categoria> Dar(categoria entidad);
        ResultEntityResponse<IEnumerable<categoria_listar>> Listar(categoria entidad);
        PaginadoResponse<categoria_listar> ListarPaginado(PaginadoRequest<categoria> entidad);
        string Validar(categoria entidad);
    }
	}
	
