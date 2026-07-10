
using System;
using System.Collections.Generic;
using System.Runtime.Serialization;

namespace VENTAS.Dominio.Entidades
{

    public class sucursal
    {

        public string ID_SUCURSAL { get; set; }
        public string RAZON_SOCIAL { get; set; }
        public string RUC { get; set; }
        public string DIRECCION { get; set; }
        public string TELEFONO { get; set; }
        public string EMAIL { get; set; }
        public string ID_REPRESENTANTE { get; set; }
        public string LOGO { get; set; }
        public decimal? IMPUESTO { get; set; }
        public string USUARIO_REGISTRO { get; set; }
        public string UBIGEO { get; set; }
        public int? ESTADO { get; set; }

    }
}

