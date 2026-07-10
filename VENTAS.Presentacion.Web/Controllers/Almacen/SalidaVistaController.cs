using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace VENTAS.Presentacion.Web.Controllers
{
    [RoutePrefix("Almacen/Salida")]
    public class SalidaVistaController : Controller
    {
        [HttpGet]
        [Route("Salida")]
        public PartialViewResult Salida()
        {
            return PartialView("~/Views/Almacen/Salida/Salida.cshtml");
        }
        [HttpGet]
        [Route("Bandeja")]
        public PartialViewResult Bandeja()
        {
            return PartialView("~/Views/Almacen/Salida/BandejaSalida.cshtml");
        }
        [HttpGet]
        [Route("Mantenimiento")]
        public PartialViewResult Mantenimiento()
        {
            return PartialView("~/Views/Almacen/Salida/MantenimientoSalida.cshtml");
        }
        [HttpGet]
        [Route("Generar")]
        public PartialViewResult Generar()
        {
            return PartialView("~/Views/Almacen/Salida/GenerarSalida.cshtml");
        }
        [HttpGet]
        [Route("Eliminar")]
        public PartialViewResult Eliminar()
        {
            return PartialView("~/Views/Almacen/Salida/EliminarSalida.cshtml");
        }
    }
}