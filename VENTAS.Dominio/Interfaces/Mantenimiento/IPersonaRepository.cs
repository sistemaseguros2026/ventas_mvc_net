using System.Collections.Generic;
using VENTAS.Dominio.Entidades;
using VENTAS.Dominio.EntidadesTransaccionales;

namespace VENTAS.Dominio.Interfaces
{

    public interface IPersonaRepository
    {
        TransactionResponse Insertar(persona entidad);
        TransactionResponse Actualizar(TransactionEntityRequest<persona> entidad);
        TransactionResponse Eliminar(TransactionEntityRequest<persona> entidad);
        persona_listar Dar(persona entidad);
        string Validar(persona entidad);
        ResultEntityResponse<IEnumerable<persona_domicilio>> ListarDomicilio(persona entidad);
        ResultEntityResponse<IEnumerable<persona_listar>> Listar(persona entidad);
        PaginadoResponse<persona_listar> ListarPaginado(PaginadoRequest<persona> entidad);

        TransactionResponse EmpleadoInsertar(persona_listar entidad);
        TransactionResponse EmpleadoActualizar(TransactionEntityRequest<persona_listar> entidad);
        ResultEntityResponse<IEnumerable<empleado_sucursal_listar>> EmpleadoSucursalListar(empleado_sucursal_listar entidad);
        TransactionResponse DomicilioInsertar(persona_domicilio entidad);
        TransactionResponse DomicilioEliminar(persona_domicilio entidad);
        TransactionResponse ActualizarTipoCliente(TransactionEntityRequest<persona> entidad);

        persona_listar PersonarReniec(persona entidad);
    }
}

