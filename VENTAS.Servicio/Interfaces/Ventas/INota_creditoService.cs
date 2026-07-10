using System.Collections.Generic;
using VENTAS.Dominio.EntidadesTransaccionales;
using VENTAS.Dominio.Entidades;

namespace VENTAS.Servicio.Interfaces
{

    public interface INota_creditoService
    {
        PaginadoResponse<nota_credito_listar> ListarPaginado(PaginadoRequest<nota_credito_filtro> entidad);
        ResultEntityResponse<venta_listar> ObtenerVenta(nota_credito_filtro data);
        ResultEntityResponse<venta_listar> ObtenerVentaDetalle(venta entidad);
        TransactionEntityResponse<nota_credito_registrar> NotaCreditoElectronicaInsert(TransactionEntityRequest<nota_credito_registrar> entidad);
        TransactionEntityResponse<nota_credito_registrar> NotaCreditoElectronicaInsertTemp(TransactionEntityRequest<nota_credito_registrar> entidad);
        ResultEntityResponse<boleta_nota_credito> GetDatosImprimir(string id);
    }
}

