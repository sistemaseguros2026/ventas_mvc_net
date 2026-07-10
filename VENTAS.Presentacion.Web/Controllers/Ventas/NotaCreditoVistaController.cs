using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace VENTAS.Presentacion.Web.Controllers
{
    [RoutePrefix("Ventas/NotaCredito")]
    public class NotaCreditoVistaController : Controller
    {
        [HttpGet]
        [Route("NotaCredito")]
        public PartialViewResult NotaCredito()
        {
            return PartialView("~/Views/Ventas/NotaCredito/NotaCredito.cshtml");
        }
        [HttpGet]
        [Route("NotaCreditoTemp")]
        public PartialViewResult NotaCreditoTemp()
        {
            return PartialView("~/Views/Ventas/NotaCredito/NotaCreditoTemp.cshtml");
        }

        [HttpGet]
        [Route("Bandeja")]
        public PartialViewResult Bandeja()
        {
            return PartialView("~/Views/Ventas/NotaCredito/BandejaNotaCredito.cshtml");
        }

        [HttpGet]
        [Route("Mantenimiento")]
        public PartialViewResult Mantenimiento()
        {
            return PartialView("~/Views/Ventas/NotaCredito/MantenimientoNotaCredito.cshtml");
        }

    }
}

