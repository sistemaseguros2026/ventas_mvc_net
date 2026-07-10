using System.Collections.Generic;
using VENTAS.Dominio.EntidadesTransaccionales;
using VENTAS.Dominio.Entidades;

namespace VENTAS.Servicio.Interfaces
{

    public interface IFlujo_cajaService
    {
        TransactionResponse Flujo_cajaInsertar(TransactionEntityRequest<flujo_caja> entidad);
        TransactionResponse Flujo_cajaActualizar(TransactionEntityRequest<flujo_caja> entidad);
        TransactionResponse Flujo_cajaEliminar(TransactionEntityRequest<flujo_caja> entidad);
        ResultEntityResponse<flujo_caja> Flujo_cajaDar(flujo_caja entidad);
        ResultEntityResponse<IEnumerable<flujo_caja_listar>> Flujo_cajaListar(flujo_caja_listar entidad);
        PaginadoResponse<flujo_caja_listar> Flujo_cajaListarPaginado(PaginadoRequest<flujo_caja_listar> entidad);
        ResultEntityResponse<flujo_caja_dar> DarFlujoDiarioTotal(flujo_caja entidad);

        ResultEntityResponse<IEnumerable<flujo_caja_ventas_contado>> VentasContado(flujo_caja_listar entidad);
        ResultEntityResponse<IEnumerable<flujo_caja_ventas_contado>> VentasContadoEfectivo(flujo_caja_listar entidad);
        ResultEntityResponse<IEnumerable<flujo_caja_ventas_contado>> VentasContadoOtros(flujo_caja_listar entidad);
        ResultEntityResponse<IEnumerable<flujo_caja_amortizaciones>> Amortizaciones(flujo_caja_listar entidad);
        ResultEntityResponse<IEnumerable<flujo_caja_amortizaciones>> AmortizacionesDepositos(flujo_caja_listar entidad);
        ResultEntityResponse<IEnumerable<flujo_caja_ventas_credito>> VentasCredito(flujo_caja_listar entidad);
        ResultEntityResponse<IEnumerable<flujo_caja_listar>> OtrasOperaciones(flujo_caja_listar entidad);

    }
}

