
using System;
namespace VENTAS.Dominio.Entidades
{
    public class traslado_detalle_registrar : traslado_detalle
    {
        public int? ID_UNIDAD_MEDIDA { get; set; }
        public string NOMBRE { get; set; }
        public string CODIGO { get; set; }
        public int? CANTIDAD_LIMITE { get; set; }
        public string ID_UNIDAD_MEDIDA_DESC { get; set; }
        public string ID_UNIDAD_MEDIDA_PREF { get; set; }
        //public string CODIGO_UNIDAD_MEDIDA { get; set; }

    }
}

