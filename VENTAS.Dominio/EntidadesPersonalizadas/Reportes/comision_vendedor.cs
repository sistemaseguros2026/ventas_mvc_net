using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VENTAS.Dominio.Entidades
{
    public class comision_vendedor
    {
        public string ID_SUCURSAL { get; set; }
        public string DESCRIPCION { get; set; }
        public DateTime? FECHA_INICIO { get; set; }
        public DateTime? FECHA_FIN { get; set; }

        public string ID_EMPLEADO_SUCURSAL { get; set; }
        public string VENDEDOR { get; set; }
        public string ID_TIPO_COMPROBANTE_NOMBRE { get; set; }
        public string SERIE_COMPROBANTE { get; set; }
        public string NUMERO_COMPROBANTE { get; set; }

        public decimal? TOTAL_VENTA { get; set; }
        public decimal? TOTAL_PAGADO { get; set; }
        public DateTime? FECHA_VENTA { get; set; }
        public DateTime? FECHA_PAGO { get; set; }
        public decimal? MONTO_FACTURADO { get; set; }//OBSOLETO
        public decimal? COMISION { get; set; }
        public string ESTADO { get; set; }
        public string CLIENTE_NOMBRE { get; set; }
        public decimal? MONTO_COMISIONADO { get; set; }
        public string ID_TIPO_VENTA_NOMBRE { get; set; }
        public int? DIAS_CREDITO { get; set; }
        public DateTime? FECHA_PLAZO_CREDITO { get; set; }
        public int? DIAS_FUERA_CREDITO { get; set; }
    }
}
