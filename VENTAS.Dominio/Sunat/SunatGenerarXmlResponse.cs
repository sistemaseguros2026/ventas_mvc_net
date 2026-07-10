using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VENTAS.Dominio.Entidades
{
    public class SunatGenerarXmlResponse
    {
            public string validacion { get; set; }
            public string mensaje { get; set; }
            public IEnumerable<SunatBandejaFacturador> listaBandejaFacturador { get; set; }
           
    }
}
