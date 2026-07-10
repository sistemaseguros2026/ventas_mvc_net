using System.Collections.Generic;
using VENTAS.Dominio.EntidadesTransaccionales;
using VENTAS.Dominio.Entidades;
				
	namespace VENTAS.Servicio.Interfaces
	{
		
		public interface ICategoriaService
		{
			TransactionResponse CategoriaInsertar(TransactionEntityRequest<categoria> entidad);
			TransactionResponse CategoriaActualizar(TransactionEntityRequest<categoria> entidad);
			TransactionResponse CategoriaEliminar(TransactionEntityRequest<categoria> entidad);
			ResultEntityResponse<categoria> CategoriaDar(categoria entidad);
            ResultEntityResponse<IEnumerable<categoria_listar>> CategoriaListar(categoria entidad);
            PaginadoResponse<categoria_listar> CategoriaListarPaginado(PaginadoRequest<categoria> entidad);
			
		}
	}
	
