
using System;
using System.Collections.Generic;
using System.Runtime.Serialization;

namespace VENTAS.Dominio.Entidades
{

    public class persona_listar : persona
    {

        //public string NOMBRE_COMPLETO
        //{
        //    get
        //    {
        //        var nombreCompleto = "";
        //        if (ID_TIPO_PERSONA == "1")
        //        {
        //            nombreCompleto = string.Format("{0}, {1} {2}", NOMBRES, APELLIDO_PATERNO, APELLIDO_MATERNO);
        //        }
        //        else if (ID_TIPO_PERSONA == "2")
        //        {
        //            nombreCompleto = string.Format("{0}", NOMBRES);
        //        }
        //        return nombreCompleto;
        //    }
        //}

        //public string ID_TIPO_DOCUMENTO_NOMBRE { get; set; }
        //public string ID_TIPO_PERSONA_NOMBRE { get; set; }
        //public string ESTADO_NOMBRE { get; set; }

        public string ID_EMPLEADO_SUCURSAL { get; set; }
        public string ID_SUCURSAL { get; set; }
        public string ID_SUCURSAL_NOMBRE { get; set; }
        public string ID_CARGO { get; set; }
        public string ID_CARGO_NOMBRE { get; set; }
        public string NOMBRE_ALIAS { get; set; }
        public int? ESTADO_EMPLEADO { get; set; }
        public bool? PERSONA_FALLECIDA { get; set; }
        //public int? EDAD { get; set; }
        public int EDAD
        {
            get
            {
                var result = 0;

                if (this.FECHA_NACIMIENTO != null)
                    result = DateTime.Today.AddTicks(-this.FECHA_NACIMIENTO.Value.Ticks).Year - 1;

                return result;
            }
        }
        public string ID_CLASIFICACION_CLIENTE_NOMBRE { get; set; }
        public string ID_VENDEDOR_SUCURSAL_NOMBRE { get; set; }
        //public string DIRECCION { get; set; }
        public string DEPARTAMENTO { get; set; }
        public string PROVINCIA { get; set; }
        public string DISTRITO { get; set; }

        //public IEnumerable<persona_domicilio> Domicilios { get; set; }

    }
}

