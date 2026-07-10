
using System;
using System.Collections.Generic;
using System.Runtime.Serialization;

namespace VENTAS.Dominio.Entidades
{

    public class cliente
    {
        public string ID_CLIENTE { get; set; }
        public string ID_PERSONA { get; set; }
        public string USUARIO_REGISTRO { get; set; }
        public int? ESTADO { get; set; }

    }
}

