using System.Collections.Generic;
using VENTAS.Dominio.EntidadesTransaccionales;
using VENTAS.Dominio.Entidades;

namespace VENTAS.Servicio.Interfaces
{

    public interface IVentaService
    {
        PaginadoResponse<articulo_stock_listar> ArticuloListarPaginado(PaginadoRequest<articulo_stock_listar> entidad);
        TransactionEntityResponse<venta_registrar> VentaElectronicaInsert(TransactionEntityRequest<venta_registrar> entidad);
        TransactionEntityResponse<venta_registrar> VentaManualInsert(TransactionEntityRequest<venta_registrar> entidad);
        ResultEntityResponse<boleta_venta> GetDatosImprimir(string idVenta);

        ResultEntityResponse<facturador_sunat> GetDatosFacturadorSunat(facturador_sunat entidad);
        ResultEntityResponse<bool> VerificarXmlGeneradoFacturadorSunat(facturador_sunat entidad);
        byte[] GenerarCodigoQr(facturador_sunat comprobante);
        byte[] GenerarCodigoPdf417(facturador_sunat comprobante);
        ResultEntityResponse<KeyValuePair<string, byte[]>> GetVentaImprimirExcel(string idVenta);
        PaginadoResponse<venta_listar> VentaListarPaginado(PaginadoRequest<venta_listar> entidad);
        IEnumerable<empleado_sucursal_listar> ListarEmpleadoSucursal(empleado_sucursal entidad);

        IEnumerable<ubigeo> ListarDepartamentos();
        IEnumerable<ubigeo> ListarProvincias(ubigeo ubigeo);
        IEnumerable<ubigeo> ListarDistritos(ubigeo ubigeo);

        //ResultEntityResponse<IEnumerable<comision_vendedor>> ListarComisionVendedor(comision_vendedor entidad);
        //ResultEntityResponse<IEnumerable<comision_vendedor>> ListarComisionVendedorDetalle(comision_vendedor entidad);
    }
}

