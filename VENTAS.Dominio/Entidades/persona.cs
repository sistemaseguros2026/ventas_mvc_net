
using System;
using System.Collections.Generic;
using System.Runtime.Serialization;

namespace VENTAS.Dominio.Entidades
{

    public class persona
    {

        public string ID_PERSONA { get; set; }
        public string ID_TIPO_PERSONA { get; set; }
        public string ID_TIPO_DOCUMENTO { get; set; }
        public string NUMERO_DOCUMENTO { get; set; }
        public string NOMBRES { get; set; }
        public string APELLIDO_PATERNO { get; set; }
        public string APELLIDO_MATERNO { get; set; }
        public string SEXO { get; set; }
        public DateTime? FECHA_NACIMIENTO { get; set; }


        public string DIRECCION { get; set; }
        public string TELEFONO { get; set; }
        public string CELULAR { get; set; }
        public string EMAIL { get; set; }
        public int? ESTADO { get; set; }
        public string USUARIO_CREACION { get; set; }
        //public bool? CON_NEGOCIO { get; set; }
        //public string CON_NEGOCIO_RUC { get; set; }
        //public string CON_NEGOCIO_NOMBRE { get; set; }
        public string NOMBRE_COMPLETO
        {
            get
            {
                var nombreCompleto = "";
                if (ID_TIPO_PERSONA == "1")
                {
                    nombreCompleto = string.Format("{0}, {1} {2}", NOMBRES, APELLIDO_PATERNO, APELLIDO_MATERNO);
                }
                else if (ID_TIPO_PERSONA == "2")
                {
                    nombreCompleto = string.Format("{0}", NOMBRES);
                }
                return nombreCompleto;
            }
        }

        public string ID_TIPO_DOCUMENTO_NOMBRE { get; set; }
        public string ID_TIPO_PERSONA_NOMBRE { get; set; }
        public string ESTADO_NOMBRE { get; set; }
        public bool? CLIENTE_PREMIUM { get; set; }
        public string USUARIO_MODIFICACION_PREMIIUN { get; set; }
        public DateTime? FECHA_MODIFICACION_PREMIUN { get; set; }
        public IEnumerable<persona_domicilio> Domicilios { get; set; }

        public string UBIGEO { get; set; }
        public string CODIGO_DEPARTAMENTO { get; set; }
        public string CODIGO_PROVINCIA { get; set; }
        public string CODIGO_DISTRITO { get; set; }
        public short? ID_TIPO_CLIENTE { get; set; }
        public bool? VALIDADO_RENIEC { get; set; }

        //public string ID_EMPLEADO_SUCURSAL { get; set; }
        public string ID_VENDEDOR_SUCURSAL { get; set; }
        public short? ID_CLASIFICACION_CLIENTE { get; set; }

    }
}

