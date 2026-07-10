using System;
using System.Web.Mvc;
using System.Web.Security;
using VENTAS.Dominio.Entidades;
using VENTAS.Dominio.EntidadesTransaccionales;
using VENTAS.Infraestructura.Helper;
using VENTAS.Presentacion.Web.Helper;
using VENTAS.Presentacion.Web.Models;
using VENTAS.Servicio.Interfaces;

namespace VENTAS.Presentacion.Web.Controllers
{
    public class AppController : Controller
    {
        private readonly IUsuarioService _usuarioService;
        public AppController(IUsuarioService usuarioService)
        {
            _usuarioService = usuarioService;

        }
        public ActionResult Login()
        {
            return View();
        }
        [HttpPost]
        public JsonResult Autenticar(usuario usuario)
        {
            var result = new ResultEntityResponse<usuario_login>();
            try
            {
                result = _usuarioService.Autenticar(usuario);
                if (result.StateResult)
                {
                    HelperSession.UsuarioLogin = result.Data;
                }

                
            }
            catch (Exception ex)
            {
                ex.WriteLogExeption();
            }
            return Json(result, JsonRequestBehavior.AllowGet);//RedirectToAction("Index", "App");

        }

        public ActionResult Index()
        {

            return View();
        }

        public PartialViewResult Menu()
        {
            var usuario = HelperSession.UsuarioLogin;
            return PartialView("~/Views/Shared/_Menu.cshtml", usuario);
        }
        public PartialViewResult Header()
        {
            //var usuario = Session["UsuarioSesion"] as UsuarioSesion;
            return PartialView("~/Views/Shared/_Header.cshtml");
        }
        public PartialViewResult HeaderButton()
        {
            //var usuario = Session["UsuarioSesion"] as UsuarioSesion;
            return PartialView("~/Views/Shared/_HeaderButton.cshtml");
        }
        public PartialViewResult Footer()
        {
            //var usuario = Session["UsuarioSesion"] as UsuarioSesion;
            return PartialView("~/Views/Shared/_Footer.cshtml");
        }

        public ActionResult LogOff()
        {
            FormsAuthentication.SignOut();
            Session.Clear();
            Session.Abandon();
            return RedirectToAction("Login", "App");
        }


        public ActionResult Reportes()
        {
            return View();
        }

       
    }
}
