using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Net.Http;
using RazorEngine;
using RazorEngine.Templating;
using System.IO;

namespace VENTAS.Presentacion.Web.Helper
{
    public class HelperRazorView
    {
        private ExecuteContext context = new ExecuteContext();

        public string TemplateName { get; set; }
        public string Template { get; set; }
        public object Model { get; set; }
        public dynamic ViewBag
        {
            get
            {
                return "";//context.ViewBag;
            }
        }

        public HelperRazorView()
        {
        }

        public HelperRazorView(string templateName)
        {
            this.TemplateName = templateName;
        }

        public HelperRazorView(string templateName, object model)
            : this(templateName)
        {
            this.Model = model;
        }

        public string Run()
        {
            string content = null;
            if (!string.IsNullOrEmpty(this.TemplateName))
            {
                //using (var tw = new TextWriter())
                //{
                //    //content=Razor.Resolve(this.TemplateName, this.Model).Run(this.context, tw);
                //    Razor.Resolve(this.TemplateName, this.Model).Run(this.context, tw);
                    
                //}
                
            }
            else if (!string.IsNullOrEmpty(this.Template))
            {
                content =Razor.Parse(this.Template, this.Model);
            }

            return content;
        }
    }
}
