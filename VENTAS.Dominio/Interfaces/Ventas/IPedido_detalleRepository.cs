using System.Collections.Generic;
using VENTAS.Dominio.Entidades;
using VENTAS.Dominio.EntidadesTransaccionales;

namespace VENTAS.Dominio.Interfaces
{

    public interface IPedido_detalleRepository
    {
        int Insertar(pedido_detalle_registrar entidad);
        bool Eliminar(pedido_detalle entidad);
        bool DevolverStock(pedido_detalle_registrar entidad);
        IEnumerable<pedido_detalle_registrar> Listar(pedido entidad);

    }
}

