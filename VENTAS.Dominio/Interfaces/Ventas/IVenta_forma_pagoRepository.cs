using System.Collections.Generic;
using VENTAS.Dominio.Entidades;
using VENTAS.Dominio.EntidadesTransaccionales;

namespace VENTAS.Dominio.Interfaces
{

    public interface IVenta_forma_pagoRepository
    {
        int Insertar(venta_forma_pago entidad);
        bool Actualizar(venta_forma_pago entidad);
        bool Eliminar(venta_forma_pago entidad);
    }
}

