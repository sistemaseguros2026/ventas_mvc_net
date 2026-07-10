using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace VENTAS.Presentacion.Web.Controllers.Reportes
{
    [RoutePrefix("Reportes/Reporte")]
    public class ReporteViewController : Controller
    {
        [HttpGet]
        [Route("ComisionVendedor")]
        public PartialViewResult ComisionVendedor()
        {
            return PartialView("~/Views/Reporte/ComisionVendedor.cshtml");
        }

        [HttpGet]
        [Route("CreditosPorCobrar")]
        public PartialViewResult CreditosPorCobrar()
        {
            return PartialView("~/Views/Reporte/CreditosPorCobrar.cshtml");
        }

        [HttpGet]
        [Route("VentasRangoFecha")]
        public PartialViewResult VentasRangoFecha()
        {
            return PartialView("~/Views/Reporte/VentasRangoFecha.cshtml");
        }

        [HttpGet]
        [Route("FlujosCajaMensual")]
        public PartialViewResult FlujosCajaMensual()
        {
            return PartialView("~/Views/Reporte/FlujoCajaMensual.cshtml");
        }

        [HttpGet]
        [Route("ArticuloMovimientoMensual")]
        public PartialViewResult ArticuloMovimientoMensual()
        {
            return PartialView("~/Views/Reporte/ArticuloMovimientoMensual.cshtml");
        }

        [HttpGet]
        [Route("VentaArticulosTop")]
        public PartialViewResult VentaArticulosTop()
        {
            return PartialView("~/Views/Reporte/VentaArticulosTop.cshtml");
        }
        [HttpGet]
        [Route("VentaClientesTop")]
        public PartialViewResult VentaClientesTop()
        {
            return PartialView("~/Views/Reporte/VentaClientesTop.cshtml");
        }

        [HttpGet]
        [Route("CreditosPorVendedor")]
        public PartialViewResult CreditosPorVendedor()
        {
            return PartialView("~/Views/Reporte/CreditosVendedor.cshtml");
        }
    }
}