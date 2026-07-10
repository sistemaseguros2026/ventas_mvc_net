
using System;
using System.Collections.Generic;
using System.Runtime.Serialization;

namespace VENTAS.Dominio.Entidades
{

    public class usuario_login 
    {
        public usuario Usuario { get; set; }
        public IEnumerable<usuario_sucursal_autenticar> Sucursales { get; set; }
        public IEnumerable<menu> Menu { get; set; }
        public bool? SuperUsuario { get; set; }
        
    }
}

