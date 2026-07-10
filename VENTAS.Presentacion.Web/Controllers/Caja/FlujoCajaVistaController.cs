using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace VENTAS.Presentacion.Web.Controllers.Caja
{
    [RoutePrefix("Caja/Flujo")]
    public class FlujoCajaVistaController : Controller
    {
        [HttpGet]
        [Route("Index")]
        public PartialViewResult Index()
        {
            return PartialView("~/Views/Caja/Flujo.cshtml");
        }
    }
}