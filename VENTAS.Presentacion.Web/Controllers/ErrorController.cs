using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.Mvc;

namespace VENTAS.Presentacion.Web.Controllers
{
    public class ErrorController : Controller
    {
        public ActionResult AccesoDenegado()
        {
            //HttpContext.Response.StatusCode = (int)HttpStatusCode.MethodNotAllowed;
            if (Request.IsAjaxRequest())
            {
                return Json(new { state = false, statusCode = HttpStatusCode.MethodNotAllowed, message = "Acceso denegado." }, JsonRequestBehavior.AllowGet);
            }
            return View();
        }
        public ActionResult SesionExpirada()
        {
            //HttpContext.Response.StatusCode = 999;//(int)HttpStatusCode.NonAuthoritativeInformation;
            if (Request.IsAjaxRequest())
            {
                return Json(new { state = false, statusCode = 999, message = "La sesión de usuario ha terminado." }, JsonRequestBehavior.AllowGet);
            }

            return View();
        }
        public ActionResult PaginaNoEncontrada()
        {
            HttpContext.Response.StatusCode = 404;
            if (Request.IsAjaxRequest())
            {
                //HttpContext.Response.StatusCode = 404;
                return Json(new { state = false, statusCode = 404, message="No se encontró la página solicitada" }, JsonRequestBehavior.AllowGet);
            }

            return View("PaginaNoEncontrada");
        }
        public ActionResult ErrorServidor()
        {
            //HttpContext.Response.StatusCode = 500;
            if (Request.IsAjaxRequest())
            {
                return Json(new { state = false, statusCode = 500, message = "Ocurrió un error interno en el servidor" }, JsonRequestBehavior.AllowGet);
            }

            return View("ErrorServidor");
        }
      
        /*Falta para cuando no se encuentra la pagina*/


    }
}
