using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace VENTAS.Presentacion.Web.Controllers
{
    [RoutePrefix("Almacen/Ingreso")]
    public class IngresoVistaController : Controller
    {
        [HttpGet]
        [Route("Ingreso")]
        public PartialViewResult Salida()
        {
            return PartialView("~/Views/Almacen/Ingreso/Ingreso.cshtml");
        }
        [HttpGet]
        [Route("Bandeja")]
        public PartialViewResult Bandeja()
        {
            return PartialView("~/Views/Almacen/Ingreso/BandejaIngreso.cshtml");
        }
        [HttpGet]
        [Route("Mantenimiento")]
        public PartialViewResult Mantenimiento()
        {
            return PartialView("~/Views/Almacen/Ingreso/MantenimientoIngreso.cshtml");
        }
        [HttpGet]
        [Route("Generar")]
        public PartialViewResult Generar()
        {
            return PartialView("~/Views/Almacen/Ingreso/GenerarIngreso.cshtml");
        }

        [HttpGet]
        [Route("Eliminar")]
        public PartialViewResult Eliminar()
        {
            return PartialView("~/Views/Almacen/Ingreso/EliminarIngreso.cshtml");
        }
    }
}