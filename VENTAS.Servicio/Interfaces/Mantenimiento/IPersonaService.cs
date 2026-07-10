using System.Collections.Generic;
using VENTAS.Dominio.EntidadesTransaccionales;
using VENTAS.Dominio.Entidades;

namespace VENTAS.Servicio.Interfaces
{

    public interface IPersonaService
    {
        TransactionEntityResponse<persona> PersonaInsertar(TransactionEntityRequest<persona> entidad);
        TransactionResponse PersonaActualizar(TransactionEntityRequest<persona> entidad);
        TransactionResponse PersonaEliminar(TransactionEntityRequest<persona> entidad);
        ResultEntityResponse<persona_listar> PersonaDar(persona entidad);
        ResultEntityResponse<IEnumerable<persona_domicilio>> ListarDomicilio(persona entidad);
        ResultEntityResponse<IEnumerable<persona_listar>> PersonaListar(persona entidad);
        PaginadoResponse<persona_listar> PersonaListarPaginado(PaginadoRequest<persona> entidad);

        TransactionResponse EmpleadoInsertar(TransactionEntityRequest<persona_listar> entidad);
        TransactionResponse EmpleadoActualizar(TransactionEntityRequest<persona_listar> entidad);
        ResultEntityResponse<IEnumerable<empleado_sucursal_listar>> EmpleadoSucursalListar(empleado_sucursal_listar entidad);

        TransactionResponse PersonaActualizarTipoCliente(TransactionEntityRequest<persona> entidad);

        ResultEntityResponse<persona_listar> PersonarReniec(persona entidad);
    }
}

