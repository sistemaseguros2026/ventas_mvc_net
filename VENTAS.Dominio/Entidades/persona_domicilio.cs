
using System;
using System.Collections.Generic;
using System.Runtime.Serialization;

namespace VENTAS.Dominio.Entidades
{

    public class persona_domicilio
    {
        public int? ID_PERSONA_DOMICILIO { get; set; }
        public string ID_PERSONA { get; set; }
        public string DIRECCION { get; set; }
        public bool? PRINCIPAL { get; set; }
        //public int ESTADO { get; set; }
        public string USUARIO_CREACION { get; set; }
        public string DEPARTAMENTO { get; set; }
        public string PROVINCIA { get; set; }
        public string UBIGEO { get; set; }
        public string UBIGEO_DESC { get; set; }
        public string REFERENCIA { get; set; }
        
    }
}

