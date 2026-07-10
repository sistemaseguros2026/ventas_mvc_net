using VENTAS.Dominio.Entidades;
using VENTAS.Dominio.EntidadesTransaccionales;
using VENTAS.Infraestructura.Helper;
using VENTAS.Servicio.Interfaces;
using System;
using System.Web.Http;
using System.Net.Http;
using System.Net;
using VENTAS.Presentacion.Web.Helper;
using System.Linq;
using static VENTAS.Infraestructura.Helper.Funciones;
using System.Collections.Generic;
using System.Net.Http.Headers;

namespace VENTAS.Presentacion.Web.Controllers
{
    [RoutePrefix("Mantenimiento/Persona")]
    public class PersonaController : ApiController
    {
        private readonly IPersonaService _personaService;

        public PersonaController(IPersonaService personaService)
        {
            _personaService = personaService;
        }

        [HttpGet]
        [Route("Index")]
        public HttpResponseMessage Index()
        {
            var response = new HttpResponseMessage(HttpStatusCode.OK);
            var parsedView = HelperViewRender.RenderPartialView("~/Views/Mantenimiento/Persona/Index.cshtml");
            response.Content = new StringContent(parsedView, System.Text.Encoding.UTF8, "text/html");
            return response;
        }
        [HttpPost]
        [Route("ListarPaginado")]
        public PaginadoResponse<persona_listar> ListarPaginado([FromBody]PaginadoRequest<persona> request)
        {
            var response = new PaginadoResponse<persona_listar>();
            try
            {
                response = _personaService.PersonaListarPaginado(request);

            }
            catch (Exception ex)
            {
                response.SetError();
                ex.WriteLogExeption();
            }
            return response;

        }
        [HttpPost]
        [Route("Dar")]
        public ResultEntityResponse<persona_listar> Dar([FromBody]persona request)
        {
            var response = new ResultEntityResponse<persona_listar>();
            try
            {
                response = _personaService.PersonaDar(request);

            }
            catch (Exception ex)
            {
                response.SetError();
                ex.WriteLogExeption();
            }


            return response;
        }
        [HttpPost]
        [Route("ListarDomicilio")]
        public ResultEntityResponse<IEnumerable<persona_domicilio>> ListarDomicilio([FromBody]persona request)
        {
            var response = new ResultEntityResponse<IEnumerable<persona_domicilio>>();
            try
            {
                response = _personaService.ListarDomicilio(request);

            }
            catch (Exception ex)
            {
                response.SetError();
                ex.WriteLogExeption();
            }


            return response;
        }

        [HttpPost]
        [Route("Insert")]
        public TransactionResponse Insert([FromBody]persona request)
        {
            var response = new TransactionEntityResponse<persona>();
            try
            {
                var requestTransaction = new TransactionEntityRequest<persona>();
                requestTransaction.Data = request;
                requestTransaction.UsuarioId = HelperSession.UsuarioLogin.Usuario.ID_USUARIO;
                response = _personaService.PersonaInsertar(requestTransaction);

            }
            catch (Exception ex)
            {
                response.SetError();
                ex.WriteLogExeption();
            }


            return response;
        }

        [HttpPost]
        [Route("Update")]
        public TransactionResponse Update([FromBody]persona request)
        {
            var response = new TransactionResponse();
            try
            {
                var requestTransaction = new TransactionEntityRequest<persona>();
                requestTransaction.Data = request;
                requestTransaction.UsuarioId = HelperSession.UsuarioLogin.Usuario.ID_USUARIO;
                response = _personaService.PersonaActualizar(requestTransaction);

            }
            catch (Exception ex)
            {
                response.SetError();
                ex.WriteLogExeption();
            }


            return response;
        }
        [HttpPost]
        [Route("Delete")]
        public TransactionResponse Delete([FromBody]persona request)
        {
            var response = new TransactionResponse();
            try
            {
                var requestTransaction = new TransactionEntityRequest<persona>();
                requestTransaction.Data = request;
                requestTransaction.UsuarioId = HelperSession.UsuarioLogin.Usuario.ID_USUARIO;
                response = _personaService.PersonaEliminar(requestTransaction);

            }
            catch (Exception ex)
            {
                response.SetError();
                ex.WriteLogExeption();
            }


            return response;
        }

        [HttpPost]
        [Route("Excel")]
        public HttpResponseMessage Excel([FromBody]persona request)
        {
            try
            {
                var lista = _personaService.PersonaListar(request);

                if (lista.Data.Any())
                {
                    var templateColumns = new List<TemplateColumnsExport>();
                    templateColumns.Add(new TemplateColumnsExport { Field = "NOMBRE_COMPLETO", Name = "NOMBRES/RAZON SOCIAL", Width = 150 });
                    templateColumns.Add(new TemplateColumnsExport { Field = "ID_TIPO_DOCUMENTO_NOMBRE", Name = "TIPO DOCUMENTO", Width = 80 });
                    templateColumns.Add(new TemplateColumnsExport { Field = "NUMERO_DOCUMENTO", Name = "NUMERO DOCUMENTO", Width = 80 });
                    //templateColumns.Add(new TemplateColumnsExport { Field = "DIRECCION", Name = "DIRECCION", Width = 100 });
                    templateColumns.Add(new TemplateColumnsExport { Field = "ID_TIPO_PERSONA_NOMBRE", Name = "TIPO PERSONA", Width = 80 });
                    templateColumns.Add(new TemplateColumnsExport { Field = "EMAIL", Name = "EMAIL", Width = 100 });
                    templateColumns.Add(new TemplateColumnsExport { Field = "TELEFONO", Name = "TELEFONO", Width = 100 });
                    templateColumns.Add(new TemplateColumnsExport { Field = "CELULAR", Name = "CELULAR", Width = 100 });
                    
                    //templateColumns.Add(new TemplateColumnsExport { Field = "CON_NEGOCIO_RUC", Name = "RUC PERSONA CON NEGOCIO", Width = 80 });
                    //templateColumns.Add(new TemplateColumnsExport { Field = "CON_NEGOCIO_NOMBRE", Name = "NOMBRE COMERCIAL", Width = 100 });
                    templateColumns.Add(new TemplateColumnsExport { Field = "ID_CLASIFICACION_CLIENTE_NOMBRE", Name = "CLASIFICACIÓN CLIENTE", Width = 80 });
                    templateColumns.Add(new TemplateColumnsExport { Field = "ID_VENDEDOR_SUCURSAL_NOMBRE", Name = "VENDEDOR", Width = 80 });
                    templateColumns.Add(new TemplateColumnsExport { Field = "DIRECCION", Name = "DIRECCION", Width = 100 });
                    templateColumns.Add(new TemplateColumnsExport { Field = "DEPARTAMENTO", Name = "DEPARTAMENTO", Width = 100 });
                    templateColumns.Add(new TemplateColumnsExport { Field = "PROVINCIA", Name = "PROVINCIA", Width = 100 });
                    templateColumns.Add(new TemplateColumnsExport { Field = "DISTRITO", Name = "DISTRITO", Width = 100 });


                    var bytes = Funciones.GetExcelFromObject<persona_listar>("LISTADO DE PERSONAS", "PERSONAS", "", lista.Data, templateColumns);

                    HttpResponseMessage response = new HttpResponseMessage(HttpStatusCode.OK);
                    response.Content = new ByteArrayContent(bytes);
                    response.Content.Headers.ContentDisposition = new ContentDispositionHeaderValue("attachment");
                    response.Content.Headers.ContentType = new MediaTypeHeaderValue("application/vnd.openxmlformats-officedocument.spreadsheetml.sheet");
                    response.Content.Headers.ContentDisposition.FileName = $"Personas_{DateTime.Now.ToString("yyyyMMddHHmmss")}.xlsx";

                    return response;
                }
                else
                {
                    return new HttpResponseMessage(HttpStatusCode.NoContent);
                }

            }
            catch (Exception ex)
            {
                ex.WriteLogExeption();
                return new HttpResponseMessage(HttpStatusCode.BadRequest);
            }

        }

        [HttpPost]
        [Route("InsertEmpleado")]
        public TransactionResponse InsertEmpleado([FromBody]persona_listar request)
        {
            var response = new TransactionResponse();
            try
            {
                var requestTransaction = new TransactionEntityRequest<persona_listar>();
                requestTransaction.Data = request;
                requestTransaction.UsuarioId = HelperSession.UsuarioLogin.Usuario.ID_USUARIO;
                response = _personaService.EmpleadoInsertar(requestTransaction);

            }
            catch (Exception ex)
            {
                response.SetError();
                ex.WriteLogExeption();
            }


            return response;
        }
        [HttpPost]
        [Route("UpdateEmpleado")]
        public TransactionResponse UpdateEmpleado([FromBody]persona_listar request)
        {
            var response = new TransactionResponse();
            try
            {
                var requestTransaction = new TransactionEntityRequest<persona_listar>();
                requestTransaction.Data = request;
                requestTransaction.UsuarioId = HelperSession.UsuarioLogin.Usuario.ID_USUARIO;
                response = _personaService.EmpleadoActualizar(requestTransaction);

            }
            catch (Exception ex)
            {
                response.SetError();
                ex.WriteLogExeption();
            }


            return response;
        }
        [HttpPost]
        [Route("EmpleadoSucursalListar")]
        public ResultEntityResponse<IEnumerable<empleado_sucursal_listar>> EmpleadoSucursalListar([FromBody]empleado_sucursal_listar request)
        {
            var response = new ResultEntityResponse<IEnumerable<empleado_sucursal_listar>>();
            try
            {
                response = _personaService.EmpleadoSucursalListar(request);

            }
            catch (Exception ex)
            {
                response.SetError();
                ex.WriteLogExeption();
            }


            return response;
        }

        [HttpPost]
        [Route("UpdateTipoCliente")]
        public TransactionResponse UpdateTipoCliente([FromBody]persona request)
        {
            var response = new TransactionResponse();
            try
            {
                var requestTransaction = new TransactionEntityRequest<persona>();
                requestTransaction.Data = request;
                requestTransaction.UsuarioId = HelperSession.UsuarioLogin.Usuario.ID_USUARIO;
                response = _personaService.PersonaActualizarTipoCliente(requestTransaction);

            }
            catch (Exception ex)
            {
                response.SetError();
                ex.WriteLogExeption();
            }


            return response;
        }

        [HttpPost]
        [Route("PersonarReniec")]
        public ResultEntityResponse<persona_listar> PersonarReniec([FromBody]persona request)
        {
            var response = new ResultEntityResponse<persona_listar>();
            try
            {
                response = _personaService.PersonarReniec(request);


            }
            catch (Exception ex)
            {
                response.SetError();
                ex.WriteLogExeption();
            }


            return response;
        }
    }
}

