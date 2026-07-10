using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using VENTAS.Dominio.Entidades;

namespace VENTAS.Dominio.Entidades
{
    public class boleta_nota_credito
    {
        public boleta_nota_credito_cabecera Cabecera { get; set; }
        public IEnumerable<boleta_nota_credito_detalle> Detalle { get; set; }
        
        
    }
}
