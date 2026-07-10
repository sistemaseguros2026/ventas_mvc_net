using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using VENTAS.Dominio.Entidades;
namespace VENTAS.Presentacion.Web.Models
{
    public class UsuarioViewModel
    {
        public usuario Usuario { get; set; }
        public IEnumerable<usuario_sucursal> Sucursales { get; set; }
        public IEnumerable<menu> Menu { get; set; }
    }
}