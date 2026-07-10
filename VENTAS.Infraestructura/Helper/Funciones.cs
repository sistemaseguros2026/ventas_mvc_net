using OfficeOpenXml;
using OfficeOpenXml.Drawing;
using OfficeOpenXml.Style;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Dynamic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using System.Web;
using System.Xml.Linq;
using iTextSharp.text;
using iTextSharp.text.pdf;

namespace VENTAS.Infraestructura.Helper
{
    public class Funciones
    {
        public static string GetWebPathRoot()
        {
            string codeBase = Assembly.GetExecutingAssembly().CodeBase;
            UriBuilder uri = new UriBuilder(codeBase);
            string path = Uri.UnescapeDataString(uri.Path);
            var binPath = Path.GetDirectoryName(path);
            var webPath = Path.GetDirectoryName(binPath);
            return webPath;

        }
        public static byte[] GetExcelFromObject<T>(string titleReport, string sheetName, string logo, IEnumerable<T> lista, IEnumerable<TemplateColumnsExport> templateColumns = null)
        {
            byte[] bytes = null;
            using (var excel = new ExcelPackage())
            {
                excel.Workbook.Properties.Title = "Sistema de Ventas";
                excel.Workbook.Properties.Author = "Sistema de Ventas";
                excel.Workbook.Properties.Comments = "Es archivo es propiedad de alcartech";
                excel.Workbook.Properties.Company = "alcartech";

                var sheet = excel.Workbook.Worksheets.Add(sheetName);
                int rowIndex = 1;

                var columnsProperty = typeof(T).GetProperties();

                //Image
                if (!string.IsNullOrEmpty(logo))
                {
                    var indexBase64 = logo.IndexOf("base64,") + 7;
                    var logoBase64String = logo.Substring(indexBase64, logo.Length - indexBase64);
                    var logoByte = Convert.FromBase64String(logoBase64String);
                    using (var ms = new MemoryStream(logoByte))
                    {
                        var image = new Bitmap(ms);
                        ExcelPicture excelImage = null;
                        if (image != null)
                        {
                            excelImage = sheet.Drawings.AddPicture("logo", image);
                            excelImage.From.Column = 1;
                            excelImage.From.Row = rowIndex;
                            excelImage.SetSize(140, 140);
                            excelImage.SetPosition(0, 0);
                        }
                    }

                }


                //Titulo Reporte
                using (ExcelRange rng = sheet.Cells["C1:F1"])
                {
                    rng.Merge = true;
                    rng.Value = string.Format("{0}", titleReport);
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

                ////Usuario
                //if (!string.IsNullOrEmpty(UserCreater))
                //{
                //    rowIndex++;
                //    sheet.Cells[rowIndex, 9].Style.Font.Size = 10;
                //    sheet.Cells[rowIndex, 9].Style.Font.Bold = true;
                //    sheet.Cells[rowIndex, 9].Value = "Usuario: " + UserCreater;
                //}


                //Nro. Registros
                rowIndex++;
                sheet.Cells[rowIndex, 9].Style.Font.Size = 10;
                sheet.Cells[rowIndex, 9].Style.Font.Bold = true;
                sheet.Cells[rowIndex, 9].Value = "Nº Registros: " + lista.Count().ToString();

                ////Titulo Reporte
                //rowIndex++;
                //sheet.Cells[rowIndex, 4].Style.Font.Size = 16;
                //sheet.Cells[rowIndex, 4].Style.Font.Bold = true;
                //sheet.Cells[rowIndex, 4].Value = string.Format("{0}", titleReport);

                //Cabeceras Grilla
                rowIndex = rowIndex + 2;
                for (int i = 1; i <= templateColumns.Count(); i++)
                {
                    sheet.Cells[rowIndex, i].Value = HttpUtility.HtmlDecode(templateColumns.ElementAt(i - 1).Name);
                    sheet.Cells[rowIndex, i].Style.Font.Bold = true;
                    sheet.Cells[rowIndex, i].Style.Fill.PatternType = ExcelFillStyle.Solid;
                    sheet.Cells[rowIndex, i].Style.Fill.BackgroundColor.SetColor(Color.FromArgb(49, 117, 176));
                    sheet.Cells[rowIndex, i].Style.Font.Color.SetColor(Color.FromArgb(255, 255, 255));
                    sheet.Cells[rowIndex, i].AutoFitColumns(20, Convert.ToDouble(templateColumns.ElementAt(i - 1).Width > 0 ? templateColumns.ElementAt(i - 1).Width : 30));
                    //sheet.Cells[rowIndex, i].Style.ShrinkToFit = true;
                    sheet.Cells[rowIndex, i].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                    sheet.Cells[rowIndex, i].Style.Border.BorderAround(ExcelBorderStyle.Thin);

                }

                //Detalle Grilla
                rowIndex++;
                bool colorCell = true;

                foreach (var item in lista)
                {
                    int colIndex = 1;

                    if (templateColumns != null)
                    {
                        foreach (var col in templateColumns)
                        {
                            var column = columnsProperty.FirstOrDefault(x => x.Name == col.Field);
                            if (column != null)
                            {
                                var data = column.GetValue(item, null);
                                if (data != null)
                                {
                                    Type tipo = data.GetType();
                                    if (tipo == typeof(DateTime))
                                    {
                                        sheet.Cells[rowIndex, colIndex].Value = Convert.ToDateTime(data.ToString()).ToString("dd/MM/yyyy");
                                        sheet.Cells[rowIndex, colIndex].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                                        sheet.Cells[rowIndex, colIndex].Style.VerticalAlignment = ExcelVerticalAlignment.Top;
                                    }
                                    else if (tipo == typeof(decimal))
                                    {

                                        sheet.Cells[rowIndex, colIndex].Value = Convert.ToDecimal(data.ToString());
                                        if (!string.IsNullOrEmpty(col.Format))
                                            sheet.Cells[rowIndex, colIndex].Style.Numberformat.Format = col.Format;

                                        sheet.Cells[rowIndex, colIndex].Style.HorizontalAlignment = ExcelHorizontalAlignment.Right;
                                        sheet.Cells[rowIndex, colIndex].Style.VerticalAlignment = ExcelVerticalAlignment.Top;

                                    }
                                    else if (tipo == typeof(int))
                                    {
                                        sheet.Cells[rowIndex, colIndex].Value = Convert.ToInt32(data.ToString());
                                        if (!string.IsNullOrEmpty(col.Format))
                                            sheet.Cells[rowIndex, colIndex].Style.Numberformat.Format = col.Format;

                                        sheet.Cells[rowIndex, colIndex].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                                        sheet.Cells[rowIndex, colIndex].Style.VerticalAlignment = ExcelVerticalAlignment.Top;
                                    }
                                    else if (tipo == typeof(string))
                                    {
                                        var indexBase64 = data.ToString().IndexOf("base64,") + 7;
                                        if (indexBase64 > 8)
                                        {
                                            var logoBase64String = data.ToString().Substring(indexBase64, data.ToString().Length - indexBase64);
                                            var logoByte = Convert.FromBase64String(logoBase64String);
                                            using (var ms = new MemoryStream(logoByte))
                                            {
                                                var image = new Bitmap(ms);
                                                ExcelPicture excelImage = null;
                                                if (image != null)
                                                {
                                                    excelImage = sheet.Drawings.AddPicture(string.Format("imageCell_{0}_{1}", colIndex, rowIndex), image);
                                                    excelImage.From.Column = colIndex;
                                                    excelImage.From.Row = rowIndex;
                                                    excelImage.SetSize(100, 100);
                                                    excelImage.SetPosition(rowIndex - 1, 10, colIndex - 1, 10);

                                                    sheet.Row(rowIndex).Height = 90;

                                                }
                                            }
                                        }
                                        else
                                        {
                                            sheet.Cells[rowIndex, colIndex].Value = data.ToString();
                                            sheet.Cells[rowIndex, colIndex].Style.HorizontalAlignment = ExcelHorizontalAlignment.Left;
                                            sheet.Cells[rowIndex, colIndex].Style.VerticalAlignment = ExcelVerticalAlignment.Top;
                                            sheet.Cells[rowIndex, colIndex].Style.WrapText = true;
                                        }

                                    }
                                    else
                                    {
                                        sheet.Cells[rowIndex, colIndex].Value = data;

                                    }
                                }
                                else
                                {
                                    sheet.Cells[rowIndex, colIndex].Value = "";
                                }

                                //sheet.Cells[rowIndex, colIndex].Style.Fill.PatternType = ExcelFillStyle.Solid;
                                //sheet.Cells[rowIndex, colIndex].Style.Fill.BackgroundColor.SetColor((colorCell ? Color.FromArgb(255, 255, 255) : Color.FromArgb(240, 240, 240)));
                                //sheet.Cells[rowIndex, colIndex].Style.Border.BorderAround(ExcelBorderStyle.Thin);
                                //colIndex++;
                            }
                            sheet.Cells[rowIndex, colIndex].Style.Fill.PatternType = ExcelFillStyle.Solid;
                            sheet.Cells[rowIndex, colIndex].Style.Fill.BackgroundColor.SetColor((colorCell ? Color.FromArgb(255, 255, 255) : Color.FromArgb(240, 240, 240)));
                            sheet.Cells[rowIndex, colIndex].Style.Border.BorderAround(ExcelBorderStyle.Thin);
                            colIndex++;


                        }
                    }
                    colorCell = !colorCell;
                    rowIndex++;
                }

                //Action<int, string, string> celdas = (x, etiqueta, campo) =>
                //{
                //    sheet.Cells[x, 1].Style.Font.Size = 10;
                //    sheet.Cells[x, 1].Style.Font.Bold = true;
                //    sheet.Cells[x, 1].Value = etiqueta;

                //    sheet.Cells[x, 2].Style.Font.Size = 10;

                //    sheet.Cells[x, 2].Value = campo;

                //};

                //celdas(rowIndex++, "Fuente de información: ", "Sistema integrador KANBAN - SIGA");
                //celdas(rowIndex++, "Fecha: ", DateTime.Now.ToShortDateString());

                bytes = excel.GetAsByteArray();
            }
            return bytes;
        }
        #region PDF
        public static PdfPTable getPdfTable(IEnumerable<TemplateColumnsExport> Columns)
        {
            var widthsBody = new int[Columns.Count()];
            for (int w = 0; w < Columns.Count(); w++)
                widthsBody[w] = Columns.ElementAt(w).Width;

            var oTableBody = new PdfPTable(Columns.Count());
            oTableBody.SetWidths(widthsBody);
            oTableBody.SpacingAfter = 15f;
            return oTableBody;
        }
        public static float getPdfTableTotalHeight(PdfPTable t)
        {
            float result;
            PdfPTable table = new PdfPTable(t);
            using (var oDoc = new Document())
            {
                using (var oStream = new MemoryStream())
                {
                    PdfWriter writer = PdfWriter.GetInstance(oDoc, oStream);
                    writer.CloseStream = false;
                    oDoc.Open();
                    oDoc.Add(table);
                    result = table.TotalHeight + table.SpacingBefore + table.SpacingAfter;
                    oDoc.Close();

                    writer.Close();
                    writer.Dispose();

                }

            }
            return result;


        }
        #endregion
        public class TemplateColumnsExport
        {
            public string Name { get; set; }
            public string Field { get; set; }
            public string Format { get; set; }
            public int Width { get; set; }
        }

        public static string ConvertNumericToText(decimal value)
        {

            string NumberText = "";

            value = Math.Truncate(value);
            if (value == 0) NumberText = "CERO";
            else if (value == 1) NumberText = "UNO";
            else if (value == 2) NumberText = "DOS";
            else if (value == 3) NumberText = "TRES";
            else if (value == 4) NumberText = "CUATRO";
            else if (value == 5) NumberText = "CINCO";
            else if (value == 6) NumberText = "SEIS";
            else if (value == 7) NumberText = "SIETE";
            else if (value == 8) NumberText = "OCHO";
            else if (value == 9) NumberText = "NUEVE";
            else if (value == 10) NumberText = "DIEZ";
            else if (value == 11) NumberText = "ONCE";
            else if (value == 12) NumberText = "DOCE";
            else if (value == 13) NumberText = "TRECE";
            else if (value == 14) NumberText = "CATORCE";
            else if (value == 15) NumberText = "QUINCE";
            else if (value < 20) NumberText = "DIECI" + ConvertNumericToText(value - 10);
            else if (value == 20) NumberText = "VEINTE";
            else if (value < 30) NumberText = "VEINTI" + ConvertNumericToText(value - 20);
            else if (value == 30) NumberText = "TREINTA";
            else if (value == 40) NumberText = "CUARENTA";
            else if (value == 50) NumberText = "CINCUENTA";
            else if (value == 60) NumberText = "SESENTA";
            else if (value == 70) NumberText = "SETENTA";
            else if (value == 80) NumberText = "OCHENTA";
            else if (value == 90) NumberText = "NOVENTA";
            else if (value < 100) NumberText = ConvertNumericToText(Math.Truncate(value / 10) * 10) + " Y " + ConvertNumericToText(value % 10);
            else if (value == 100) NumberText = "CIEN";
            else if (value < 200) NumberText = "CIENTO " + ConvertNumericToText(value - 100);
            else if ((value == 200) || (value == 300) || (value == 400) || (value == 600) || (value == 800)) NumberText = ConvertNumericToText(Math.Truncate(value / 100)) + "CIENTOS";
            else if (value == 500) NumberText = "QUINIENTOS";
            else if (value == 700) NumberText = "SETECIENTOS";
            else if (value == 900) NumberText = "NOVECIENTOS";
            else if (value < 1000) NumberText = ConvertNumericToText(Math.Truncate(value / 100) * 100) + " " + ConvertNumericToText(value % 100);
            else if (value == 1000) NumberText = "MIL";
            else if (value < 2000) NumberText = "MIL " + ConvertNumericToText(value % 1000);
            else if (value < 1000000)
            {
                NumberText = ConvertNumericToText(Math.Truncate(value / 1000)) + " MIL";
                if ((value % 1000) > 0) NumberText = NumberText + " " + ConvertNumericToText(value % 1000);
            }

            else if (value == 1000000) NumberText = "UN MILLON";
            else if (value < 2000000) NumberText = "UN MILLON " + ConvertNumericToText(value % 1000000);
            else if (value < 1000000000000)
            {
                NumberText = ConvertNumericToText(Math.Truncate(value / 1000000)) + " MILLONES ";
                if ((value - Math.Truncate(value / 1000000) * 1000000) > 0) NumberText = NumberText + " " + ConvertNumericToText(value - Math.Truncate(value / 1000000) * 1000000);
            }
            else if (value == 1000000000000) NumberText = "UN BILLON";
            else if (value < 2000000000000) NumberText = "UN BILLON " + ConvertNumericToText(value - Math.Truncate(value / 1000000000000) * 1000000000000);
            else
            {
                NumberText = ConvertNumericToText(Math.Truncate(value / 1000000000000)) + " BILLONES";
                if ((value - Math.Truncate(value / 1000000000000) * 1000000000000) > 0) NumberText = NumberText + " " + ConvertNumericToText(value - Math.Truncate(value / 1000000000000) * 1000000000000);
            }
            return NumberText;
        }
        public static string ConvertNumericToGlosa(decimal value)
        {

            string NumberText = "";
            var decimalValue = value.ToString().Split('.')[1];
            value = Math.Truncate(value);


            if (value == 0) NumberText = "CERO";
            else if (value == 1) NumberText = "UNO";
            else if (value == 2) NumberText = "DOS";
            else if (value == 3) NumberText = "TRES";
            else if (value == 4) NumberText = "CUATRO";
            else if (value == 5) NumberText = "CINCO";
            else if (value == 6) NumberText = "SEIS";
            else if (value == 7) NumberText = "SIETE";
            else if (value == 8) NumberText = "OCHO";
            else if (value == 9) NumberText = "NUEVE";
            else if (value == 10) NumberText = "DIEZ";
            else if (value == 11) NumberText = "ONCE";
            else if (value == 12) NumberText = "DOCE";
            else if (value == 13) NumberText = "TRECE";
            else if (value == 14) NumberText = "CATORCE";
            else if (value == 15) NumberText = "QUINCE";
            else if (value < 20) NumberText = "DIECI" + ConvertNumericToText(value - 10);
            else if (value == 20) NumberText = "VEINTE";
            else if (value < 30) NumberText = "VEINTI" + ConvertNumericToText(value - 20);
            else if (value == 30) NumberText = "TREINTA";
            else if (value == 40) NumberText = "CUARENTA";
            else if (value == 50) NumberText = "CINCUENTA";
            else if (value == 60) NumberText = "SESENTA";
            else if (value == 70) NumberText = "SETENTA";
            else if (value == 80) NumberText = "OCHENTA";
            else if (value == 90) NumberText = "NOVENTA";
            else if (value < 100) NumberText = ConvertNumericToText(Math.Truncate(value / 10) * 10) + " Y " + ConvertNumericToText(value % 10);
            else if (value == 100) NumberText = "CIEN";
            else if (value < 200) NumberText = "CIENTO " + ConvertNumericToText(value - 100);
            else if ((value == 200) || (value == 300) || (value == 400) || (value == 600) || (value == 800)) NumberText = ConvertNumericToText(Math.Truncate(value / 100)) + "CIENTOS";
            else if (value == 500) NumberText = "QUINIENTOS";
            else if (value == 700) NumberText = "SETECIENTOS";
            else if (value == 900) NumberText = "NOVECIENTOS";
            else if (value < 1000) NumberText = ConvertNumericToText(Math.Truncate(value / 100) * 100) + " " + ConvertNumericToText(value % 100);
            else if (value == 1000) NumberText = "MIL";
            else if (value < 2000) NumberText = "MIL " + ConvertNumericToText(value % 1000);
            else if (value < 1000000)
            {
                NumberText = ConvertNumericToText(Math.Truncate(value / 1000)) + " MIL";
                if ((value % 1000) > 0) NumberText = NumberText + " " + ConvertNumericToText(value % 1000);
            }

            else if (value == 1000000) NumberText = "UN MILLON";
            else if (value < 2000000) NumberText = "UN MILLON " + ConvertNumericToText(value % 1000000);
            else if (value < 1000000000000)
            {
                NumberText = ConvertNumericToText(Math.Truncate(value / 1000000)) + " MILLONES ";
                if ((value - Math.Truncate(value / 1000000) * 1000000) > 0) NumberText = NumberText + " " + ConvertNumericToText(value - Math.Truncate(value / 1000000) * 1000000);
            }
            else if (value == 1000000000000) NumberText = "UN BILLON";
            else if (value < 2000000000000) NumberText = "UN BILLON " + ConvertNumericToText(value - Math.Truncate(value / 1000000000000) * 1000000000000);
            else
            {
                NumberText = ConvertNumericToText(Math.Truncate(value / 1000000000000)) + " BILLONES";
                if ((value - Math.Truncate(value / 1000000000000) * 1000000000000) > 0) NumberText = NumberText + " " + ConvertNumericToText(value - Math.Truncate(value / 1000000000000) * 1000000000000);
            }
            return String.Format("{0} CON {1}/100 NUEVOS SOLES", NumberText, decimalValue);
        }

        #region INVOICE NAMESPACE
        public static string rootInvoice(string node)
        {
            return "{urn:oasis:names:specification:ubl:schema:xsd:Invoice-2}" + node;
        }
        public static string cacInvoice(string node)
        {
            return "{urn:oasis:names:specification:ubl:schema:xsd:CommonAggregateComponents-2}" + node;
        }
        public static string cbcInvoice(string node)
        {
            return "{urn:oasis:names:specification:ubl:schema:xsd:CommonBasicComponents-2}" + node;
        }
        public static string extInvoice(string node)
        {
            return "{urn:oasis:names:specification:ubl:schema:xsd:CommonExtensionComponents-2}" + node;
        }
        public static string sacInvoice(string node)
        {
            return "{urn:sunat:names:specification:ubl:peru:schema:xsd:SunatAggregateComponents-1}" + node;
        }
        public static string dsInvoice(string node)
        {
            return "{http://www.w3.org/2000/09/xmldsig#}" + node;
        }

        public static XElement RemoveAllNamespaces(XElement e)
        {
            return new XElement(e.Name.LocalName,
               (from n in e.Nodes()
                select ((n is XElement) ? RemoveAllNamespaces(n as XElement) : n)),
               (e.HasAttributes) ? (from a in e.Attributes()
                                    where (!a.IsNamespaceDeclaration)
                                    select new XAttribute(a.Name.LocalName, a.Value)) : null);
        }
        #endregion


    }

}
