
using System;
using System.Collections.Generic;
using System.Runtime.Serialization;

namespace VENTAS.Dominio.Entidades
{

    public class usuario_sucursal_menu
    {

        public string ID_USUARIO_SUCURSAL { get; set; }
        public string ID_MENU { get; set; }
        public int? ESTADO { get; set; }
        public string USUARIO_CREACION { get; set; }

    }
}

