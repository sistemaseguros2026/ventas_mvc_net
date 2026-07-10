using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;
using VENTAS.Dominio.Entidades;
using VENTAS.Dominio.EntidadesTransaccionales;

namespace VENTAS.Dominio.Interfaces
{

    public interface IVentaRepository
    {
        #region LISTAR/OBTENER
        PaginadoResponse<articulo_stock_listar> ArticuloListarPaginado(PaginadoRequest<articulo_stock_listar> entidad);
        PaginadoResponse<venta_listar> ListarPaginado(PaginadoRequest<venta_listar> entidad);
        PaginadoResponse<venta_listar> ListarPedidoPendientePaginado(PaginadoRequest<venta_listar> entidad);

        IEnumerable<empleado_sucursal_listar> ListarEmpleadoSucursal(empleado_sucursal entidad);

        IEnumerable<ubigeo> ListarDepartamentos();
        IEnumerable<ubigeo> ListarProvincias(ubigeo ubigeo);
        IEnumerable<ubigeo> ListarDistritos(ubigeo ubigeo);
        venta_listar Dar(venta entidad);
        #endregion

        #region INSERTAR/ACTUALIZAR/ELIMINAR
        venta Insertar(venta entidad);
        bool InsertarManual(venta entidad);
        bool ActualizarMontoPagado(venta entidad);
        bool EliminarMontoPagado(venta entidad);

        bool ActualizarEstadoSunat(venta entidad);


        #endregion
        
        #region SUNAT
        void GenerarArchivoPlano(venta_registrar venta);
        string GenerarXmlBoletaSinFirma(venta_registrar venta);
        void GenerarXmlBoletaFirmado(string xmlSinFirma, string ruc, string serieComprobante, string numeroComprobante);
        void GenerarRegistroFacturadorSunatBoleta(facturador_sunat sunat);
        SunatGenerarXmlResponse GenerarXmlFirmadoFacturadorSunat(SunatGenerarXmlRequest sunat);
        Task<SunatGenerarXmlResponse> GenerarXmlFirmadoFacturadorSunatAsync(SunatGenerarXmlRequest sunat);
        Task GenerarEnvioFacturadorSunatBoleta(facturador_sunat sunat);

        facturador_sunat GetDatosFacturadorSunatDataBase(facturador_sunat sunat);
        #endregion

        #region IMPRIMIR
        Task<boleta_cabecera> VentaCabeceraAsync(string idVenta);
        boleta_cabecera VentaCabecera(string idVenta);
        Task<IEnumerable<boleta_detalle>> VentaDetalleAsync(string idVenta);
        IEnumerable<boleta_detalle> VentaDetalle(string idVenta);
        byte[] VentaExcelByte(boleta_cabecera cabecera, IEnumerable<boleta_detalle> detalle, Stream sfile);

        #endregion

        #region GENERAR CODIGO QR
        byte[] GenerarCodigoQr(facturador_sunat comprobante);
        byte[] GenerarCodigoPdf147(facturador_sunat comprobante);


        #endregion


    }
}

