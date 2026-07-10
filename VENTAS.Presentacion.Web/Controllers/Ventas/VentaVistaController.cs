using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace VENTAS.Presentacion.Web.Controllers.Ventas
{
    [RoutePrefix("Ventas/Venta")]
    public class VentaVistaController : Controller
    {
        [HttpGet]
        [Route("Venta")]
        public PartialViewResult Index()
        {
            return PartialView("~/Views/Ventas/Venta/Venta.cshtml");
        }

        [HttpGet]
        [Route("Busqueda")]
        public PartialViewResult Busqueda()
        {
            return PartialView("~/Views/Ventas/Venta/VentaBusqueda.cshtml");
        }
        [HttpGet]
        [Route("Cliente")]
        public PartialViewResult Cliente()
        {
            return PartialView("~/Views/Ventas/Venta/VentaCliente.cshtml");
        }
        [HttpGet]
        [Route("Generar")]
        public PartialViewResult Generar()
        {
            return PartialView("~/Views/Ventas/Venta/VentaGenerar.cshtml");
        }
        [HttpGet]
        [Route("Mantenimiento")]
        public PartialViewResult Mantenimiento()
        {
            return PartialView("~/Views/Ventas/Venta/VentaMantenimiento.cshtml");
        }
        [HttpGet]
        [Route("Pedido")]
        public PartialViewResult Pedido()
        {
            return PartialView("~/Views/Ventas/Venta/VentaPedido.cshtml");
        }
    }
}