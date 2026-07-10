using System;
using System.Reflection;
using Autofac;

namespace VENTAS.Presentacion.Web
{
    public class Modulos : Autofac.Module
    {
        protected override void Load(ContainerBuilder builder)
        {


            builder.RegisterAssemblyTypes(Assembly.Load("VENTAS.Servicio"))
                .Where(type => type.Name.EndsWith("Service", StringComparison.Ordinal))
                .AsImplementedInterfaces();

            builder.RegisterAssemblyTypes(Assembly.Load("VENTAS.Servicio"))
               .Where(type => type.Name.EndsWith("Validacion", StringComparison.Ordinal))
               .AsSelf();

            builder.RegisterAssemblyTypes(Assembly.Load("VENTAS.Infraestructura"))
                  .Where(type => type.Name.EndsWith("Repository", StringComparison.Ordinal))
                  .AsImplementedInterfaces();

        }
    }
}