using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Web.Routing;
using System.Web.Security;
using System.Web.SessionState;
using System.Web.Http;
using System.Web.Optimization;
using Newtonsoft.Json;
using VENTAS.Infraestructura.Helper;

namespace VENTAS.Presentacion.Web
{
    public class Global : HttpApplication
    {
        void Application_Start(object sender, EventArgs e)
        {
            ViewEngines.Engines.Clear();
            ViewEngines.Engines.Add(new RazorViewEngine());
            GlobalConfiguration.Configuration.Formatters.JsonFormatter.SerializerSettings = new JsonSerializerSettings{
                                                                                                                           // NullValueHandling = NullValueHandling.Ignore,
                                                                                                                            DateFormatString = "dd/MM/yyyy"
                                                                                                                        };

            //var settingsJson = new JsonSerializerSettings()
            //{
            //    NullValueHandling = NullValueHandling.Ignore,
            //    DateFormatString = "dd/MM/yyyy"
            //};

            FilterConfig.RegisterGlobalFilters(GlobalFilters.Filters);
            FilterConfigApi.RegisterGlobalApiFilters(System.Web.Http.GlobalConfiguration.Configuration.Filters);
            GlobalConfiguration.Configure(WebApiConfig.Register);
            RouteConfig.RegisterRoutes(RouteTable.Routes);
            BundleConfig.RegisterBundles(BundleTable.Bundles);

            DIServicesConfig.Register();

            MvcHandler.DisableMvcResponseHeader = true;
            // 👇 DESACTIVA minificación de bundles para desarrollo
            BundleTable.EnableOptimizations = false;
        }
        protected void Application_PostAuthorizeRequest()
        {
            System.Web.HttpContext.Current.SetSessionStateBehavior(System.Web.SessionState.SessionStateBehavior.Required);
            //if (IsWebApiRequest())
            //{
            //    HttpContext.Current.SetSessionStateBehavior(SessionStateBehavior.Required);
            //}
        }

        //private bool IsWebApiRequest()
        //{
        //    return HttpContext.Current.Request.AppRelativeCurrentExecutionFilePath.StartsWith(WebApiConfig.UrlPrefixRelative);
        //}

        //protected void Application_Error(object sender, EventArgs e)
        //{
            
        //    Exception ex = Server.GetLastError();
        //    ex.WriteLogExeption();

            


        //}
    }
}