
using System;
using System.Collections.Generic;
using System.Runtime.Serialization;

namespace VENTAS.Dominio.Entidades
{

    public class menu
    {
        public string ID_MENU { get; set; }
        public string ID_MENU_PADRE { get; set; }
        public string NOMBRE { get; set; }
        public string URL { get; set; }
        public int? NIVEL { get; set; }
        public int? ORDEN { get; set; }
        public string ICONO { get; set; }
        public int? ESTADO { get; set; }

    }
}

