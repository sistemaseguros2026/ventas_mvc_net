using System.Collections.Generic;
using VENTAS.Dominio.EntidadesTransaccionales;
using VENTAS.Dominio.Entidades;
				
	namespace VENTAS.Servicio.Interfaces
	{
		
		public interface IPedidoService
		{
            TransactionEntityResponse<pedido> PedidoInsertar(TransactionEntityRequest<pedido_registrar> entidad);
			
			TransactionResponse PedidoEliminar(pedido entidad);
			ResultEntityResponse<venta_listar> PedidoDar(pedido entidad);
			ResultEntityResponse<IEnumerable<pedido>> PedidoListar(pedido entidad);
			PaginadoResponse<venta_listar> PedidoListarPaginado(PaginadoRequest<pedido_listar> entidad);

            ResultEntityResponse<pedido_imprimir> PedidoImprimir(string idPedido);
		}
	}
	
