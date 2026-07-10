using System.Reflection;
using System.Web.Mvc;
using Autofac;
using Autofac.Integration.Mvc;
using Autofac.Integration.WebApi;
using System.Web.Http;

namespace VENTAS.Presentacion.Web
{
    public class DIServicesConfig
    {
        public static void Register()
        {
            var builder = new ContainerBuilder();

            builder.RegisterModule<Modulos>();
            builder.RegisterControllers(Assembly.GetExecutingAssembly());//Register MVC Controllers
            builder.RegisterApiControllers(Assembly.GetExecutingAssembly());//Register WebApi Controllers

            var container = builder.Build();
            DependencyResolver.SetResolver(new AutofacDependencyResolver(container)); //Set the MVC DependencyResolver
            GlobalConfiguration.Configuration.DependencyResolver = new AutofacWebApiDependencyResolver((IContainer)container); //Set the WebApi DependencyResolver

            
        }
    }
}