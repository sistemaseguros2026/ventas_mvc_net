
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Runtime.Serialization;
using System.Text;

namespace VENTAS.Dominio.Entidades
{

    public class articulo_listar : articulo
    {
        public string ID_CATEGORIA_NOMBRE { get; set; }
        public string ID_UNIDAD_MEDIDA_NOMBRE { get; set; }
        public string ESTADO_NOMBRE { get; set; }
        
    }

}


