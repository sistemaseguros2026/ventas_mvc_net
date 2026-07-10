using System.Collections.Generic;
using System.Threading.Tasks;
using VENTAS.Dominio.Entidades;
using VENTAS.Dominio.EntidadesTransaccionales;

namespace VENTAS.Dominio.Interfaces
{

    public interface INota_creditoRepository
    {
        PaginadoResponse<nota_credito_listar> ListarPaginado(PaginadoRequest<nota_credito_filtro> entidad);
        venta_listar ObtenerVenta(nota_credito_filtro data);
        IEnumerable<pedido_detalle_registrar> ObtenerVentaDetalle(venta entidad);
        nota_credito Insertar(nota_credito_registrar data);
        bool InsertarDetalle(nota_credito_detalle_registrar data);

        void GenerarArchivoPlano(nota_credito_registrar data);
        bool ActualizarEstadoSunat(nota_credito_registrar entidad);

        Task<boleta_nota_credito_cabecera> ComprobanteCabeceraAsync(string id);
        Task<IEnumerable<boleta_nota_credito_detalle>> ComprobanteDetalleAsync(string id);
    }
}

