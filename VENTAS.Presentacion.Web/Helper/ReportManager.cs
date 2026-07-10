using System;
using System.Collections.Generic;
using System.Configuration;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.Reporting.WebForms;
using VENTAS.Infraestructura.Helper;

namespace VENTAS.Helper
{
    public class ReportManager
    {
        //public string ReportUser { get; set; }
        //public string ReportPass { get; set; }
        //public string ReportDomain { get; set; }
        //public Uri ReportServerUrl { get; set; }
        public string ReportPath { get; set; }
        public string ReportName { get; set; }
        public string ReportFormat { get; set; }
        public string MimeType { get; set; }

        public ReportManager()
        {
            //ReportUser = ConfigurationManager.AppSettings["ReportUser"];
            //ReportPass = ConfigurationManager.AppSettings["ReportPass"];
            //ReportDomain = ConfigurationManager.AppSettings["ReportDomain"];
            //ReportServerUrl = new Uri(ConfigurationManager.AppSettings["ReportServerUrl"]);
            //ReportPath = ConfigurationManager.AppSettings["ReportPath"];
        }
        /// <summary>
        /// Genera una instacia de ReportManager con opcion de definir el formato a mostrar
        /// </summary>
        /// <param name="reportFormat">EnumFileFormat</param>
        public ReportManager(string reportFormat)
        {
            ReportFormat = reportFormat;
            //ReportUser = ConfigurationManager.AppSettings["ReportUser"];
            //ReportPass = ConfigurationManager.AppSettings["ReportPass"];
            //ReportDomain = ConfigurationManager.AppSettings["ReportDomain"];
            //ReportServerUrl = new Uri(ConfigurationManager.AppSettings["ReportServerUrl"]);
            //ReportPath = ConfigurationManager.AppSettings["ReportPath"];
        }

       
        
        public void CargarReporteLocal(ReportViewer rv, Dictionary<string, object> dataSources, Dictionary<string, string> parameters = null)
        {
            rv.Visible = true;
            rv.LocalReport.ReportPath = ReportPath;

            //dataSource
            if (dataSources != null)
            {
                rv.LocalReport.DataSources.Clear();
                foreach (var data in dataSources)
                {
                    var ds = new ReportDataSource(data.Key, data.Value);
                    rv.LocalReport.DataSources.Add(ds);
                }
            }

            //parameters
            if (parameters != null)
                foreach (var item in parameters)
                    rv.ServerReport.SetParameters(new List<ReportParameter>() { new ReportParameter(item.Key, item.Value) });

            CustomizeReportViewer(rv);
            rv.LocalReport.Refresh();

        }
        public byte[] CargarByteFromReporteLocal(Dictionary<string, object> dataSources, Dictionary<string, string> parameters = null)
        {
            byte[] bytes = null;
            try
            {
                var localReport = new LocalReport();
                localReport.ReportPath = ReportPath;

                //dataSource
                if (dataSources != null)
                {
                    localReport.DataSources.Clear();
                    foreach (var data in dataSources)
                    {
                        var ds = new ReportDataSource(data.Key, data.Value);
                        //var ds = new ReportDataSource();
                        //ds.Name = data.Key;
                        //ds.Value= data.Value;
                        localReport.DataSources.Add(ds);
                    }
                }

                //parameters
                if (parameters != null)
                    foreach (var item in parameters)
                        localReport.SetParameters(new List<ReportParameter>() { new ReportParameter(item.Key, item.Value) });

                //4.Renderizamos el reporte al formato seleccionado
                string mimeType, encoding, extension;
                string[] streamids; Warning[] warnings;

                bytes = localReport.Render(ReportFormat, null, out mimeType, out encoding, out extension, out streamids, out warnings);
                MimeType = mimeType;
                
            }
            catch (Exception ex)
            {
                ex.WriteLogExeption();
            }
            return bytes;

        }

        protected void CustomizeReportViewer(Control reportControl)
        {
            foreach (Control childControl in reportControl.Controls)
            {
                if (childControl.GetType() == typeof(DropDownList))
                {
                    DropDownList ddList = (DropDownList)childControl;
                    if (ddList.ToolTip.Contains("Exportar"))
                    {
                        ddList.PreRender += new EventHandler(ddList_PreRender);
                    }
                }

                if (childControl.Controls.Count > 0)
                {
                    CustomizeReportViewer(childControl);
                }
            }
        }

        protected void ddList_PreRender(object sender, EventArgs e)
        {
            if (sender.GetType() == typeof(DropDownList))
            {
                DropDownList ddList = (DropDownList)sender;
                ListItemCollection listItems = ddList.Items;
                if ((listItems != null) && (listItems.Count > 0) && (listItems.FindByText("Excel") != null))
                {
                    foreach (ListItem list in listItems)
                    {
                        if (!(list.Value.Equals("EXCEL") || list.Value.Equals("Seleccionar un formato")))
                        {
                            list.Enabled = false;
                        }
                    }
                }
            }
        }
    }
}
