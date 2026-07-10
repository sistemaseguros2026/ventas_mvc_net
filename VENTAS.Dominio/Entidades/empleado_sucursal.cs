
using System;
using System.Collections.Generic;
using System.Runtime.Serialization;

namespace VENTAS.Dominio.Entidades
{

    public class empleado_sucursal
    {

        public string ID_EMPLEADO_SUCURSAL { get; set; }
        public string ID_SUCURSAL { get; set; }
        public string ID_CARGO { get; set; }
        public string ID_PERSONA { get; set; }
        public string TELEFONO { get; set; }
        public string CELULAR { get; set; }
        public string EMAIL { get; set; }
        public string FOTO { get; set; }
        public int? ESTADO { get; set; }
        public string USUARIO_CREACION { get; set; }

    }
}

