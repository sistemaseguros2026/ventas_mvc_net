
using System;
using System.Collections.Generic;
using System.Runtime.Serialization;

namespace VENTAS.Dominio.Entidades
{

    public class usuario_listar : usuario
    {
        public string ID_ROL_NOMBRE { get; set; }
        public string ID_TIPO_DOCUMENTO { get; set; }
        public string ID_TIPO_DOCUMENTO_NOMBRE { get; set; }
        public string NUMERO_DOCUMENTO { get; set; }
        public string NOMBRES { get; set; }
        public string APELLIDO_PATERNO { get; set; }
        public string APELLIDO_MATERNO { get; set; }

        public IEnumerable<usuario_sucursal_autenticar> Sucursales { get; set; }

        public int? NRO_SUCURSALES { get; set; }
        public string ESTADO_NOMBRE { get; set; }

        public string NOMBRE_COMPLETO
        {
            get
            {
                var nombreCompleto = "";
                if (!string.IsNullOrEmpty(ID_PERSONA))
                    nombreCompleto = string.Format("{0}, {1} {2}", NOMBRES, APELLIDO_PATERNO, APELLIDO_MATERNO);

                return nombreCompleto;
            }
        }
    }
}

