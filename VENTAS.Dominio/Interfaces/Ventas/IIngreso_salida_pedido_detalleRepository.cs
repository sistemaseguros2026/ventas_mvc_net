using System.Collections.Generic;
using VENTAS.Dominio.Entidades;
using VENTAS.Dominio.EntidadesTransaccionales;
				
	namespace VENTAS.Dominio.Interfaces
	{
		
		public interface IIngreso_salida_pedido_detalleRepository
		{
			TransactionResponse Insertar(TransactionEntityRequest<ingreso_salida_pedido_detalle> entidad);
			TransactionResponse Actualizar(TransactionEntityRequest<ingreso_salida_pedido_detalle> entidad);
			TransactionResponse Eliminar(TransactionEntityRequest<ingreso_salida_pedido_detalle> entidad);
			ingreso_salida_pedido_detalle Dar(ingreso_salida_pedido_detalle entidad);
			IEnumerable<ingreso_salida_pedido_detalle> Listar(ingreso_salida_pedido_detalle entidad);
			PaginadoResponse<ingreso_salida_pedido_detalle> ListarPaginado(PaginadoRequest<ingreso_salida_pedido_detalle> entidad);
			
		}
	}
	
