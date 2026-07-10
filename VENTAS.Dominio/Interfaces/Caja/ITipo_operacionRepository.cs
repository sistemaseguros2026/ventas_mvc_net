using System.Collections.Generic;
using VENTAS.Dominio.Entidades;
using VENTAS.Dominio.EntidadesTransaccionales;

namespace VENTAS.Dominio.Interfaces
{

    public interface ITipo_operacionRepository
    {
        TransactionResponse Insertar(TransactionEntityRequest<tipo_operacion> entidad);
        TransactionResponse Actualizar(TransactionEntityRequest<tipo_operacion> entidad);
        TransactionResponse Eliminar(TransactionEntityRequest<tipo_operacion> entidad);
        ResultEntityResponse<tipo_operacion> Dar(tipo_operacion entidad);
        ResultEntityResponse<IEnumerable<tipo_operacion>> Listar(tipo_operacion entidad);
        PaginadoResponse<tipo_operacion> ListarPaginado(PaginadoRequest<tipo_operacion> entidad);

    }
}

