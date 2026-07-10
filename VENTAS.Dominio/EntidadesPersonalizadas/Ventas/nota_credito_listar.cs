using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using VENTAS.Dominio.Entidades;

namespace VENTAS.Dominio.Entidades
{
    public class nota_credito_listar : nota_credito
    {
        
        public string ID_TIPO_OPERACION_NOTA_DESC { get; set; }
        public string ID_TIPO_MOTIVO_SUSTENTO_DESC { get; set; }
        public string ID_TIPO_COMPROBANTE_DESC { get; set; }
        public string SERIE_COMPROBANTE_VENTA { get; set; }
        public string NUMERO_COMPROBANTE_VENTA { get; set; }
        public string ESTADO_PAGO_NOMBRE { get; set; }
        public decimal? TOTAL_PAGO_PENDIENTE { get; set; }
        public string CLIENTE_NOMBRE { get; set; }
        public string CLIENTE_NOMBRE_SIMPLE { get; set; }
        public string ID_CLIENTE { get; set; }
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

        public string ESTADO_SUNAT_NOMBRE { get; set; }

        public IEnumerable<nota_credito_detalle_registrar> Detalle { get; set; }
    }
}
