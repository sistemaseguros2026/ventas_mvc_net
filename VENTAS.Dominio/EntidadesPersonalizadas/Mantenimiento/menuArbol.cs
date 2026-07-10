
using System;
using System.Collections.Generic;
using System.Runtime.Serialization;

namespace VENTAS.Dominio.Entidades
{

    public class menuArbol : menu
    {
        public List<menuHijo> HIJOS { get; set; }
        public bool SELECTED { get; set; }
    }
    public class menuHijo : menu
    {
        public bool SELECTED { get; set; }
    }
}

