using System.Collections.Generic;
using VENTAS.Dominio.Entidades;
using VENTAS.Dominio.EntidadesTransaccionales;

namespace VENTAS.Dominio.Interfaces
{

    public interface IUnidad_medidaRepository
    {

        TransactionResponse Insertar(TransactionEntityRequest<unidad_medida> entidad);
        TransactionResponse Actualizar(TransactionEntityRequest<unidad_medida> entidad);
        TransactionResponse Eliminar(TransactionEntityRequest<unidad_medida> entidad);
        ResultEntityResponse<unidad_medida> Dar(unidad_medida entidad);
        ResultEntityResponse<IEnumerable<unidad_medida_listar>> Listar(unidad_medida entidad);
        PaginadoResponse<unidad_medida_listar> ListarPaginado(PaginadoRequest<unidad_medida> entidad);
        string Validar(unidad_medida entidad);
    }
}

