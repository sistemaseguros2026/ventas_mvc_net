using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using VENTAS.Dominio.Entidades;

namespace VENTAS.Dominio.Entidades
{
    public class cliente_registrar : persona
    {
        public string ID_CLIENTE { get; set; }
        public string USUARIO_REGISTRO { get; set; }
        public string ID_TIPO_DOCUMENTO_NOMBRE { get; set; }
        public int? ID_PERSONA_DOMICILIO { get; set; }
        public string DEPARTAMENTO { get; set; }
        public string PROVINCIA { get; set; }
        public string UBIGEO { get; set; }
        public string UBIGEO_DESC { get; set; }

    }
}
