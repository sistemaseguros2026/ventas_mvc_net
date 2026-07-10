using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using VENTAS.Dominio.Entidades;

namespace VENTAS.Dominio.Entidades { 
    public class usuario_sucursal_registrar : usuario_sucursal
    {
        public string RAZON_SOCIAL { get; set; }
        public string RUC { get; set; }
                
    }
}
