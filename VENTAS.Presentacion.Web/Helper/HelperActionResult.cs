using System;
using System.IO;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Reflection;
using System.Threading;
using System.Threading.Tasks;
using System.Web.Http;
using RazorEngine;
using VENTAS.Infraestructura.Helper;
using System.Web.Mvc;
using System.Web;
using System.Web.Routing;
using RazorEngine.Templating;

namespace VENTAS.Presentacion.Web.Helper
{

    public class HelperActionResult : IHttpActionResult
    {
        private readonly string _view;
        private readonly dynamic _model;
        protected ControllerContext _context { get; set; }
        protected bool _partial { get; set; }

        public HelperActionResult(string viewName,bool partial=true)
        {
            //LoadView(viewName);
            _view = partial?HelperViewRender.RenderPartialView(viewName):HelperViewRender.RenderView(viewName);
            _model = new object();
        }
        public HelperActionResult(string viewName, dynamic model, bool partial = true)
        {
            //LoadView(viewName);
            _view = partial ? HelperViewRender.RenderPartialView(viewName) : HelperViewRender.RenderView(viewName);
            _model = model;
        }

        public Task<HttpResponseMessage> ExecuteAsync(CancellationToken cancellationToken)
        {
            var response = new HttpResponseMessage(HttpStatusCode.OK);
            //var parsedView = _view;//Razor.Parse(_view, _model);
            response.Content = new StringContent(_view, System.Text.Encoding.UTF8, "text/html");
            //response.Content.Headers.ContentType = new MediaTypeHeaderValue("text/html");
            return Task.FromResult(response);
        }

        private static string LoadView(string name)
        {
            var webPath = Funciones.GetWebPathRoot();
            var view = File.ReadAllText(Path.Combine(webPath, name));
            return view;
        }
        //public static string GetWebPathRoot()
        //{
        //    string codeBase = Assembly.GetExecutingAssembly().CodeBase;
        //    UriBuilder uri = new UriBuilder(codeBase);
        //    string path = Uri.UnescapeDataString(uri.Path);
        //    var binPath = Path.GetDirectoryName(path);
        //    var webPath = Path.GetDirectoryName(binPath);
        //    return webPath;

        //}
  
        
    }

}