using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using VENTAS.Dominio.Entidades;

namespace VENTAS.Dominio.Entidades
{
    public class facturador_sunat 
    {
        public string NUM_RUC { get; set; }
        public string TIP_DOCU { get; set; }
        public string NUM_DOCU { get; set; }
        public string FEC_CARG { get; set; }
        public string FEC_GENE{ get; set; }
        public string FEC_ENVI { get; set; }
        public string DES_OBSE { get; set; }
        public string NOM_ARCH { get; set; }
        public string TIP_ARCH { get; set; }
        public string IND_SITU { get; set; }
        public string FIRM_DIGITAL { get; set; }

        
    }
}
