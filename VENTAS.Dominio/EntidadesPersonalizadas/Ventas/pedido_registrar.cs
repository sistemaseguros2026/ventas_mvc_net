using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using VENTAS.Dominio.Entidades;

namespace VENTAS.Dominio.Entidades
{
    public class pedido_registrar : pedido
    {
        public string ID_INSERT { get; set; }
        public IEnumerable<pedido_detalle_registrar> PedidoDetalle { get; set; }
        
    }
}
