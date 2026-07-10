using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using VENTAS.Dominio.Entidades;

namespace VENTAS.Dominio.Entidades
{
    public class pedido_imprimir
    {
        public pedido_imprimir_cabecera Cabecera { get; set; }
        public IEnumerable<pedido_imprimir_detalle> Detalle { get; set; }
        
        
    }
}
