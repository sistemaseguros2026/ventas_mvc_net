using System.Collections.Generic;
using VENTAS.Dominio.EntidadesTransaccionales;
using VENTAS.Dominio.Entidades;

namespace VENTAS.Servicio.Interfaces
{

    public interface ICreditoService
    {
        TransactionResponse CreditoPagar(TransactionEntityRequest<venta_registrar> entidad);
        TransactionResponse CreditoPagoActualizar(TransactionEntityRequest<venta_registrar> entidad);
        TransactionResponse CreditoPagoEliminar(TransactionEntityRequest<venta_registrar> entidad);

        ResultEntityResponse<IEnumerable<venta_forma_pago>> ListarPagos(venta entidad);
        ResultEntityResponse<IEnumerable<venta_listar>> CreditoListar(venta_listar entidad);
        PaginadoResponse<venta_listar> CreditoListarPaginado(PaginadoRequest<venta_listar> entidad);
        ResultEntityResponse<IEnumerable<venta_listar>> ListarCreditosPorCobrar(venta_listar entidad);
        ResultEntityResponse<IEnumerable<venta_listar>> ListarCreditosPorCobrarDetalle(venta_listar entidad);
    }
}

