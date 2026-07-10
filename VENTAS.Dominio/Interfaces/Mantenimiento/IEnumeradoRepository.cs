using System.Collections.Generic;
using VENTAS.Dominio.Entidades;
using VENTAS.Dominio.EntidadesTransaccionales;

namespace VENTAS.Dominio.Interfaces
{

    public interface IEnumeradoRepository
    {
        TransactionResponse Insertar(TransactionEntityRequest<enumerado> entidad);
        TransactionResponse Actualizar(TransactionEntityRequest<enumerado> entidad);
        TransactionResponse Eliminar(TransactionEntityRequest<enumerado> entidad);
        ResultEntityResponse<enumerado> Dar(enumerado entidad);
        ResultEntityResponse<IEnumerable<enumerado>> Listar(enumerado entidad);
        ResultEntityResponse<IEnumerable<bancos>> BancosListar();
        PaginadoResponse<enumerado> ListarPaginado(PaginadoRequest<enumerado> entidad);

    }
}

