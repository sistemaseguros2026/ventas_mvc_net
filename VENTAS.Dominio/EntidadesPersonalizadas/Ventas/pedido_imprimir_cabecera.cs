using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using VENTAS.Dominio.Entidades;

namespace VENTAS.Dominio.Entidades
{
    public class pedido_imprimir_cabecera : pedido
    {
        //public string CLIENTE_NOMBRE { get; set; }
        public string NOMBRES_CLIENTE { get; set; }
        public string APELLIDO_PATERNO_CLIENTE { get; set; }
        public string APELLIDO_MATERNO_CLIENTE { get; set; }
        public string ID_TIPO_DOCUMENTO_NOMBRE { get; set; }
        public string NUMERO_DOCUMENTO { get; set; }
        public string DIRECCION { get; set; }
        
        public string ID_TIPO_DOCUMENTO_CLIENTE { get; set; }
        public string ID_TIPO_DOCUMENTO_CLIENTE_NOMBRE { get; set; }
        public string NUMERO_DOCUMENTO_CLIENTE { get; set; }
        public string NOMBRE_ALIAS { get; set; }

        public decimal MONTO_IGV { get; set; }
        public decimal MONTO_EXO { get; set; }
        public decimal MONTO_INA { get; set; }
        public decimal MONTO_GRA { get; set; }

        public string ID_TIPO_VENTA_DESC { get; set; }
        public DateTime? FECHA_VENCIMIENTO { get; set; }

        //SUCURSAL
        public string RUC { get; set; }
        public string SUCURSAL_NOMBRE { get; set; }
        public string SUCURSAL_DIRECCION { get; set; }
        public string SUCURSAL_TELEFONO { get; set; }
        public string SUCURSAL_UBIGEO { get; set; }
    }
}
