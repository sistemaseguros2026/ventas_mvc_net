using System.Collections.Generic;
using VENTAS.Dominio.Entidades;
using VENTAS.Dominio.EntidadesTransaccionales;

namespace VENTAS.Dominio.Interfaces
{

    public interface IIngreso_detalleRepository
    {
        bool Insertar(ingreso_detalle_registrar entidad);
        bool Actualizar(ingreso_detalle_registrar entidad);
        bool Eliminar(ingreso_detalle entidad);
        ingreso_detalle Dar(ingreso_detalle entidad);
        IEnumerable<ingreso_detalle_listar> Listar(ingreso entidad);
        PaginadoResponse<ingreso_detalle> ListarPaginado(PaginadoRequest<ingreso_detalle> entidad);

    }
}

