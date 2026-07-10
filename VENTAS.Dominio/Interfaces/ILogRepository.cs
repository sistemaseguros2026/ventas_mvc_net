using System.Collections.Generic;
using VENTAS.Dominio.Entidades;
using VENTAS.Dominio.EntidadesTransaccionales;

namespace VENTAS.Dominio.Interfaces
{

    public interface ILogRepository
    {
        TransactionResponse Insertar(TransactionEntityRequest<log> entidad);
        TransactionResponse Actualizar(TransactionEntityRequest<log> entidad);
        TransactionResponse Eliminar(TransactionEntityRequest<log> entidad);
        ResultEntityResponse<log> Dar(log entidad);
        ResultEntityResponse<IEnumerable<log>> Listar(log entidad);
        PaginadoResponse<log> ListarPaginado(PaginadoRequest<log> entidad);

        int ExsiteRegistroReferencia(string tabla, string id_registro);
    }
}

