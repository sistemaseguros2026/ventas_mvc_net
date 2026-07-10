using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace VENTAS.Presentacion.Web.Controllers.Compras
{
    [RoutePrefix("Compras/Ingreso")]
    public class IngresoVistaController : Controller
    {
        [HttpGet]
        [Route("Index")]
        public PartialViewResult Index()
        {
            return PartialView("~/Views/Compras/Ingreso/Index.cshtml");
        }
        [HttpGet]
        [Route("Busqueda")]
        public PartialViewResult Busqueda()
        {
            return PartialView("~/Views/Compras/Ingreso/Busqueda.cshtml");
        }
        [HttpGet]
        [Route("Mantenimiento")]
        public PartialViewResult Mantenimiento()
        {
            return PartialView("~/Views/Compras/Ingreso/Mantenimiento.cshtml");
        }
    }
}