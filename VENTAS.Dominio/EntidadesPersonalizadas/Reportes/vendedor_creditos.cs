using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VENTAS.Dominio.Entidades
{
    public class vendedor_creditos
    {
        public string NOMBRES_EMPLEADO { get; set; }
        public string CLIENTE_NOMBRE { get; set; }
        public string CLIENTE_NUMERO_DOCUMENTO { get; set; }
        public string CLIENTE_DIRECCION { get; set; }
        public string UBIGEO { get; set; }
        public string CLIENTE_UBICACION { get; set; }
        public string DEPARTAMENTO { get; set; }
        public string PROVINCIA { get; set; }
        public string DISTRITO { get; set; }
        public string ID_TIPO_COMPROBANTE_NOMBRE { get; set; }
        public string SERIE_COMPROBANTE { get; set; }
        public string NUMERO_COMPROBANTE { get; set; }
        public DateTime? FECHA_VENTA { get; set; }
        public decimal? TOTAL_VENTA { get; set; }
        public int? DIAS_CREDITO { get; set; }
        public DateTime? FECHA_PLAZO_CREDITO { get; set; }
        public int? DIAS_FUERA_CREDITO { get; set; }
        public decimal? TOTAL_PAGADO { get; set; }
        public decimal? TOTAL_PAGO_PENDIENTE { get; set; }
    }
}
