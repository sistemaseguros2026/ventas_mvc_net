
using System;
using System.Collections.Generic;
using System.Runtime.Serialization;

namespace VENTAS.Dominio.Entidades
{

    public class usuario_sucursal
    {

        public string ID_USUARIO_SUCURSAL { get; set; }
        public string ID_USUARIO { get; set; }
        public string ID_SUCURSAL { get; set; }
        public bool? PRINCIPAL { get; set; }
        public string USUARIO_REGISTRO { get; set; }
        public int? ESTADO { get; set; }

    }
}

