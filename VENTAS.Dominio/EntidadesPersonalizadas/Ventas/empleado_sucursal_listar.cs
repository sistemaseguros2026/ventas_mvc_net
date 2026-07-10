
using System;
using System.Collections.Generic;
using System.Runtime.Serialization;

namespace VENTAS.Dominio.Entidades
{

    public class empleado_sucursal_listar : empleado_sucursal
    {
        //public string CARGO_NOMBRE { get; set; }
        //public string ID_PERSONA { get; set; }
        public string APELLIDO_PATERNO { get; set; }
        public string APELLIDO_MATERNO { get; set; }
        public string NOMBRES { get; set; }
        public string NUMERO_DOCUMENTO { get; set; }
        public string NOMBRES_COMPLETO
        {
            get
            {
                return string.Format("{0},{1} {2}", NOMBRES, APELLIDO_PATERNO, APELLIDO_MATERNO);
            }
        }

       
        public string ID_SUCURSAL_NOMBRE { get; set; }
        public string ID_CARGO_NOMBRE { get; set; }

    }
}

