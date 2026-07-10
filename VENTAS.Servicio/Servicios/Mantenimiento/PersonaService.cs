using System;
using System.Collections.Generic;
using System.Linq;
using System.Transactions;
using VENTAS.Servicio.Interfaces;
using VENTAS.Infraestructura.Helper;
using VENTAS.Dominio.Entidades;
using VENTAS.Dominio.EntidadesTransaccionales;
using VENTAS.Dominio.Interfaces;

namespace VENTAS.Servicio.Servicios
{
    public class PersonaService : IPersonaService
    {

        private IPersonaRepository _personaRepository;
        private PersonaValidacion _personaValidacion;
        public PersonaService(IPersonaRepository personaRepository, PersonaValidacion personaValidacion)
        {
            _personaRepository = personaRepository;
            _personaValidacion = personaValidacion;
        }

        public TransactionEntityResponse<persona> PersonaInsertar(TransactionEntityRequest<persona> entidad)
        {
            var response = new TransactionEntityResponse<persona>();
            var validaMgs = _personaValidacion.Insertar(entidad.Data);
            if (validaMgs.Any())
            {
                response.Messages = validaMgs;
                response.StateResult = false;
                return response;
            }
            try
            {
                using (var transaction = new TransactionScope())
                {

                    entidad.Data.ID_PERSONA = string.Format("{0}{1}", DateTime.Now.ToString("yyyyMMddHHmmss"), Guid.NewGuid().ToString("N").ToUpper().Substring(0, 10));
                    entidad.Data.USUARIO_CREACION = entidad.UsuarioId;
                    var result = _personaRepository.Insertar(entidad.Data);

                    //2.2  DOMICILIOS
                    //var domiciliosRegistrados = _personaRepository.ListarDomicilio(new persona() {ID_PERSONA = entidad.Data.ID_PERSONA});
                    if (result.StateResult)
                    {
                        foreach (var domicilio in entidad.Data.Domicilios)
                        {
                            domicilio.ID_PERSONA = entidad.Data.ID_PERSONA;
                            domicilio.USUARIO_CREACION = entidad.UsuarioId;
                            var resultDomicilio = _personaRepository.DomicilioInsertar(domicilio);

                            if (!resultDomicilio.StateResult)
                                break;

                        }
                    }


                    if (result.StateResult)
                    {
                        response.Data = entidad.Data;
                        response.StateResult = true;
                        transaction.Complete();

                    }

                }

            }
            catch (Exception ex)
            {
                response.SetError();
                ex.WriteLogExeption();
            }
            return response;
        }

        public TransactionResponse PersonaActualizar(TransactionEntityRequest<persona> entidad)
        {
            var response = new TransactionResponse();
            var validaMgs = _personaValidacion.Actualizar(entidad.Data);
            if (validaMgs.Any())
            {
                response.Messages = validaMgs;
                response.StateResult = false;
                return response;
            }
            try
            {
                using (var transaction = new TransactionScope())
                {

                    //2.1 Insertamos la Persona
                    response = _personaRepository.Actualizar(entidad);


                    //2.2  DOMICILIOS

                    if (response.StateResult)
                    {
                        //ELIMINAMOS LOS DOMICILIOS
                        var domiciliosRegistrados = _personaRepository.ListarDomicilio(new persona() { ID_PERSONA = entidad.Data.ID_PERSONA });
                        var domiciliosRequest = entidad.Data.Domicilios.Where(x => x.ID_PERSONA_DOMICILIO != null).Select(x => x.ID_PERSONA_DOMICILIO);
                        var domiciliosEliminar = domiciliosRegistrados.Data.Where(x => !domiciliosRequest.Contains(x.ID_PERSONA_DOMICILIO)).Select(x => x.ID_PERSONA_DOMICILIO).ToList();

                        if (domiciliosEliminar.Any())
                        {
                            var resultDomicilioEliminar = _personaRepository.DomicilioEliminar(new persona_domicilio()
                            {
                                DIRECCION = string.Join(",", domiciliosEliminar),
                                USUARIO_CREACION = entidad.UsuarioId
                            });

                            response.StateResult = resultDomicilioEliminar.StateResult;
                        }

                        //INSERTAMOS O ACTUALIZAMOS EL DOMICILIO
                        if (response.StateResult)
                        {
                            foreach (var domicilio in entidad.Data.Domicilios)
                            {
                                domicilio.USUARIO_CREACION = entidad.UsuarioId;
                                var resultDomicilio = _personaRepository.DomicilioInsertar(domicilio);

                                if (!resultDomicilio.StateResult)
                                    break;

                            }
                        }

                    }

                    if (response.StateResult)
                    {
                        transaction.Complete();

                    }

                }

            }
            catch (Exception ex)
            {
                response.SetError();
                ex.WriteLogExeption();
            }
            return response;
        }
        public TransactionResponse PersonaEliminar(TransactionEntityRequest<persona> entidad)
        {
            var response = new TransactionResponse();
            try
            {
                using (var transaction = new TransactionScope())
                {
                    response = _personaRepository.Eliminar(entidad);
                    if (response.StateResult)
                    {
                        transaction.Complete();

                    }
                }

            }
            catch (Exception ex)
            {
                response.SetError();
                ex.WriteLogExeption();
            }
            return response;
        }
        public ResultEntityResponse<persona_listar> PersonaDar(persona entidad)
        {
            var response = new ResultEntityResponse<persona_listar>();
            try
            {
                response.Data = _personaRepository.Dar(entidad);
            }
            catch (Exception ex)
            {
                response.SetError();
                ex.WriteLogExeption();
            }
            return response;
        }
        public ResultEntityResponse<IEnumerable<persona_domicilio>> ListarDomicilio(persona entidad)
        {
            var response = new ResultEntityResponse<IEnumerable<persona_domicilio>>();
            try
            {
                response = _personaRepository.ListarDomicilio(entidad);
            }
            catch (Exception ex)
            {
                response.SetError();
                ex.WriteLogExeption();
            }
            return response;
        }
        public ResultEntityResponse<IEnumerable<persona_listar>> PersonaListar(persona entidad)
        {
            var response = new ResultEntityResponse<IEnumerable<persona_listar>>();
            try
            {
                response = _personaRepository.Listar(entidad);
            }
            catch (Exception ex)
            {
                response.SetError();
                ex.WriteLogExeption();
            }
            return response;
        }

        public PaginadoResponse<persona_listar> PersonaListarPaginado(PaginadoRequest<persona> entidad)
        {
            var response = new PaginadoResponse<persona_listar>();
            try
            {
                response = _personaRepository.ListarPaginado(entidad);
            }
            catch (Exception ex)
            {
                response.SetError();
                ex.WriteLogExeption();
            }
            return response;
        }

        public TransactionResponse EmpleadoInsertar(TransactionEntityRequest<persona_listar> entidad)
        {
            var response = new TransactionResponse();
            try
            {
                using (var transaction = new TransactionScope())
                {

                    entidad.Data.ID_EMPLEADO_SUCURSAL = string.Format("{0}{1}", DateTime.Now.ToString("yyyyMMddHHmmss"), Guid.NewGuid().ToString("N").ToUpper().Substring(0, 10));
                    entidad.Data.USUARIO_CREACION = entidad.UsuarioId;
                    response = _personaRepository.EmpleadoInsertar(entidad.Data);


                    if (response.StateResult)
                    {
                        transaction.Complete();

                    }

                }

            }
            catch (Exception ex)
            {
                response.SetError();
                ex.WriteLogExeption();
            }
            return response;
        }

        public TransactionResponse EmpleadoActualizar(TransactionEntityRequest<persona_listar> entidad)
        {
            var response = new TransactionResponse();
            try
            {
                using (var transaction = new TransactionScope())
                {
                    response = _personaRepository.EmpleadoActualizar(entidad);

                    if (response.StateResult)
                    {
                        transaction.Complete();

                    }

                }

            }
            catch (Exception ex)
            {
                response.SetError();
                ex.WriteLogExeption();
            }
            return response;
        }

        public ResultEntityResponse<IEnumerable<empleado_sucursal_listar>> EmpleadoSucursalListar(empleado_sucursal_listar entidad)
        {
            var response = new ResultEntityResponse<IEnumerable<empleado_sucursal_listar>>();
            try
            {
                response = _personaRepository.EmpleadoSucursalListar(entidad);
            }
            catch (Exception ex)
            {
                response.SetError();
                ex.WriteLogExeption();
            }
            return response;
        }

        public TransactionResponse PersonaActualizarTipoCliente(TransactionEntityRequest<persona> entidad)
        {
            var response = new TransactionResponse();

            try
            {
                using (var transaction = new TransactionScope())
                {

                    //2.1 Insertamos la Persona
                    response = _personaRepository.ActualizarTipoCliente(entidad);

                    if (response.StateResult)
                    {
                        transaction.Complete();

                    }

                }

            }
            catch (Exception ex)
            {
                response.SetError();
                ex.WriteLogExeption();
            }
            return response;
        }

        public ResultEntityResponse<persona_listar> PersonarReniec(persona entidad)
        {
            var response = new ResultEntityResponse<persona_listar>();

            try
            {
                var persona = _personaRepository.PersonarReniec(entidad);
                if (persona != null)
                {
                    if (persona.PERSONA_FALLECIDA != null && !(bool)persona.PERSONA_FALLECIDA)
                    {
                        response.Data = persona;
                    }
                    else
                    {
                        response.StateResult = false;
                        response.Message = "El número de DNI pertenece a una persona fallecida";
                    }

                    //if (persona.FECHA_NACIMIENTO.Value.AddYears(18) > DateTime.Now)
                    //{
                    //    result.Add("El número de DNI corresponde a un menor de edad.");
                    //}
                }
                else
                {
                    response.StateResult = false;
                    response.Message = "El número de DNI no es válido";
                }

            }
            catch (Exception ex)
            {
                ex.WriteLogExeption();
            }
            return response;
        }
    }
}

