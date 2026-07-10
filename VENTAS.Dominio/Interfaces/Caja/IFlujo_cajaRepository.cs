using System.Collections.Generic;
using VENTAS.Dominio.Entidades;
using VENTAS.Dominio.EntidadesTransaccionales;

namespace VENTAS.Dominio.Interfaces
{

    public interface IFlujo_cajaRepository
    {

        bool Insertar(flujo_caja entidad);
        bool Actualizar(flujo_caja entidad);
        bool Eliminar(flujo_caja entidad);
        ResultEntityResponse<flujo_caja> Dar(flujo_caja entidad);
        ResultEntityResponse<IEnumerable<flujo_caja_listar>> Listar(flujo_caja_listar entidad);
        PaginadoResponse<flujo_caja_listar> ListarPaginado(PaginadoRequest<flujo_caja_listar> entidad);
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

