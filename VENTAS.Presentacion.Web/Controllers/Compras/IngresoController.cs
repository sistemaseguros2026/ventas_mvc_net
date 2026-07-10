using VENTAS.Dominio.Entidades;
using VENTAS.Dominio.EntidadesTransaccionales;
using VENTAS.Infraestructura.Helper;
using VENTAS.Servicio.Interfaces;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Web;
using System.Web.Http;
using OfficeOpenXml;
using OfficeOpenXml.Style;
using iTextSharp.text;
using iTextSharp.text.pdf;
using Font = iTextSharp.text.Font;
using VENTAS.Presentacion.Web.Helper;

namespace VENTAS.Presentacion.Web.Controllers
{
    [RoutePrefix("Compras/Ingreso")]
    public class IngresoController : ApiController
    {
        private readonly IIngresoService _ingresoService;
        public IngresoController(IIngresoService ingresoService)
        {
            _ingresoService = ingresoService;
        }

        //[HttpGet]
        //[Route("Index")]
        //public HelperActionResult Proveedor()
        //{
        //    return new HelperActionResult("Views/Compras/Ingreso/Index.cshtml");
        //}
        //[HttpGet]
        //[Route("Index")]
        //public HttpResponseMessage Index()
        //{
        //    var response = new HttpResponseMessage(HttpStatusCode.OK);
        //    var parsedView = HelperViewRender.RenderPartialView("~/Views/Compras/Ingreso/Index.cshtml");
        //    response.Content = new StringContent(parsedView, System.Text.Encoding.UTF8, "text/html");
        //    return response;
        //}


        [HttpPost]
        [Route("ListarPaginado")]
        public PaginadoResponse<ingreso_listar> ListarPaginado([FromBody]PaginadoRequest<ingreso_listar> request)
        {
            var response = new PaginadoResponse<ingreso_listar>();
            try
            {
                response = _ingresoService.IngresoListarPaginado(request);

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
        public ResultEntityResponse<ingreso_dar> Dar([FromBody]ingreso request)
        {
            var response = new ResultEntityResponse<ingreso_dar>();
            try
            {
                response = _ingresoService.IngresoDar(request);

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
        public TransactionResponse Insert([FromBody]ingreso_registrar request)
        {
            var response = new TransactionResponse();
            try
            {
                var requestTransaction = new TransactionEntityRequest<ingreso_registrar>();
                requestTransaction.Data = request;
                requestTransaction.UsuarioId = HelperSession.UsuarioLogin.Usuario.ID_USUARIO;
                response = _ingresoService.IngresoInsertar(requestTransaction);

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
        public TransactionResponse Update([FromBody]ingreso_registrar request)
        {
            var response = new TransactionResponse();
            try
            {
                var requestTransaction = new TransactionEntityRequest<ingreso_registrar>();
                requestTransaction.Data = request;
                requestTransaction.UsuarioId = HelperSession.UsuarioLogin.Usuario.ID_USUARIO;
                response = _ingresoService.IngresoActualizar(requestTransaction);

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
        public TransactionResponse Delete([FromBody]ingreso_registrar request)
        {
            var response = new TransactionResponse();
            try
            {
                var requestTransaction = new TransactionEntityRequest<ingreso_registrar>();
                requestTransaction.Data = request;
                requestTransaction.UsuarioId = HelperSession.UsuarioLogin.Usuario.ID_USUARIO;
                response = _ingresoService.IngresoEliminar(requestTransaction);

            }
            catch (Exception ex)
            {
                response.SetError();
                ex.WriteLogExeption();
            }


            return response;
        }
        [HttpPost]
        [Route("Cerrar")]
        public TransactionResponse Cerrar([FromBody]ingreso_registrar request)
        {
            var response = new TransactionResponse();
            try
            {
                var requestTransaction = new TransactionEntityRequest<ingreso_registrar>();
                requestTransaction.Data = request;
                requestTransaction.UsuarioId = HelperSession.UsuarioLogin.Usuario.ID_USUARIO;
                response = _ingresoService.IngresoCerrar(requestTransaction);

            }
            catch (Exception ex)
            {
                response.SetError();
                ex.WriteLogExeption();
            }


            return response;
        }

        [HttpPost]
        [Route("ArticuloListarPaginado")]
        public PaginadoResponse<articulo_stock_listar> ArticuloListarPaginado([FromBody]PaginadoRequest<articulo_stock_listar> request)
        {
            var response = new PaginadoResponse<articulo_stock_listar>();
            try
            {
                response = _ingresoService.ArticuloListarPaginado(request);

            }
            catch (Exception ex)
            {
                response.SetError();
                ex.WriteLogExeption();
            }


            return response;
        }


        [HttpPost]
        [Route("IngresoDetalleListar")]
        public ResultEntityResponse<IEnumerable<ingreso_detalle_listar>> IngresoDetalleListar([FromBody]ingreso request)
        {
            var response = new ResultEntityResponse<IEnumerable<ingreso_detalle_listar>>();
            try
            {
                response = _ingresoService.IngresoDetalleListar(request);

            }
            catch (Exception ex)
            {
                response.SetError();
                ex.WriteLogExeption();
            }

            return response;
        }


        [HttpPost]
        [Route("PrintItemExcel")]
        public HttpResponseMessage PrintItemExcel([FromBody]ingreso request)
        {
            try
            {
                var ingreso = _ingresoService.IngresoDar(request);

                if (ingreso != null)
                {
                    byte[] bytes = null;
                    using (var excel = new ExcelPackage())
                    {
                        excel.Workbook.Properties.Title = "Sistema de Ventas";
                        excel.Workbook.Properties.Author = "Sistema de Ventas";
                        excel.Workbook.Properties.Comments = "Es archivo es propiedad de alcartech";
                        excel.Workbook.Properties.Company = "alcartech";

                        var sheet = excel.Workbook.Worksheets.Add("INGRESO_ALMACEN");
                        int rowIndex = 1;

                        //Titulo Reporte
                        using (ExcelRange rng = sheet.Cells["C1:F1"])
                        {
                            rng.Merge = true;
                            rng.Value = string.Format("{0}", "Ingreso de Articulos a Almacen");
                            rng.Style.VerticalAlignment = ExcelVerticalAlignment.Center;
                            rng.Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                            rng.Style.WrapText = true;
                            rng.Style.Font.Size = 12;
                            rng.Style.Font.Bold = true;
                        }


                        //Fecha
                        rowIndex = 1;
                        sheet.Cells[rowIndex, 9].Style.Font.Size = 10;
                        sheet.Cells[rowIndex, 9].Style.Font.Bold = true;
                        sheet.Cells[rowIndex, 9].Value = "Fecha: " + DateTime.Now.ToString("dd/MM/yyyy hh:mm:ss tt");

                        //Nro. Registros
                        rowIndex++;
                        sheet.Cells[rowIndex, 9].Style.Font.Size = 10;
                        sheet.Cells[rowIndex, 9].Style.Font.Bold = true;
                        sheet.Cells[rowIndex, 9].Value = "Nº Registros: " + ingreso.Data.Articulos.Count();

                        //******************DATOS DEL INGRESO************************//
                        #region
                        //Codigo ingreso
                        rowIndex++;
                        sheet.Cells[rowIndex, 1].Style.Font.Size = 10;
                        sheet.Cells[rowIndex, 1].Style.Font.Bold = true;
                        sheet.Cells[rowIndex, 1].Value = "Codigo de Ingreso: ";

                        sheet.Cells[rowIndex, 2].Style.Font.Size = 10;
                        sheet.Cells[rowIndex, 2].Value = ingreso.Data.ID_INGRESO;

                        //Fecha
                        sheet.Cells[rowIndex, 3].Style.Font.Size = 10;
                        sheet.Cells[rowIndex, 3].Style.Font.Bold = true;
                        sheet.Cells[rowIndex, 3].Value = "Fecha Ingreso: ";

                        sheet.Cells[rowIndex, 4].Style.Font.Size = 10;
                        sheet.Cells[rowIndex, 4].Value = ingreso.Data.FECHA_INGRESO != null ? ingreso.Data.FECHA_INGRESO.Value.ToString("dd/MM/yyyy") : "";

                        //Impuesto
                        sheet.Cells[rowIndex, 5].Style.Font.Size = 10;
                        sheet.Cells[rowIndex, 5].Style.Font.Bold = true;
                        sheet.Cells[rowIndex, 5].Value = "Impuesto: ";

                        sheet.Cells[rowIndex, 6].Style.Font.Size = 10;
                        sheet.Cells[rowIndex, 6].Value = ingreso.Data.IMPUESTO != null ? ingreso.Data.IMPUESTO.Value.ToString("#0.00") : "";

                        //Proveedor
                        rowIndex++;
                        sheet.Cells[rowIndex, 1].Style.Font.Size = 10;
                        sheet.Cells[rowIndex, 1].Style.Font.Bold = true;
                        sheet.Cells[rowIndex, 1].Value = "Proveedor: ";

                        sheet.Cells[rowIndex, 2].Style.Font.Size = 10;
                        sheet.Cells[rowIndex, 2].Value = ingreso.Data.ID_PROVEEDOR_NOMBRE;


                        //Tipo Comprobante
                        rowIndex++;
                        sheet.Cells[rowIndex, 1].Style.Font.Size = 10;
                        sheet.Cells[rowIndex, 1].Style.Font.Bold = true;
                        sheet.Cells[rowIndex, 1].Value = "Tipo Comprobante: ";

                        sheet.Cells[rowIndex, 2].Style.Font.Size = 10;
                        sheet.Cells[rowIndex, 2].Value = ingreso.Data.ID_TIPO_COMPROBANTE_NOMBRE;

                        //Serie
                        sheet.Cells[rowIndex, 3].Style.Font.Size = 10;
                        sheet.Cells[rowIndex, 3].Style.Font.Bold = true;
                        sheet.Cells[rowIndex, 3].Value = "Serie/Folio: ";

                        sheet.Cells[rowIndex, 4].Style.Font.Size = 10;
                        sheet.Cells[rowIndex, 4].Value = ingreso.Data.SERIE_COMPROBANTE;

                        //Nro Comprobante
                        sheet.Cells[rowIndex, 5].Style.Font.Size = 10;
                        sheet.Cells[rowIndex, 5].Style.Font.Bold = true;
                        sheet.Cells[rowIndex, 5].Value = "N° Comprobante: ";

                        sheet.Cells[rowIndex, 6].Style.Font.Size = 10;
                        sheet.Cells[rowIndex, 6].Value = ingreso.Data.NUMERO_COMPROBANTE;
                        #endregion
                        //***********************************************************//

                        //*******************CABECERA DETALLE************************//
                        #region
                        rowIndex = rowIndex + 2;
                        //ARTICULO
                        sheet.Cells[rowIndex, 1].Value = HttpUtility.HtmlDecode("ARTICULO");

                        //CODIGO
                        sheet.Cells[rowIndex, 2].Value = HttpUtility.HtmlDecode("CODIGO");

                        //CODIGO
                        sheet.Cells[rowIndex, 3].Value = HttpUtility.HtmlDecode("DESCRIPCION");

                        //CANTIDAD
                        sheet.Cells[rowIndex, 4].Value = HttpUtility.HtmlDecode("CANTIDAD");

                        //PRECIO COMPRA
                        sheet.Cells[rowIndex, 5].Value = HttpUtility.HtmlDecode("PRECIO COMPRA S/.");

                        //TOTAL PRECIO COMPRA
                        sheet.Cells[rowIndex, 6].Value = HttpUtility.HtmlDecode("TOTAL PRECIO COMPRA");

                        //STOCK MINIMO
                        sheet.Cells[rowIndex, 7].Value = HttpUtility.HtmlDecode("STOCK MINIMO");

                        //P. VENTA DISTRIBUIDOR
                        sheet.Cells[rowIndex, 8].Value = HttpUtility.HtmlDecode("P. VENTA X MAYOR S /.");

                        //P. VENTA PUBLICO
                        sheet.Cells[rowIndex, 9].Value = HttpUtility.HtmlDecode("P. VENTA X MENOR S /.");

                        //P. VENTA CREDIDO
                        sheet.Cells[rowIndex, 10].Value = HttpUtility.HtmlDecode("P. VENTA X CREDITO S /.");


                        sheet.Cells[string.Format("A{0}:J{0}", rowIndex)].Style.Font.Bold = true;
                        sheet.Cells[string.Format("A{0}:J{0}", rowIndex)].Style.Fill.PatternType = ExcelFillStyle.Solid;
                        sheet.Cells[string.Format("A{0}:J{0}", rowIndex)].Style.Fill.BackgroundColor.SetColor(Color.FromArgb(49, 117, 176));
                        sheet.Cells[string.Format("A{0}:J{0}", rowIndex)].Style.Font.Color.SetColor(Color.FromArgb(255, 255, 255));
                        sheet.Cells[string.Format("A{0}:J{0}", rowIndex)].AutoFitColumns(20, Convert.ToDouble(100));
                        sheet.Cells[string.Format("A{0}:J{0}", rowIndex)].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                        for (int i = 1; i <= 10; i++)
                        {
                            sheet.Cells[rowIndex, i].Style.Border.BorderAround(ExcelBorderStyle.Thin);
                        }


                        #endregion
                        //***********************************************************//

                        //********************DETALLE INGRESO************************//
                        #region
                        rowIndex++;
                        bool colorCell = true;

                        foreach (var item in ingreso.Data.Articulos)
                        {
                            //ARTICULO
                            sheet.Cells[rowIndex, 1].Value = item.ARTICULO_NOMBRE;
                            sheet.Cells[rowIndex, 1].Style.HorizontalAlignment = ExcelHorizontalAlignment.Left;
                            sheet.Cells[rowIndex, 1].Style.VerticalAlignment = ExcelVerticalAlignment.Top;

                            //ARTICULO_CODIGO
                            sheet.Cells[rowIndex, 2].Value = item.ARTICULO_CODIGO;
                            sheet.Cells[rowIndex, 2].Style.HorizontalAlignment = ExcelHorizontalAlignment.Left;
                            sheet.Cells[rowIndex, 2].Style.VerticalAlignment = ExcelVerticalAlignment.Top;

                            //ARTICULO_DESCRIPCION
                            sheet.Cells[rowIndex, 3].Value = item.ARTICULO_DESCRIPCION;
                            sheet.Cells[rowIndex, 3].Style.HorizontalAlignment = ExcelHorizontalAlignment.Left;
                            sheet.Cells[rowIndex, 3].Style.VerticalAlignment = ExcelVerticalAlignment.Top;

                            //CANTIDAD
                            sheet.Cells[rowIndex, 4].Value = item.STOCK_INGRESO.Value.ToString("###,###,###");
                            sheet.Cells[rowIndex, 4].Style.HorizontalAlignment = ExcelHorizontalAlignment.Right;
                            sheet.Cells[rowIndex, 4].Style.VerticalAlignment = ExcelVerticalAlignment.Top;

                            //PRECIO COMPRA
                            sheet.Cells[rowIndex, 5].Value = item.PRECIO_COMPRA.Value.ToString("###,###,##0.00");
                            sheet.Cells[rowIndex, 5].Style.HorizontalAlignment = ExcelHorizontalAlignment.Right;
                            sheet.Cells[rowIndex, 5].Style.VerticalAlignment = ExcelVerticalAlignment.Top;

                            //TOTAL PRECIO COMPRA
                            sheet.Cells[rowIndex, 6].Value = item.TOTAL_PRECIO_COMPRA.Value.ToString("###,###,##0.00");
                            sheet.Cells[rowIndex, 6].Style.HorizontalAlignment = ExcelHorizontalAlignment.Right;
                            sheet.Cells[rowIndex, 6].Style.VerticalAlignment = ExcelVerticalAlignment.Top;

                            //STOCK MINIMO
                            sheet.Cells[rowIndex, 7].Value = item.STOCK_MINIMO.Value.ToString("###,###,###");
                            sheet.Cells[rowIndex, 7].Style.HorizontalAlignment = ExcelHorizontalAlignment.Right;
                            sheet.Cells[rowIndex, 7].Style.VerticalAlignment = ExcelVerticalAlignment.Top;



                            //P. VENTA DISTRIBUIDOR
                            sheet.Cells[rowIndex, 8].Value = item.PRECIO_VENTA_DISTRIBUIDOR.Value.ToString("###,###,##0.00");
                            sheet.Cells[rowIndex, 8].Style.HorizontalAlignment = ExcelHorizontalAlignment.Right;
                            sheet.Cells[rowIndex, 8].Style.VerticalAlignment = ExcelVerticalAlignment.Top;

                            //P. VENTA PUBLICO
                            sheet.Cells[rowIndex, 9].Value = item.PRECIO_VENTA_PUBLICO.Value.ToString("###,###,##0.00");
                            sheet.Cells[rowIndex, 9].Style.HorizontalAlignment = ExcelHorizontalAlignment.Right;
                            sheet.Cells[rowIndex, 9].Style.VerticalAlignment = ExcelVerticalAlignment.Top;

                            //P. VENTA CREDITO
                            sheet.Cells[rowIndex, 10].Value = item.PRECIO_VENTA_CREDITO.Value.ToString("###,###,##0.00");
                            sheet.Cells[rowIndex, 10].Style.HorizontalAlignment = ExcelHorizontalAlignment.Right;
                            sheet.Cells[rowIndex, 10].Style.VerticalAlignment = ExcelVerticalAlignment.Top;

                            sheet.Cells[string.Format("A{0}:I{0}", rowIndex)].Style.Fill.PatternType = ExcelFillStyle.Solid;
                            sheet.Cells[string.Format("A{0}:I{0}", rowIndex)].Style.Fill.BackgroundColor.SetColor((colorCell ? Color.FromArgb(255, 255, 255) : Color.FromArgb(240, 240, 240)));
                            //sheet.Cells[string.Format("A{0}:I{0}", rowIndex)].Style.Border.BorderAround(ExcelBorderStyle.Thin);

                            for (int i = 1; i <= 10; i++)
                            {
                                sheet.Cells[rowIndex, i].Style.Border.BorderAround(ExcelBorderStyle.Thin);
                            }

                            colorCell = !colorCell;
                            rowIndex++;
                        }
                        #endregion
                        //***********************************************************//

                        bytes = excel.GetAsByteArray();
                    }

                    HttpResponseMessage response = new HttpResponseMessage(HttpStatusCode.OK);
                    response.Content = new ByteArrayContent(bytes);
                    response.Content.Headers.ContentDisposition = new ContentDispositionHeaderValue("attachment");
                    response.Content.Headers.ContentType = new MediaTypeHeaderValue("application/vnd.openxmlformats-officedocument.spreadsheetml.sheet");
                    response.Content.Headers.ContentDisposition.FileName = String.Format("IngresoAlmacen_{0}.xlsx", ingreso.Data.ID_INGRESO);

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
        [Route("PrintItemPdf")]
        public HttpResponseMessage PrintItemPdf([FromBody]ingreso request)
        {
            try
            {
                var ingreso = _ingresoService.IngresoDar(request);

                if (ingreso != null)
                {
                    byte[] bytes = null;

                    using (var oStream = new MemoryStream())
                    {
                        var isHorizontal = false;
                        //var pageSize = new iTextSharp.text.Rectangle(595.0f,842.0f);
                        //pageSize.Border = iTextSharp.text.Rectangle.BOX;
                        //pageSize.BorderWidth = 5;
                        //pageSize.BorderColor = iTextSharp.text.BaseColor.BLUE;

                        Document oDoc = new Document(PageSize.A4, 0f, 0f, 15f, 10f);


                        float heightTotalPage = oDoc.PageSize.Height - 25f;// 800f;
                        float heightAcumulado = 0;
                        bool firstPage = true;


                        PdfWriter writer = PdfWriter.GetInstance(oDoc, oStream);
                        writer.CloseStream = false;
                        oDoc.Open();



                        //CABECERA TITULO
                        #region CABECERA TITULO
                        var cabFontTitulo = FontFactory.GetFont("Verdana", 12, Font.BOLD);
                        var cabFontEtiquetas = FontFactory.GetFont("Verdana", 8, Font.BOLD);
                        var oTableHead = new PdfPTable(3);
                        //oTableHead.TotalWidth = 800f;
                        oTableHead.WidthPercentage = 95;
                        //oTableHead.SetTotalWidth(new float[] { 100f, 395f, 100f });
                        //oTableHead.SetWidths(new float[] { 100f, 395f, 100f });

                        oTableHead.SpacingAfter = 20f;

                        ////EN BLANCO
                        PdfPCell cellBlanco = new PdfPCell(new Phrase(""));
                        cellBlanco.HorizontalAlignment = Element.ALIGN_RIGHT;
                        cellBlanco.Border = 0;
                        oTableHead.AddCell(cellBlanco);

                        //TITULO

                        PdfPCell cellTitulo = new PdfPCell(new Phrase("Ingreso de Articulos a Almacen", cabFontTitulo));
                        cellTitulo.HorizontalAlignment = Element.ALIGN_CENTER;
                        cellTitulo.Border = 0;
                        oTableHead.AddCell(cellTitulo);

                        //FECHA REPORTE
                        PdfPCell cellFecha = new PdfPCell(new Phrase("Fecha: " + DateTime.Now.ToString("dd/MM/yyyy"), cabFontEtiquetas));
                        cellFecha.HorizontalAlignment = Element.ALIGN_RIGHT;
                        cellFecha.Border = 0;
                        oTableHead.AddCell(cellFecha);


                        ////EN BLANCO
                        cellBlanco.Colspan = 2;
                        oTableHead.AddCell(cellBlanco);

                        //HORA REPORTE
                        PdfPCell cellHora = new PdfPCell(new Phrase("Hora: " + DateTime.Now.ToString("hh:mm:ss tt"), cabFontEtiquetas));
                        cellHora.HorizontalAlignment = Element.ALIGN_RIGHT;
                        cellHora.Border = 0;
                        oTableHead.AddCell(cellHora);

                        oDoc.Add(oTableHead);
                        #endregion

                        //DATOS DEL INGRESO
                        #region DATOS DEL INGRESO
                        var datosFontEtiquetas = FontFactory.GetFont("Verdana", 8, Font.BOLD);
                        var datosFontValue = FontFactory.GetFont("Verdana", 8, Font.NORMAL);
                        var tblDatos = new PdfPTable(6);
                        //tblDatos.TotalWidth = 660F;
                        //tblDatos.SetWidths(new float[] { 110f, 110f, 110f, 110f, 110f, 110f });
                        tblDatos.WidthPercentage = 95;
                        tblDatos.SpacingAfter = 20f;


                        //CODIGO INGRESO

                        PdfPCell cellCodigoIngreso = new PdfPCell(new Phrase("Cod. Ingreso:", datosFontEtiquetas));
                        cellCodigoIngreso.HorizontalAlignment = Element.ALIGN_LEFT;
                        cellCodigoIngreso.Border = 0;
                        tblDatos.AddCell(cellCodigoIngreso);

                        PdfPCell cellCodigoIngresoValue = new PdfPCell(new Phrase(ingreso.Data.ID_INGRESO, datosFontValue));
                        cellCodigoIngresoValue.HorizontalAlignment = Element.ALIGN_LEFT;
                        cellCodigoIngresoValue.Border = 0;
                        tblDatos.AddCell(cellCodigoIngresoValue);

                        //FECHA
                        PdfPCell cellDatoFecha = new PdfPCell(new Phrase("Fecha Ingreso:", datosFontEtiquetas));
                        cellDatoFecha.HorizontalAlignment = Element.ALIGN_LEFT;
                        cellDatoFecha.Border = 0;
                        tblDatos.AddCell(cellDatoFecha);


                        PdfPCell cellDatoFechaValue = new PdfPCell(new Phrase(ingreso.Data.FECHA_INGRESO != null ? ingreso.Data.FECHA_INGRESO.Value.ToString("dd/MM/yyyy") : "", datosFontValue));
                        cellDatoFechaValue.HorizontalAlignment = Element.ALIGN_LEFT;
                        cellDatoFechaValue.Border = 0;
                        tblDatos.AddCell(cellDatoFechaValue);

                        //IMPUESTO
                        PdfPCell cellDatoImpuesto = new PdfPCell(new Phrase("Impuesto:", datosFontEtiquetas));
                        cellDatoImpuesto.HorizontalAlignment = Element.ALIGN_LEFT;
                        cellDatoImpuesto.Border = 0;
                        tblDatos.AddCell(cellDatoImpuesto);

                        PdfPCell cellDatoImpuestoValue = new PdfPCell(new Phrase(ingreso.Data.IMPUESTO != null ? ingreso.Data.IMPUESTO.Value.ToString("#0.00") : "", datosFontValue));
                        cellDatoImpuestoValue.HorizontalAlignment = Element.ALIGN_LEFT;
                        cellDatoImpuestoValue.Border = 0;
                        tblDatos.AddCell(cellDatoImpuestoValue);


                        //Tipo Comprobante
                        PdfPCell cellDatoTipoComprobante = new PdfPCell(new Phrase("Comprobante:", datosFontEtiquetas));
                        cellDatoTipoComprobante.HorizontalAlignment = Element.ALIGN_LEFT;
                        cellDatoTipoComprobante.Border = 0;
                        tblDatos.AddCell(cellDatoTipoComprobante);

                        PdfPCell cellDatoTipoComprobanteValue = new PdfPCell(new Phrase(ingreso.Data.ID_TIPO_COMPROBANTE_NOMBRE, datosFontValue));
                        cellDatoTipoComprobanteValue.HorizontalAlignment = Element.ALIGN_LEFT;
                        cellDatoTipoComprobanteValue.Border = 0;
                        tblDatos.AddCell(cellDatoTipoComprobanteValue);

                        //Serie
                        PdfPCell cellDatoSerie = new PdfPCell(new Phrase("Serie/Folio:", datosFontEtiquetas));
                        cellDatoSerie.HorizontalAlignment = Element.ALIGN_LEFT;
                        cellDatoSerie.Border = 0;
                        tblDatos.AddCell(cellDatoSerie);

                        PdfPCell cellDatoSerieValue = new PdfPCell(new Phrase(ingreso.Data.SERIE_COMPROBANTE, datosFontValue));
                        cellDatoSerieValue.HorizontalAlignment = Element.ALIGN_LEFT;
                        cellDatoSerieValue.Border = 0;
                        tblDatos.AddCell(cellDatoSerieValue);

                        //Nro Comprobante
                        PdfPCell cellDatoNroComprobante = new PdfPCell(new Phrase("N° Comprobante:", datosFontEtiquetas));
                        cellDatoNroComprobante.HorizontalAlignment = Element.ALIGN_LEFT;
                        cellDatoNroComprobante.Border = 0;
                        tblDatos.AddCell(cellDatoNroComprobante);

                        PdfPCell cellDatoNroComprobanteValue = new PdfPCell(new Phrase(ingreso.Data.NUMERO_COMPROBANTE, datosFontValue));
                        cellDatoNroComprobanteValue.HorizontalAlignment = Element.ALIGN_LEFT;
                        cellDatoNroComprobanteValue.Border = 0;
                        tblDatos.AddCell(cellDatoNroComprobanteValue);

                        //PROVEEDOR
                        PdfPCell cellDatoProveedor = new PdfPCell(new Phrase("Proveedor:", datosFontEtiquetas));
                        cellDatoProveedor.HorizontalAlignment = Element.ALIGN_LEFT;
                        cellDatoProveedor.Border = 0;
                        tblDatos.AddCell(cellDatoProveedor);

                        PdfPCell cellDatoProveedorValue = new PdfPCell(new Phrase(ingreso.Data.ID_PROVEEDOR_NOMBRE, datosFontValue));
                        cellDatoProveedorValue.HorizontalAlignment = Element.ALIGN_LEFT;
                        cellDatoProveedorValue.Border = 0;
                        cellDatoProveedorValue.Colspan = 5;
                        tblDatos.AddCell(cellDatoProveedorValue);

                        oDoc.Add(tblDatos);
                        #endregion


                        #region detalle
                        PdfPTable oTableBody = null;
                        bool colorCelda = true;

                        var templateColumns = new List<Funciones.TemplateColumnsExport>();
                        templateColumns.Add(new Funciones.TemplateColumnsExport { Field = "ARTICULO_NOMBRE", Name = "ARTICULO", Width = 140 });
                        templateColumns.Add(new Funciones.TemplateColumnsExport { Field = "ARTICULO_CODIGO", Name = "CODIGO", Width = 80 });
                        templateColumns.Add(new Funciones.TemplateColumnsExport { Field = "ARTICULO_DESCRIPCION", Name = "DESCRIPCION", Width = 180 });
                        templateColumns.Add(new Funciones.TemplateColumnsExport { Field = "STOCK_INGRESO", Name = "CANT.", Width = 60 });
                        templateColumns.Add(new Funciones.TemplateColumnsExport { Field = "PRECIO_COMPRA", Name = "PRECIO COMPRA S/.", Width = 100 });
                        templateColumns.Add(new Funciones.TemplateColumnsExport { Field = "TOTAL_PRECIO_COMPRA", Name = "TOTAL PRECIO COMPRA", Width = 100 });
                        templateColumns.Add(new Funciones.TemplateColumnsExport { Field = "STOCK_MINIMO", Name = "STOCK MIN.", Width = 60 });
                        templateColumns.Add(new Funciones.TemplateColumnsExport { Field = "PRECIO_VENTA_DISTRIBUIDOR", Name = "VENTA x MAYOR S/.", Width = 90 });
                        templateColumns.Add(new Funciones.TemplateColumnsExport { Field = "PRECIO_VENTA_PUBLICO", Name = "VENTA x MENOR S/.", Width = 90 });
                        templateColumns.Add(new Funciones.TemplateColumnsExport { Field = "PRECIO_VENTA_CREDITO", Name = "VENTA x CREDITO S/.", Width = 90 });


                        foreach (var item in ingreso.Data.Articulos)
                        {
                            if (oTableBody == null)
                            {

                                oTableBody = Funciones.getPdfTable(templateColumns);
                                oTableBody.WidthPercentage = 95;
                                //CABECERA GRILLA
                                #region Cabecera


                                var HeaderFont = FontFactory.GetFont("Verdana", 9, Font.BOLD);
                                HeaderFont.Color = new BaseColor(255, 255, 255);
                                if (templateColumns != null)
                                {
                                    //oTableBody = getPdfTable(templateColumns);
                                    //setCellHeaderGrid(ref oTableBody, templateColumns);
                                    foreach (var column in templateColumns)
                                    {
                                        PdfPCell cellHeader = new PdfPCell(new Phrase(column.Name, HeaderFont));
                                        cellHeader.BackgroundColor = new BaseColor(49, 117, 176);
                                        cellHeader.HorizontalAlignment = Element.ALIGN_CENTER;
                                        cellHeader.VerticalAlignment = Element.ALIGN_MIDDLE;
                                        cellHeader.BorderWidth = 1;
                                        oTableBody.AddCell(cellHeader);
                                    }
                                }

                                #endregion
                            }

                            var BodyFont = FontFactory.GetFont("Verdana", 8);


                            /****************************************************************/
                            //ARTICULO
                            PdfPCell cellDetails = new PdfPCell(new Phrase(item.ARTICULO_NOMBRE, BodyFont));
                            cellDetails.HorizontalAlignment = Element.ALIGN_LEFT;
                            cellDetails.VerticalAlignment = Element.ALIGN_TOP;
                            cellDetails.BorderWidth = 1;
                            cellDetails.BackgroundColor = colorCelda ? new BaseColor(255, 255, 255) : new BaseColor(240, 240, 240);
                            oTableBody.AddCell(cellDetails);

                            //ARTICULO_CODIGO
                            cellDetails = new PdfPCell(new Phrase(item.ARTICULO_CODIGO, BodyFont));
                            cellDetails.HorizontalAlignment = Element.ALIGN_CENTER;
                            cellDetails.VerticalAlignment = Element.ALIGN_TOP;
                            cellDetails.BorderWidth = 1;
                            cellDetails.BackgroundColor = colorCelda ? new BaseColor(255, 255, 255) : new BaseColor(240, 240, 240);
                            oTableBody.AddCell(cellDetails);

                            //ARTICULO_DESCRIPCION
                            cellDetails = new PdfPCell(new Phrase(item.ARTICULO_DESCRIPCION, BodyFont));
                            cellDetails.HorizontalAlignment = Element.ALIGN_LEFT;
                            cellDetails.VerticalAlignment = Element.ALIGN_TOP;
                            cellDetails.BorderWidth = 1;
                            cellDetails.BackgroundColor = colorCelda ? new BaseColor(255, 255, 255) : new BaseColor(240, 240, 240);
                            oTableBody.AddCell(cellDetails);

                            //STOCK_INGRESO
                            cellDetails = new PdfPCell(new Phrase(item.STOCK_INGRESO.Value.ToString("###,###,###"), BodyFont));
                            cellDetails.HorizontalAlignment = Element.ALIGN_RIGHT;
                            cellDetails.VerticalAlignment = Element.ALIGN_TOP;
                            cellDetails.BorderWidth = 1;
                            cellDetails.BackgroundColor = colorCelda ? new BaseColor(255, 255, 255) : new BaseColor(240, 240, 240);
                            oTableBody.AddCell(cellDetails);

                            //PRECIO_COMPRA
                            cellDetails = new PdfPCell(new Phrase(item.PRECIO_COMPRA.Value.ToString("###,###,##0.00"), BodyFont));
                            cellDetails.HorizontalAlignment = Element.ALIGN_RIGHT;
                            cellDetails.VerticalAlignment = Element.ALIGN_TOP;
                            cellDetails.BorderWidth = 1;
                            cellDetails.BackgroundColor = colorCelda ? new BaseColor(255, 255, 255) : new BaseColor(240, 240, 240);
                            oTableBody.AddCell(cellDetails);

                            //TOTAL_PRECIO_COMPRA
                            cellDetails = new PdfPCell(new Phrase(item.TOTAL_PRECIO_COMPRA.Value.ToString("###,###,##0.00"), BodyFont));
                            cellDetails.HorizontalAlignment = Element.ALIGN_RIGHT;
                            cellDetails.VerticalAlignment = Element.ALIGN_TOP;
                            cellDetails.BorderWidth = 1;
                            cellDetails.BackgroundColor = colorCelda ? new BaseColor(255, 255, 255) : new BaseColor(240, 240, 240);
                            oTableBody.AddCell(cellDetails);

                            //STOCK_MINIMO
                            cellDetails = new PdfPCell(new Phrase(item.STOCK_MINIMO.Value.ToString("###,###,###"), BodyFont));
                            cellDetails.HorizontalAlignment = Element.ALIGN_RIGHT;
                            cellDetails.VerticalAlignment = Element.ALIGN_TOP;
                            cellDetails.BorderWidth = 1;
                            cellDetails.BackgroundColor = colorCelda ? new BaseColor(255, 255, 255) : new BaseColor(240, 240, 240);
                            oTableBody.AddCell(cellDetails);


                            //PRECIO_VENTA_DISTRIBUIDOR
                            cellDetails = new PdfPCell(new Phrase(item.PRECIO_VENTA_DISTRIBUIDOR.Value.ToString("###,###,##0.00"), BodyFont));
                            cellDetails.HorizontalAlignment = Element.ALIGN_RIGHT;
                            cellDetails.VerticalAlignment = Element.ALIGN_TOP;
                            cellDetails.BorderWidth = 1;
                            cellDetails.BackgroundColor = colorCelda ? new BaseColor(255, 255, 255) : new BaseColor(240, 240, 240);
                            oTableBody.AddCell(cellDetails);

                            //PRECIO_VENTA_PUBLICO
                            cellDetails = new PdfPCell(new Phrase(item.PRECIO_VENTA_PUBLICO.Value.ToString("###,###,##0.00"), BodyFont));
                            cellDetails.HorizontalAlignment = Element.ALIGN_RIGHT;
                            cellDetails.VerticalAlignment = Element.ALIGN_TOP;
                            cellDetails.BorderWidth = 1;
                            cellDetails.BackgroundColor = colorCelda ? new BaseColor(255, 255, 255) : new BaseColor(240, 240, 240);
                            oTableBody.AddCell(cellDetails);

                            //PRECIO_VENTA_CREDITO
                            cellDetails = new PdfPCell(new Phrase(item.PRECIO_VENTA_CREDITO.Value.ToString("###,###,##0.00"), BodyFont));
                            cellDetails.HorizontalAlignment = Element.ALIGN_RIGHT;
                            cellDetails.VerticalAlignment = Element.ALIGN_TOP;
                            cellDetails.BorderWidth = 1;
                            cellDetails.BackgroundColor = colorCelda ? new BaseColor(255, 255, 255) : new BaseColor(240, 240, 240);
                            oTableBody.AddCell(cellDetails);
                            /****************************************************************/
                            colorCelda = !colorCelda;
                            //heightAcumulado = heightAcumulado + getPdfTableTotalHeight(oTableBody);
                            if (Funciones.getPdfTableTotalHeight(oTableBody) >= (heightTotalPage - (firstPage ? oTableHead.TotalHeight + oTableHead.SpacingBefore + oTableHead.SpacingAfter : 0)))
                            {
                                oDoc.Add(oTableBody);
                                oDoc.NewPage();
                                oTableBody = null;
                                heightAcumulado = 0;
                                colorCelda = true;
                                firstPage = false;
                            }
                        }
                        #endregion

                        if (oTableBody != null)
                            oDoc.Add(oTableBody);

                        oDoc.Close();
                        oDoc.Dispose();
                        //Configuracion Page
                        #region rotar pagina

                        //if (isHorizontal)  // Horizontal
                        //{
                        //    using (var msBoleta = new MemoryStream())
                        //    {
                        //        // ROTAR
                        //        PdfReader reader = new PdfReader(oStream.ToArray());
                        //        Document oDocRotate = new Document(PageSize.A4.Rotate(), 0, 0, 0, 0);
                        //        PdfWriter pwPdf = PdfWriter.GetInstance(oDocRotate, msBoleta);
                        //        pwPdf.Close();
                        //        pwPdf.Dispose();
                        //        reader.Close();
                        //        oDocRotate.Dispose();
                        //        bytes = msBoleta.GetBuffer();

                        //    }

                        //}
                        //else
                        bytes = oStream.GetBuffer();

                        #endregion

                        writer.Close();
                        writer.Dispose();

                    }

                    HttpResponseMessage response = new HttpResponseMessage(HttpStatusCode.OK);
                    response.Content = new ByteArrayContent(bytes);
                    response.Content.Headers.ContentDisposition = new ContentDispositionHeaderValue("attachment");
                    response.Content.Headers.ContentType = new MediaTypeHeaderValue("application/pdf");
                    response.Content.Headers.ContentDisposition.FileName = String.Format("IngresoAlmacen_{0}.pdf", ingreso.Data.ID_INGRESO);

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
        [Route("PrintAllExcel")]
        public HttpResponseMessage PrintAllExcel([FromBody]ingreso_listar request)
        {
            try
            {
                var lista = _ingresoService.IngresoListar(request);

                if (lista.Data.Any())
                {
                    var templateColumns = new List<Funciones.TemplateColumnsExport>();
                    templateColumns.Add(new Funciones.TemplateColumnsExport { Field = "ID_PROVEEDOR_NOMBRE", Name = "PROVEEDOR", Width = 100 });
                    templateColumns.Add(new Funciones.TemplateColumnsExport { Field = "ID_TIPO_COMPROBANTE_NOMBRE", Name = "TIPO COMPROBANTE", Width = 100 });
                    templateColumns.Add(new Funciones.TemplateColumnsExport { Field = "SERIE_COMPROBANTE", Name = "N° SERIE", Width = 100 });
                    templateColumns.Add(new Funciones.TemplateColumnsExport { Field = "NUMERO_COMPROBANTE", Name = "N° COMPROBANTE", Width = 100 });
                    templateColumns.Add(new Funciones.TemplateColumnsExport { Field = "FECHA_INGRESO", Name = "FECHA INGRESO", Width = 100 });
                    templateColumns.Add(new Funciones.TemplateColumnsExport { Field = "TOTAL", Name = "COSTO TOTAL S/.", Width = 100, Format = "###,###,##0.00" });


                    var bytes = Funciones.GetExcelFromObject<ingreso_listar>("LISTADO DE INGRESO A ALMACEN", "DATOS", "", lista.Data, templateColumns);

                    HttpResponseMessage response = new HttpResponseMessage(HttpStatusCode.OK);
                    response.Content = new ByteArrayContent(bytes);
                    response.Content.Headers.ContentDisposition = new ContentDispositionHeaderValue("attachment");
                    response.Content.Headers.ContentType = new MediaTypeHeaderValue("application/vnd.openxmlformats-officedocument.spreadsheetml.sheet");
                    response.Content.Headers.ContentDisposition.FileName = "Ingreso.xlsx";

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

