using VENTAS.Dominio.Entidades;
using VENTAS.Dominio.EntidadesTransaccionales;
using VENTAS.Infraestructura.Helper;
using VENTAS.Servicio.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Web.Http;
using VENTAS.Presentacion.Web.Helper;
using System.Text;

namespace VENTAS.Presentacion.Web.Controllers
{
    [RoutePrefix("Almacen/Articulo")]
    public class ArticuloController : ApiController
    {
        private readonly IArticuloService _articuloService;
        public ArticuloController(IArticuloService articuloService)
        {
            _articuloService = articuloService;
        }

        [HttpGet]
        [Route("Index")]
        public HttpResponseMessage Index()
        {
            var response = new HttpResponseMessage(HttpStatusCode.OK);
            var parsedView = HelperViewRender.RenderPartialView("~/Views/Almacen/Articulo/Index.cshtml");
            response.Content = new StringContent(parsedView, System.Text.Encoding.UTF8, "text/html");
            return response;
        }
        [HttpGet]
        [Route("Stock")]
        public HttpResponseMessage Stock()
        {
            var response = new HttpResponseMessage(HttpStatusCode.OK);
            var parsedView = HelperViewRender.RenderPartialView("~/Views/Almacen/Articulo/Stock.cshtml");
            response.Content = new StringContent(parsedView, System.Text.Encoding.UTF8, "text/html");
            return response;
        }
        [HttpPost]
        [Route("ListarPaginado")]
        public PaginadoResponse<articulo_listar> ListarPaginado([FromBody]PaginadoRequest<articulo> request)
        {
            var response = new PaginadoResponse<articulo_listar>();
            try
            {
                response = _articuloService.ArticuloListarPaginado(request);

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
        public ResultEntityResponse<articulo> Dar([FromBody]articulo request)
        {
            var response = new ResultEntityResponse<articulo>();
            try
            {
                response = _articuloService.ArticuloDar(request);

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
        public TransactionResponse Insert([FromBody]articulo_registrar request)
        {
            var response = new TransactionResponse();
            try
            {
                var requestTransaction = new TransactionEntityRequest<articulo>();
                requestTransaction.Data = request;
                requestTransaction.UsuarioId = HelperSession.UsuarioLogin.Usuario.ID_USUARIO;

                response = _articuloService.ArticuloInsertar(requestTransaction);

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
        public TransactionResponse Update([FromBody]articulo request)
        {
            var response = new TransactionResponse();
            try
            {
                var requestTransaction = new TransactionEntityRequest<articulo>();
                requestTransaction.Data = request;
                requestTransaction.UsuarioId = HelperSession.UsuarioLogin.Usuario.ID_USUARIO;
                response = _articuloService.ArticuloActualizar(requestTransaction);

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
        public TransactionResponse Delete([FromBody]articulo request)
        {
            var response = new TransactionResponse();
            try
            {
                var requestTransaction = new TransactionEntityRequest<articulo>();
                requestTransaction.Data = request;
                requestTransaction.UsuarioId = HelperSession.UsuarioLogin.Usuario.ID_USUARIO;
                response = _articuloService.ArticuloEliminar(requestTransaction);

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
        public HttpResponseMessage Excel([FromBody]articulo request)
        {
            try
            {
                var lista = _articuloService.ArticuloListar(request);

                if (lista.Data.Any())
                {
                    var templateColumns = new List<Funciones.TemplateColumnsExport>();

                    templateColumns.Add(new Funciones.TemplateColumnsExport { Field = "NOMBRE", Name = "NOMBRE", Width = 100 });
                    templateColumns.Add(new Funciones.TemplateColumnsExport { Field = "CODIGO", Name = "CODIGO", Width = 100 });
                    templateColumns.Add(new Funciones.TemplateColumnsExport { Field = "DESCRIPCION", Name = "DESCRIPCION", Width = 100 });
                    templateColumns.Add(new Funciones.TemplateColumnsExport { Field = "ID_UNIDAD_MEDIDA_NOMBRE", Name = "UNIDAD MEDIDA", Width = 100 });
                    templateColumns.Add(new Funciones.TemplateColumnsExport { Field = "ID_CATEGORIA_NOMBRE", Name = "CATEGORIA", Width = 100 });
                    templateColumns.Add(new Funciones.TemplateColumnsExport { Field = "IMAGEN", Name = "IMAGEN", Width = 100 });

                    var bytes = Funciones.GetExcelFromObject<articulo_listar>("LISTADO DE ARTICULO", "DATOS", null, lista.Data, templateColumns);

                    HttpResponseMessage response = new HttpResponseMessage(HttpStatusCode.OK);
                    response.Content = new ByteArrayContent(bytes);
                    response.Content.Headers.ContentDisposition = new ContentDispositionHeaderValue("attachment");
                    response.Content.Headers.ContentType = new MediaTypeHeaderValue("application/vnd.openxmlformats-officedocument.spreadsheetml.sheet");
                    response.Content.Headers.ContentDisposition.FileName = "Articulo.xlsx";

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

        #region STOCK
        [HttpPost]
        [Route("StockArticuloPaginado")]
        public PaginadoResponse<articulo_stock_listar> StockArticuloPaginado([FromBody]PaginadoRequest<articulo_stock_listar> request)
        {
            var response = new PaginadoResponse<articulo_stock_listar>();
            try
            {
                response = _articuloService.StockArticuloPaginado(request);

            }
            catch (Exception ex)
            {
                response.SetError();
                ex.WriteLogExeption();
            }


            return response;
        }
        [HttpPost]
        [Route("ActualizarStock")]
        public TransactionResponse ActualizarStock([FromBody]articulo_stock request)
        {
            var response = new TransactionResponse();
            try
            {
                var requestTransaction = new TransactionEntityRequest<articulo_stock>();
                requestTransaction.Data = request;
                requestTransaction.UsuarioId = HelperSession.UsuarioLogin.Usuario.ID_USUARIO;

                response = _articuloService.ActualizarStock(requestTransaction);

            }
            catch (Exception ex)
            {
                response.SetError();
                ex.WriteLogExeption();
            }


            return response;
        }
        [HttpPost]
        [Route("ExcelStock")]
        public HttpResponseMessage ExcelStock([FromBody]articulo_stock_listar request)
        {
            try
            {
                var lista = _articuloService.StockArticuloListar(request);

                if (lista.Data.Any())
                {
                    var templateColumns = new List<Funciones.TemplateColumnsExport>();

                    templateColumns.Add(new Funciones.TemplateColumnsExport { Field = "NOMBRE", Name = "NOMBRE", Width = 250 });
                    templateColumns.Add(new Funciones.TemplateColumnsExport { Field = "CODIGO", Name = "CODIGO", Width = 80 });
                    templateColumns.Add(new Funciones.TemplateColumnsExport { Field = "DESCRIPCION", Name = "DESCRIPCION", Width = 300 });
                    templateColumns.Add(new Funciones.TemplateColumnsExport { Field = "ID_UNIDAD_MEDIDA_NOMBRE", Name = "UNIDAD MEDIDA", Width = 100 });
                    templateColumns.Add(new Funciones.TemplateColumnsExport { Field = "ID_CATEGORIA_NOMBRE", Name = "CATEGORIA", Width = 100 });
                    templateColumns.Add(new Funciones.TemplateColumnsExport { Field = "STOCK_TOTAL", Name = "STOCK TOTAL", Width = 80 });
                    templateColumns.Add(new Funciones.TemplateColumnsExport { Field = "STOCK_MINIMO", Name = "STOCK MINIMO", Width = 80 });
                    templateColumns.Add(new Funciones.TemplateColumnsExport { Field = "PRECIO_VENTA_DISTRIBUIDOR", Name = "VENTA X MAYOR", Width = 150 });
                    templateColumns.Add(new Funciones.TemplateColumnsExport { Field = "PRECIO_VENTA_PUBLICO", Name = "VENTA X MENOR S/.", Width = 150 });
                    templateColumns.Add(new Funciones.TemplateColumnsExport { Field = "PRECIO_VENTA_CREDITO", Name = "VENTA A CRÉDITO S/.", Width = 150 });
                    var bytes = Funciones.GetExcelFromObject<articulo_stock_listar>("LISTADO DE STOCK ARTICULO", "STOCK", null, lista.Data, templateColumns);

                    HttpResponseMessage response = new HttpResponseMessage(HttpStatusCode.OK);
                    response.Content = new ByteArrayContent(bytes);
                    response.Content.Headers.ContentDisposition = new ContentDispositionHeaderValue("attachment");
                    response.Content.Headers.ContentType = new MediaTypeHeaderValue("application/vnd.openxmlformats-officedocument.spreadsheetml.sheet");
                    response.Content.Headers.ContentDisposition.FileName = "StockArticulo.xlsx";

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
        #endregion


        #region KARDEX
        [HttpPost]
        [Route("Kardex")]
        public HttpResponseMessage Kardex([FromBody]articulo_kardex_filter request)
        {
            try
            {
                var kardex = _articuloService.kardex(request);

                HttpResponseMessage response = new HttpResponseMessage(HttpStatusCode.OK);
                response.Content = new ByteArrayContent(kardex.Data);
                response.Content.Headers.ContentDisposition = new ContentDispositionHeaderValue("attachment");
                response.Content.Headers.ContentType = new MediaTypeHeaderValue("application/vnd.openxmlformats-officedocument.spreadsheetml.sheet");
                response.Content.Headers.ContentDisposition.FileName = $"kardex_{request.CODIGO_ARTICULO}_{DateTime.Now.ToString("HHmm")}.xlsx";

                return response;
            }
            catch (Exception ex)
            {
                ex.WriteLogExeption();
                return new HttpResponseMessage(HttpStatusCode.InternalServerError);
            }

        }
        #endregion
    }
}

