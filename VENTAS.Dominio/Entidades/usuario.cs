
using System;
using System.Collections.Generic;
using System.Runtime.Serialization;

namespace VENTAS.Dominio.Entidades
{

    public class usuario
    {

        public string ID_USUARIO { get; set; }
        public string ID_PERSONA { get; set; }
        public string ID_ROL { get; set; }
        public string USUARIO { get; set; }
        public string CONTRASENIA { get; set; }
        public int? ESTADO { get; set; }

        public string ID_EMPLEADO_SUCURSAL { get; set; }
    }
}

