using System.Collections.Generic;
using VENTAS.Dominio.Entidades;
using VENTAS.Dominio.EntidadesTransaccionales;

namespace VENTAS.Dominio.Interfaces
{

    public interface IPedidoRepository
    {
        string Insertar(pedido entidad);
        bool Actualizar(pedido entidad);
        bool Eliminar(pedido entidad);
        PaginadoResponse<venta_listar> ListarPaginado(PaginadoRequest<pedido_listar> entidad);
        pedido_imprimir_cabecera PedidoImprimirCabecera(string idPedido);
        IEnumerable<pedido_imprimir_detalle> PedidoImprimirDetalle(string idPedido);
        venta_listar Dar(pedido entidad);
        IEnumerable<venta_listar> ListarCreditoPendienteCliente(pedido entidad);
    }
}

