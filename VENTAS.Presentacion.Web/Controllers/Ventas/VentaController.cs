using VENTAS.Dominio.Entidades;
using VENTAS.Dominio.EntidadesTransaccionales;
using VENTAS.Infraestructura.Helper;
using VENTAS.Servicio.Interfaces;
using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Web.Http;
using System.Web.UI;
using VENTAS.Helper;
using VENTAS.Presentacion.Web.Helper;
using System.Linq;
using System.Web;
using Microsoft.Reporting.WebForms;
using System.Threading.Tasks;

namespace VENTAS.Presentacion.Web.Controllers
{
    [RoutePrefix("Ventas/Venta")]
    public class VentaController : ApiController
    {
        private readonly IVentaService _ventaService;
        public VentaController(IVentaService ventaService)
        {
            _ventaService = ventaService;
        }

        //[HttpGet]
        //[Route("Venta")]
        //public HttpResponseMessage Index()
        //{
        //    var response = new HttpResponseMessage(HttpStatusCode.OK);
        //    var parsedView = HelperViewRender.RenderPartialView("~/Views/Ventas/Venta/Venta.cshtml");
        //    response.Content = new StringContent(parsedView, System.Text.Encoding.UTF8, "text/html");
        //    return response;
        //}

        #region LISTAR
        [HttpPost]
        [Route("ArticuloListarPaginado")]
        public PaginadoResponse<articulo_stock_listar> ArticuloListarPaginado([FromBody]PaginadoRequest<articulo_stock_listar> request)
        {
            var response = new PaginadoResponse<articulo_stock_listar>();
            try
            {
                response = _ventaService.ArticuloListarPaginado(request);

            }
            catch (Exception ex)
            {
                response.SetError();
                ex.WriteLogExeption();
            }


            return response;
        }

        [HttpPost]
        [Route("ListarPaginado")]
        public PaginadoResponse<venta_listar> ListarPaginado([FromBody]PaginadoRequest<venta_listar> request)
        {
            var response = new PaginadoResponse<venta_listar>();
            try
            {
                response = _ventaService.VentaListarPaginado(request);

            }
            catch (Exception ex)
            {
                response.SetError();
                ex.WriteLogExeption();
            }


            return response;
        }

        [HttpPost]
        [Route("ListarEmpleadoSucursal")]
        public ResultEntityResponse<IEnumerable<empleado_sucursal_listar>> ListarEmpleadoSucursal([FromBody]empleado_sucursal request)
        {
            var response = new ResultEntityResponse<IEnumerable<empleado_sucursal_listar>>();
            try
            {
                response.Data = _ventaService.ListarEmpleadoSucursal(request);

            }
            catch (Exception ex)
            {
                response.SetError();
                ex.WriteLogExeption();
            }


            return response;
        }

        [HttpPost]
        [Route("ListarDepartamentos")]
        public ResultEntityResponse<IEnumerable<ubigeo>> ListarDepartamentos()
        {
            var response = new ResultEntityResponse<IEnumerable<ubigeo>>();
            try
            {
                response.Data = _ventaService.ListarDepartamentos();

            }
            catch (Exception ex)
            {
                response.SetError();
                ex.WriteLogExeption();
            }


            return response;
        }
        [HttpPost]
        [Route("ListarProvincias")]
        public ResultEntityResponse<IEnumerable<ubigeo>> ListarProvincias([FromBody]ubigeo request)
        {
            var response = new ResultEntityResponse<IEnumerable<ubigeo>>();
            try
            {
                response.Data = _ventaService.ListarProvincias(request);

            }
            catch (Exception ex)
            {
                response.SetError();
                ex.WriteLogExeption();
            }


            return response;
        }
        [HttpPost]
        [Route("ListarDistritos")]
        public ResultEntityResponse<IEnumerable<ubigeo>> ListarDistritos([FromBody]ubigeo request)
        {
            var response = new ResultEntityResponse<IEnumerable<ubigeo>>();
            try
            {
                response.Data = _ventaService.ListarDistritos(request);

            }
            catch (Exception ex)
            {
                response.SetError();
                ex.WriteLogExeption();
            }


            return response;
        }
        #endregion

        #region INSERTAR
        [HttpPost]
        [Route("VentaElectronicaInsert")]
        public TransactionResponse VentaElectronicaInsert([FromBody]venta_registrar request)
        {
            var response = new TransactionResponse();
            try
            {
                var usuarioSesion = HelperSession.UsuarioLogin.Usuario;
                var requestTransaction = new TransactionEntityRequest<venta_registrar>();
                requestTransaction.Data = request;
                requestTransaction.UsuarioId = usuarioSesion.ID_USUARIO;
               

                if (!string.IsNullOrEmpty(usuarioSesion.ID_ROL))
                {
                    if (!string.IsNullOrEmpty(usuarioSesion.ID_EMPLEADO_SUCURSAL))
                    {
                        if (string.IsNullOrEmpty(request.ID_EMPLEADO_SUCURSAL))
                        {
                            request.ID_EMPLEADO_SUCURSAL = usuarioSesion.ID_EMPLEADO_SUCURSAL;
                            request.Pedido.ID_EMPLEADO_SUCURSAL = usuarioSesion.ID_EMPLEADO_SUCURSAL;
                        }

                        response = _ventaService.VentaElectronicaInsert(requestTransaction);
                    }
                    else
                    {
                        response.StateResult = false;
                        response.Message = "Su usuario aún no está asignado a un Empleado.<br/> Por favor comuniquese con el administrador";

                    }


                }
                else
                {
                    response.StateResult = false;
                    response.Message = "Ud. no cuenta con un Rol para realizar ventas.<br/> Por favor comuniquese con el administrador";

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
        [Route("VentaManualInsert")]
        public TransactionResponse VentaManualInsert([FromBody]venta_registrar request)
        {
            var response = new TransactionResponse();
            try
            {
                var usuarioSesion = HelperSession.UsuarioLogin.Usuario;
                var requestTransaction = new TransactionEntityRequest<venta_registrar>();
                requestTransaction.Data = request;
                requestTransaction.UsuarioId = usuarioSesion.ID_USUARIO;
                

                if (!string.IsNullOrEmpty(usuarioSesion.ID_ROL))
                {
                    if (!string.IsNullOrEmpty(usuarioSesion.ID_EMPLEADO_SUCURSAL))
                    {
                        if (string.IsNullOrEmpty(request.ID_EMPLEADO_SUCURSAL))
                        {
                            request.ID_EMPLEADO_SUCURSAL = usuarioSesion.ID_EMPLEADO_SUCURSAL;
                            request.Pedido.ID_EMPLEADO_SUCURSAL = usuarioSesion.ID_EMPLEADO_SUCURSAL;
                        }

                        response = _ventaService.VentaManualInsert(requestTransaction);
                    }
                    else
                    {
                        response.StateResult = false;
                        response.Message = "Su usuario aún no está asignado a un Empleado.<br/> Por favor comuniquese con el administrador";

                    }


                }
                else
                {
                    response.StateResult = false;
                    response.Message = "Ud. no cuenta con un Rol para realizar ventas.<br/> Por favor comuniquese con el administrador";

                }

            }
            catch (Exception ex)
            {
                response.SetError();
                ex.WriteLogExeption();
            }


            return response;
        }

        #endregion

        #region INPRIMIR
        [HttpPost]
        [Route("VentaElectronicaImprimir")]
        public HttpResponseMessage VentaElectronicaImprimir([FromBody]venta request)
        {
            try
            {
                var data = _ventaService.GetDatosImprimir(request.ID_VENTA);

                if (data.StateResult == false && data.Data.Cabecera.CodigoHash == null)
                {
                    var responseSunat = Request.CreateResponse<ResultResponse>(HttpStatusCode.OK, new ResultResponse() { Message = data.Message }, "application/json");
                    return responseSunat;
                }

                var reporte = new ReportManager { ReportPath = HttpContext.Current.Server.MapPath("~/Reportes/Comprobantes/BoletaElectronica.rdlc"), ReportFormat = "PDF" };

                //*****Data Source******//
                var listCabe = new List<boleta_cabecera>();//Esto necesisata ir como lista
                listCabe.Add(data.Data.Cabecera);

                var ds = new Dictionary<string, object>();

                ds.Add("dsCabecera", listCabe);
                ds.Add("dsDetalle", data.Data.Detalle);

                //*****Parameters******//
                var param = new Dictionary<string, string>();
                param.Add("TOTAL_VENTA_STRING", Funciones.ConvertNumericToGlosa(data.Data.Cabecera.TOTAL_VENTA.Value));
                param.Add("CodigoHash", data.Data.Cabecera.CodigoHash);
                param.Add("CodigoBarra", data.Data.Cabecera.CodigoBarra);

                var bytes = reporte.CargarByteFromReporteLocal(ds, param);
                //*************************************************************************

                HttpResponseMessage response = new HttpResponseMessage(HttpStatusCode.OK);
                response.Content = new ByteArrayContent(bytes);
                response.Content.Headers.ContentDisposition = new ContentDispositionHeaderValue("attachment");
                response.Content.Headers.ContentType = new MediaTypeHeaderValue("application/pdf");
                response.Content.Headers.ContentDisposition.FileName = string.Format("{0}-{1}.pdf", data.Data.Cabecera.SERIE_COMPROBANTE, data.Data.Cabecera.NUMERO_COMPROBANTE);

                return response;


            }
            catch (Exception ex)
            {
                ex.WriteLogExeption();
                return new HttpResponseMessage(HttpStatusCode.OK);


            }

        }

        [HttpPost]
        [Route("VentaManualImprimir")]
        public HttpResponseMessage VentaManualImprimir([FromBody]venta request)
        {
            try
            {
                var data = _ventaService.GetDatosImprimir(request.ID_VENTA);

                var reporte = new ReportManager { ReportPath = HttpContext.Current.Server.MapPath("~/Reportes/Comprobantes/BoletaManual.rdlc"), ReportFormat = "PDF" };

                //*****Data Source******//
                var listCabe = new List<boleta_cabecera>();//Esto necesisata ir como lista
                listCabe.Add(data.Data.Cabecera);

                var ds = new Dictionary<string, object>();

                ds.Add("dsCabecera", listCabe);
                ds.Add("dsDetalle", data.Data.Detalle);

                //*****Parameters******//
                var param = new Dictionary<string, string>();
                param.Add("TOTAL_VENTA_STRING", Funciones.ConvertNumericToGlosa(data.Data.Cabecera.TOTAL_VENTA.Value));


                var bytes = reporte.CargarByteFromReporteLocal(ds, param);
                //*************************************************************************

                HttpResponseMessage response = new HttpResponseMessage(HttpStatusCode.OK);
                response.Content = new ByteArrayContent(bytes);
                response.Content.Headers.ContentDisposition = new ContentDispositionHeaderValue("attachment");
                response.Content.Headers.ContentType = new MediaTypeHeaderValue("application/pdf");
                response.Content.Headers.ContentDisposition.FileName = string.Format("{0}-{1}.pdf", data.Data.Cabecera.SERIE_COMPROBANTE, data.Data.Cabecera.NUMERO_COMPROBANTE);

                return response;


            }
            catch (Exception ex)
            {
                ex.WriteLogExeption();
                return new HttpResponseMessage(HttpStatusCode.BadRequest);
            }

        }

        [HttpPost]
        [Route("VentaElectronicaExcel")]
        public HttpResponseMessage VentaElectronicaExcel([FromBody]venta request)
        {
            try
            {
                var venta = _ventaService.GetVentaImprimirExcel(request.ID_VENTA);

                HttpResponseMessage response = new HttpResponseMessage(HttpStatusCode.OK);
                response.Content = new ByteArrayContent(venta.Data.Value);
                response.Content.Headers.ContentDisposition = new ContentDispositionHeaderValue("attachment");
                response.Content.Headers.ContentType = new MediaTypeHeaderValue("application/vnd.openxmlformats-officedocument.spreadsheetml.sheet");
                response.Content.Headers.ContentDisposition.FileName = $"{venta.Data.Key}-{DateTime.Now.ToString("mmss")}.xlsx";

                return response;


            }
            catch (Exception ex)
            {
                ex.WriteLogExeption();
                return new HttpResponseMessage(HttpStatusCode.OK);


            }

        }

        [HttpPost]
        [Route("GenerarCodigoQr")]
        public ResultEntityResponse<object> GenerarCodigoQr([FromBody]facturador_sunat request)
        {
            var response = new ResultEntityResponse<object>();
            try
            {
                response.Data = _ventaService.GenerarCodigoQr(request);

            }
            catch (Exception ex)
            {
                response.SetError();
                ex.WriteLogExeption();
            }


            return response;
        }
        [HttpPost]
        [Route("GenerarCodigoPdf417")]
        public ResultEntityResponse<object> GenerarCodigoPdf417([FromBody]facturador_sunat request)
        {
            var response = new ResultEntityResponse<object>();
            try
            {
                response.Data = _ventaService.GenerarCodigoPdf417(request);

            }
            catch (Exception ex)
            {
                response.SetError();
                ex.WriteLogExeption();
            }


            return response;
        }
        #endregion

        #region SUNAT
        [HttpPost]
        [Route("GetDatosFacturadorSunat")]
        public ResultEntityResponse<facturador_sunat> GetDatosFacturadorSunat([FromBody]facturador_sunat request)
        {
            var response = new ResultEntityResponse<facturador_sunat>();
            try
            {
                response = _ventaService.GetDatosFacturadorSunat(request);

            }
            catch (Exception ex)
            {
                response.SetError();
                ex.WriteLogExeption();
            }


            return response;
        }
        [HttpPost]
        [Route("VerificarXmlGeneradoFacturadorSunat")]
        public ResultEntityResponse<bool> VerificarXmlGeneradoFacturadorSunat([FromBody]facturador_sunat request)
        {
            var response = new ResultEntityResponse<bool>();
            try
            {
                response = _ventaService.VerificarXmlGeneradoFacturadorSunat(request);

            }
            catch (Exception ex)
            {
                response.SetError();
                ex.WriteLogExeption();
            }


            return response;
        }
        #endregion


        [HttpPost]
        [Route("Excel")]
        public HttpResponseMessage Excel([FromBody]PaginadoRequest<venta_listar> request)
        {
            try
            {
                var lista = _ventaService.VentaListarPaginado(request);

                if (lista.Data.Data.Any())
                {
                    var templateColumns = new List<Funciones.TemplateColumnsExport>();

                    templateColumns.Add(new Funciones.TemplateColumnsExport { Field = "NUMERO_DOCUMENTO_CLIENTE_COMPLETO", Name = "DNI/RUC", Width = 100 });
                    templateColumns.Add(new Funciones.TemplateColumnsExport { Field = "NOMBRES_CLIENTE_COMPLETO", Name = "CLIENTE", Width = 100 });
                    templateColumns.Add(new Funciones.TemplateColumnsExport { Field = "NOMBRES_EMPLEADO_COMPLETO", Name = "VENDEDOR", Width = 100 });
                    templateColumns.Add(new Funciones.TemplateColumnsExport { Field = "ID_TIPO_COMPROBANTE_NOMBRE", Name = "TIPO COMPROBANTE", Width = 100 });
                    templateColumns.Add(new Funciones.TemplateColumnsExport { Field = "SERIE_COMPROBANTE", Name = "SERIE", Width = 100 });
                    templateColumns.Add(new Funciones.TemplateColumnsExport { Field = "NUMERO_COMPROBANTE", Name = "NUMERO", Width = 100 });
                    templateColumns.Add(new Funciones.TemplateColumnsExport { Field = "FECHA_VENTA", Name = "FECHA VENTA", Width = 100,Format = "dd/MM/yyyy"});
                    templateColumns.Add(new Funciones.TemplateColumnsExport { Field = "ID_TIPO_VENTA_DESC", Name = "FORMA PAGO", Width = 100 });
                    templateColumns.Add(new Funciones.TemplateColumnsExport { Field = "TOTAL_VENTA", Name = "TOTAL S/.", Width = 100,Format = "###,###,##0.00"});
                    templateColumns.Add(new Funciones.TemplateColumnsExport { Field = "ESTADO_PAGO_NOMBRE", Name = "ESTADO", Width = 100 });

                    var bytes = Funciones.GetExcelFromObject<venta_listar>("LISTADO DE VENTAS", "DATOS", null, lista.Data.Data, templateColumns);

                    HttpResponseMessage response = new HttpResponseMessage(HttpStatusCode.OK);
                    response.Content = new ByteArrayContent(bytes);
                    response.Content.Headers.ContentDisposition = new ContentDispositionHeaderValue("attachment");
                    response.Content.Headers.ContentType = new MediaTypeHeaderValue("application/vnd.openxmlformats-officedocument.spreadsheetml.sheet");
                    response.Content.Headers.ContentDisposition.FileName = $"Ventas_{DateTime.Now.ToString("yy-mm-dd-HHmmss")}.xlsx";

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





    }
}

