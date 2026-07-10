using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using VENTAS.Dominio.Entidades;

namespace VENTAS.Dominio.Entidades
{
    public class venta_registrar : venta
    {
        public pedido Pedido { get; set; }
        public IEnumerable<pedido_detalle_registrar> PedidoDetalle { get; set; }
        public IEnumerable<venta_forma_pago> FormasPago { get; set; }

        public credito Credito { get; set; }

        public string ID_FLUJO_CAJA { get; set; }
        public string TIPO_DOCUMENTO_CLIENTE { get; set; }
        public string NUMERO_DOCUMENTO_CLIENTE { get; set; }
        public string RUC_SUCURSAL { get; set; }
        public string ID_INSERT { get; set; }

        public int? ID_BANCO { get; set; }
        //public int? COD_LOCAL_EMISOR_INT { get; set; }
        public string COD_LOCAL_EMISOR { get; set; }
        public string CLIENTE_NOMBRE_SIMPLE { get; set; }
    }
}
