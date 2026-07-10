using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using VENTAS.Dominio.Entidades;

namespace VENTAS.Dominio.Entidades
{
    public class venta_listar : venta
    {
        public string NUMERO_PEDIDO { get; set; }
        public string ID_TIPO_COMPROBANTE_NOMBRE { get; set; }
        public string ESTADO_PEDIDO { get; set; }
        public string ESTADO_PEDIDO_NOMBRE { get; set; }
        public string ESTADO_PAGO_NOMBRE { get; set; }
        public decimal? TOTAL_PAGO_PENDIENTE { get; set; }
        public string CLIENTE_NOMBRE { get; set; }
        public string CLIENTE_NOMBRE_SIMPLE { get; set; }
        public string ID_CLIENTE { get; set; }
        public int? NRO_PAGO { get; set; }
        //public DateTime? FECHA_PAGO { get; set; }
        public decimal? MONTO_PAGO { get; set; }

        public string NRO_RECIBO { get; set; }
        public string ID_TIPO_FORMA_PAGO_NOMBRE { get; set; }
        public string ID_TIPO_VENTA_DESC { get; set; }

        public string ID_PERSONA_CLIENTE { get; set; }
        public string NOMBRES_CLIENTE { get; set; }
        public string APELLIDO_PATERNO_CLIENTE { get; set; }
        public string APELLIDO_MATERNO_CLIENTE { get; set; }
        public string ID_TIPO_PERSONA_CLIENTE { get; set; }
        public string ID_TIPO_DOCUMENTO_CLIENTE { get; set; }
        public string NUMERO_DOCUMENTO_CLIENTE { get; set; }
        public string ID_TIPO_DOCUMENTO_NOMBRE_CLIENTE { get; set; }

        public string NOMBRES_CLIENTE_COMPLETO
        {
            get
            {
                var nombre = "";
                if (!string.IsNullOrEmpty(ID_TIPO_DOCUMENTO_CLIENTE))
                {
                    //RUC
                    if (ID_TIPO_DOCUMENTO_CLIENTE == "6")
                    {
                        nombre = string.Format("{0}", NOMBRES_CLIENTE ?? "");
                    }
                    else
                    {
                        nombre = string.Format("{0} {1} {2}", NOMBRES_CLIENTE ?? "", APELLIDO_PATERNO_CLIENTE ?? "", APELLIDO_MATERNO_CLIENTE ?? "");
                    }
                }
                return nombre;
            }
        }
        public string NUMERO_DOCUMENTO_CLIENTE_COMPLETO
        {
            get
            {
                var nombre = "";
                if (!string.IsNullOrEmpty(ID_TIPO_DOCUMENTO_CLIENTE))
                {
                    nombre = string.Format("{0}:{1}", ID_TIPO_DOCUMENTO_NOMBRE_CLIENTE ?? "", NUMERO_DOCUMENTO_CLIENTE ?? "");
                }
                return nombre;
            }
        }
        public string DIRECCION_CLIENTE { get; set; }
        public bool? CON_NEGOCIO { get; set; }
        public string CON_NEGOCIO_RUC { get; set; }
        public string CON_NEGOCIO_NOMBRE { get; set; }

        public string ID_PERSONA_EMPLEADO { get; set; }
        public string NOMBRES_EMPLEADO { get; set; }
        public string APELLIDO_PATERNO_EMPLEADO { get; set; }
        public string APELLIDO_MATERNO_EMPLEADO { get; set; }
        public string ID_TIPO_PERSONA_EMPLEADO { get; set; }
        public string ID_TIPO_DOCUMENTO_EMPLEADO { get; set; }
        public string NUMERO_DOCUMENTO_EMPLEADO { get; set; }
        public string NOMBRE_ALIAS { get; set; }

        public string NOMBRES_EMPLEADO_COMPLETO
        {
            get
            {
                var nombre = "";
                nombre = string.Format("{0}", NOMBRE_ALIAS ?? (string.Format("{0} {1}", NOMBRES_EMPLEADO, APELLIDO_PATERNO_EMPLEADO)));
                return nombre;
            }
        }
        public bool PEDIDOS_PENDIENTES { get; set; }
        public int? DIAS_FECHA_PAGO { get; set; }
        public DateTime? ULTIMA_FECHA_PAGO { get; set; }
        public int? DIAS_ULTIMA_FECHA_PAGO { get; set; }
        public int? DIAS_MORA { get; set; }
        //public int? DIAS_CREDITO { get; set; }
        public DateTime? FECHA_PLAZO_CREDITO { get; set; }
        public int? DIAS_FUERA_CREDITO { get; set; }
        public string ESTADO_SUNAT_NOMBRE { get; set; }
        public int? DIAS_TRANSCURRIDOS { get; set; }
        public IEnumerable<pedido_detalle_registrar> PedidoDetalle { get; set; }
    }
}
