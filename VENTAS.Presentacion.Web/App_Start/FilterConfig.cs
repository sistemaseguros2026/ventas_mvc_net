using System.Web;
using System.Web.Mvc;
using VENTAS.Presentacion.Web.Helper;

namespace VENTAS.Presentacion.Web
{
    public class FilterConfig
    {
        public static void RegisterGlobalFilters(GlobalFilterCollection filters)
        {
            filters.Add(new HandleErrorAttribute());
            filters.Add(new HelperActionFilter.HelperActionFilterAttribute());
            //filters.Add(new HelperActionFilterApi.HelperActionFilterApiAttribute());
        }
    }
    public class FilterConfigApi
    {
        public static void RegisterGlobalApiFilters(System.Web.Http.Filters.HttpFilterCollection filters)
        {
            filters.Add(new HelperActionFilterApi.HelperActionFilterApiAttribute());
        }
    }
}