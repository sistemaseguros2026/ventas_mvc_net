using System.Collections.Generic;
using VENTAS.Dominio.EntidadesTransaccionales;
using VENTAS.Dominio.Entidades;

namespace VENTAS.Servicio.Interfaces
{

    public interface IUnidad_medidaService
    {
        TransactionResponse Unidad_medidaInsertar(TransactionEntityRequest<unidad_medida> entidad);
        TransactionResponse Unidad_medidaActualizar(TransactionEntityRequest<unidad_medida> entidad);
        TransactionResponse Unidad_medidaEliminar(TransactionEntityRequest<unidad_medida> entidad);
        ResultEntityResponse<unidad_medida> Unidad_medidaDar(unidad_medida entidad);
        ResultEntityResponse<IEnumerable<unidad_medida_listar>> Unidad_medidaListar(unidad_medida entidad);
        PaginadoResponse<unidad_medida_listar> Unidad_medidaListarPaginado(PaginadoRequest<unidad_medida> entidad);
        
    }
}

