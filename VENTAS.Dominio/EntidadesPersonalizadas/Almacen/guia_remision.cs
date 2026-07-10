using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using VENTAS.Dominio.Entidades;

namespace VENTAS.Dominio.Entidades
{
    public class guia_remision
    {
        public guia_remision_cabecera Cabecera { get; set; }
        public IEnumerable<traslado_detalle> Detalle { get; set; }
        
        
    }
}
