using VENTAS.Dominio.Entidades;
using VENTAS.Dominio.EntidadesTransaccionales;
using VENTAS.Infraestructura.Helper;
using VENTAS.Servicio.Interfaces;
using System;
using System.Linq;
using System.Web.Http;
using System.Net.Http;
using VENTAS.Presentacion.Web.Helper;
using System.Web;
using VENTAS.Helper;
using System.Collections.Generic;
using System.Net;
using System.Net.Http.Headers;

namespace VENTAS.Presentacion.Web.Controllers
{
    [RoutePrefix("Ventas/Pedido")]
    public class PedidoController : ApiController
    {
        private readonly IPedidoService _pedidoService;
        public PedidoController(IPedidoService pedidoService)
        {
            _pedidoService = pedidoService;
        }
        [HttpGet]
        [Route("Pedido")]
        public HttpResponseMessage Index()
        {
            var response = new HttpResponseMessage(HttpStatusCode.OK);
            var parsedView = HelperViewRender.RenderPartialView("~/Views/Ventas/Venta/Pedido.cshtml");
            response.Content = new StringContent(parsedView, System.Text.Encoding.UTF8, "text/html");
            return response;
        }
        [HttpPost]
        [Route("ListarPaginado")]
        public PaginadoResponse<venta_listar> ListarPaginado([FromBody]PaginadoRequest<pedido_listar> request)
        {
            var response = new PaginadoResponse<venta_listar>();
            try
            {
                var usuarioSesion = HelperSession.UsuarioLogin.Usuario;
                if (!string.IsNullOrEmpty(usuarioSesion.ID_ROL))
                {
                    if (usuarioSesion.ID_ROL == Dominio.Enumerados.Rol.VENDEDOR)
                    {
                        if (!string.IsNullOrEmpty(usuarioSesion.ID_EMPLEADO_SUCURSAL))
                        {
                            request.Data.ID_EMPLEADO_SUCURSAL = usuarioSesion.ID_EMPLEADO_SUCURSAL;
                            response = _pedidoService.PedidoListarPaginado(request);
                        }
                        else
                        {
                            response.StateResult = false;
                            response.Message = "Su usuario no tiene asignado un Empleado.<br/> Por favor comuniquese con el administrador";

                        }

                    }
                    else
                    {
                        response = _pedidoService.PedidoListarPaginado(request);
                    }


                }
                else
                {
                    response.StateResult = false;
                    response.Message = "Ud. no cuenta con un Rol para registrar ventas.<br/> Por favor comuniquese con el administrador";

                }
                //ID_EMPLEADO_SUCURSAL

            }
            catch (Exception ex)
            {
                response.SetError();
                ex.WriteLogExeption();
            }


            return response;
        }
        [HttpPost]
        [Route("ListarDataTable")]
        public DataTableResponse<venta_listar> ListarDataTable([FromBody] DataTableRequest<pedido_listar> request)
        {
            var response = new DataTableResponse<venta_listar>();

            try
            {
                var pageSize = request.length <= 0 ? 10 : request.length;
                var pageNumber = (request.start / pageSize) + 1;

                var filtro = request.filtro ?? new pedido_listar();

                if (!string.IsNullOrEmpty(request.search?.value))
                {
                    filtro.NUMERO_PEDIDO = request.search.value;
                }

                var paginadoRequest = new PaginadoRequest<pedido_listar>
                {
                    Data = filtro,
                    PageNumber = pageNumber,
                    PageSize = pageSize
                };

                var usuarioSesion = HelperSession.UsuarioLogin.Usuario;

                if (!string.IsNullOrEmpty(usuarioSesion.ID_ROL))
                {
                    if (usuarioSesion.ID_ROL == Dominio.Enumerados.Rol.VENDEDOR)
                    {
                        if (!string.IsNullOrEmpty(usuarioSesion.ID_EMPLEADO_SUCURSAL))
                        {
                            paginadoRequest.Data.ID_EMPLEADO_SUCURSAL = usuarioSesion.ID_EMPLEADO_SUCURSAL;
                        }
                        else
                        {
                            response.draw = request.draw;
                            response.recordsTotal = 0;
                            response.recordsFiltered = 0;
                            response.data = new List<venta_listar>();
                            response.error = "Su usuario no tiene asignado un Empleado.";
                            return response;
                        }
                    }
                }
                else
                {
                    response.draw = request.draw;
                    response.recordsTotal = 0;
                    response.recordsFiltered = 0;
                    response.data = new List<venta_listar>();
                    response.error = "Ud. no cuenta con un Rol para registrar ventas.";
                    return response;
                }

                var result = _pedidoService.PedidoListarPaginado(paginadoRequest);

                response.draw = request.draw;
                response.recordsTotal = result.Data != null ? result.Data.TotalRows : 0;
                response.recordsFiltered = result.Data != null ? result.Data.TotalRows : 0;
                response.data = result.Data != null ? result.Data.Data : new List<venta_listar>();
            }
            catch (Exception ex)
            {
                ex.WriteLogExeption();
                response.draw = request != null ? request.draw : 0;
                response.recordsTotal = 0;
                response.recordsFiltered = 0;
                response.data = new List<venta_listar>();
                response.error = "Ocurrió un error al listar pedidos.";
            }

            return response;
        }

        [HttpPost]
        [Route("Dar")]
        public ResultEntityResponse<venta_listar> Dar([FromBody]pedido request)
        {
            var response = new ResultEntityResponse<venta_listar>();
            try
            {
                response = _pedidoService.PedidoDar(request);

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
        public TransactionResponse Insert([FromBody]pedido_registrar request)
        {
            var response = new TransactionResponse();
            try
            {
                var usuarioSesion = HelperSession.UsuarioLogin.Usuario;
                var requestTransaction = new TransactionEntityRequest<pedido_registrar>();
                requestTransaction.Data = request;
                requestTransaction.UsuarioId = usuarioSesion.ID_USUARIO;

                if (!string.IsNullOrEmpty(usuarioSesion.ID_ROL))
                {
                    if (usuarioSesion.ID_ROL == Dominio.Enumerados.Rol.VENDEDOR)
                    {
                        if (!string.IsNullOrEmpty(usuarioSesion.ID_EMPLEADO_SUCURSAL))
                        {
                            request.ID_EMPLEADO_SUCURSAL = usuarioSesion.ID_EMPLEADO_SUCURSAL;
                            response = _pedidoService.PedidoInsertar(requestTransaction);
                        }
                        else
                        {
                            response.StateResult = false;
                            response.Message = "Su usuario no tiene asignado un Empleado.<br/> Por favor comuniquese con el administrador";

                        }

                    }
                    else
                    {
                        response = _pedidoService.PedidoInsertar(requestTransaction);
                    }


                }
                else
                {
                    response.StateResult = false;
                    response.Message = "Ud. no cuenta con un Rol para registrar pedidos.<br/> Por favor comuniquese con el administrador";

                }





            }
            catch (Exception ex)
            {
                response.SetError();
                ex.WriteLogExeption();
            }


            return response;
        }
        [HttpPost]
        [Route("PedidoImprimir")]
        public HttpResponseMessage PedidoImprimir([FromBody]pedido request)
        {
            try
            {
                var data = _pedidoService.PedidoImprimir(request.ID_PEDIDO);

                var reporte = new ReportManager { ReportPath = HttpContext.Current.Server.MapPath("~/Reportes/Comprobantes/PedidoVenta.rdlc"), ReportFormat = "PDF" };

                //*****Data Source******//
                var listCabe = new List<pedido_imprimir_cabecera>();//Esto necesisata ir como lista
                listCabe.Add(data.Data.Cabecera);

                var ds = new Dictionary<string, object>();

                ds.Add("dsCabecera", listCabe);
                ds.Add("dsDetalle", data.Data.Detalle);

                //*****Parameters******//
                var param = new Dictionary<string, string>();
                var totalVenta = data.Data.Detalle.Sum(x => x.PRECIO_VENTA_TOTAL);
                param.Add("TOTAL_VENTA_STRING", Funciones.ConvertNumericToGlosa(totalVenta));

                var bytes = reporte.CargarByteFromReporteLocal(ds, param);
                //*************************************************************************

                HttpResponseMessage response = new HttpResponseMessage(HttpStatusCode.OK);
                response.Content = new ByteArrayContent(bytes);
                response.Content.Headers.ContentDisposition = new ContentDispositionHeaderValue("attachment");
                response.Content.Headers.ContentType = new MediaTypeHeaderValue("application/pdf");
                response.Content.Headers.ContentDisposition.FileName = string.Format("{0}.pdf", data.Data.Cabecera.NUMERO_PEDIDO);

                return response;


            }
            catch (Exception ex)
            {
                ex.WriteLogExeption();
                return new HttpResponseMessage(HttpStatusCode.BadRequest);
            }

        }
        [HttpPost]
        [Route("Delete")]
        public TransactionResponse Delete([FromBody]pedido request)
        {
            var response = new TransactionResponse();
            try
            {
                var usuarioSesion = HelperSession.UsuarioLogin.Usuario;
                request.USUARIO_CREACION = usuarioSesion.ID_USUARIO;
                response = _pedidoService.PedidoEliminar(request);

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

