using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using VENTAS.Dominio.Entidades;

namespace VENTAS.Presentacion.Web.Helper
{
    public class HelperSession
    {
        public static usuario_login UsuarioLogin
        {
            get { return System.Web.HttpContext.Current.Session["usuario_login"] as usuario_login; }
            set { System.Web.HttpContext.Current.Session["usuario_login"] = value; }
        }
    }
}