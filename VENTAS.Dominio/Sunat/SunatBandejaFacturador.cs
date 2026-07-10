using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VENTAS.Dominio.Entidades
{
    public class SunatBandejaFacturador
    {
            public string num_ruc      { get; set; }
            public string tip_docu     { get; set; }
            public string num_docu     { get; set; }
            public string fec_carg     { get; set; }
            public string fec_gene     { get; set; }
            public string fec_envi     { get; set; }
            public string des_obse     { get; set; }
            public string nom_arch     { get; set; }
            public string ind_situ     { get; set; }
            public string tip_arch     { get; set; }
            public string firm_digital { get; set; }
    }
}
