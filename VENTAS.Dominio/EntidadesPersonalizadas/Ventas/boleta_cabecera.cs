using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using VENTAS.Dominio.Entidades;

namespace VENTAS.Dominio.Entidades
{
    public class boleta_cabecera : venta
    {
        //VENTA
        public string ID_TIPO_COMPROBANTE_SUNAT { get; set; }
        public string UBIGEO_NOMBRE { get; set; }
        public string ID_TIPO_VENTA_DESC { get; set; }
        public int? DIAS_CREDITO { get; set; }
        public DateTime? FECHA_VENCIMIENTO { get; set; }

        //SUCURSAL
        public string RUC { get; set; }
        public string SUCURSAL_NOMBRE { get; set; }
        public string SUCURSAL_DIRECCION { get; set; }
        public string SUCURSAL_TELEFONO { get; set; }
        public string SUCURSAL_UBIGEO { get; set; }


        //CLIENTE
        public string CLIENTE_NOMBRES { get; set; }
        public string CLIENTE_APELLIDO_PATERNO { get; set; }
        public string CLIENTE_APELLIDO_MATERNO { get; set; }
        public string CLIENTE_NUMERO_DOCUMENTO { get; set; }
        public string CLIENTE_ID_TIPO_DOCUMENTO { get; set; }
        public string CLIENTE_ID_TIPO_DOCUMENTO_NOMBRE { get; set; }
        public string CLIENTE_DIRECCION { get; set; }
        public string CLIENTE_TELEFONO { get; set; }
        public string CLIENTE_CELULAR { get; set; }


        //VENDEDOR
        public string EMPLEADO_NOMBRES { get; set; }
        public string EMPLEADO_APELLIDO_PATERNO { get; set; }
        public string EMPLEADO_APELLIDO_MATERNO { get; set; }
        public string NOMBRE_ALIAS { get; set; }


        //IMPUESTOS
        public decimal MONTO_IGV { get; set; }
        public decimal MONTO_EXO { get; set; }
        public decimal MONTO_INA { get; set; }
        public decimal MONTO_GRA { get; set; }

        public string CodigoHash { get; set; }
        public string CodigoBarra { get; set; }
    }
}
