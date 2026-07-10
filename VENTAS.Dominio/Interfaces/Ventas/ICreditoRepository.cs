using System.Collections.Generic;
using VENTAS.Dominio.Entidades;
using VENTAS.Dominio.EntidadesTransaccionales;

namespace VENTAS.Dominio.Interfaces
{

    public interface ICreditoRepository
    {
        ResultEntityResponse<IEnumerable<venta_forma_pago>> ListarPagos(venta entidad);
        ResultEntityResponse<IEnumerable<venta_listar>> Listar(venta_listar entidad);
        PaginadoResponse<venta_listar> ListarPaginado(PaginadoRequest<venta_listar> entidad);
        ResultEntityResponse<IEnumerable<venta_listar>> ListarCreditosPorCobrar(venta_listar entidad);
        ResultEntityResponse<IEnumerable<venta_listar>> ListarCreditosPorCobrarDetalle(venta_listar entidad);
    }
}

