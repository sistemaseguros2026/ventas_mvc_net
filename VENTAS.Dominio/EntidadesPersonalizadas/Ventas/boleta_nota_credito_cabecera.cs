using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using VENTAS.Dominio.Entidades;

namespace VENTAS.Dominio.Entidades
{
    public class boleta_nota_credito_cabecera : nota_credito
    {
        //NOTA CREDITO
        public string ID_TIPO_MOTIVO_SUSTENTO_DESC { get; set; }
        public string ID_TIPO_OPERACION_NOTA_DESC { get; set; }

        //VENTA
        public string SERIE_COMPROBANTE_VENTA { get; set; }
        public string NUMERO_COMPROBANTE_VENTA { get; set; }
        public string FECHA_VENTA { get; set; }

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
        
                     
      
        //IMPUESTOS
        public decimal MONTO_IGV { get; set; }
        public decimal MONTO_EXO { get; set; }
        public decimal MONTO_INA { get; set; }
        public decimal MONTO_GRA { get; set; }

        
        //CODIGO QR
        public string CodigoHash { get; set; }
        public string CodigoBarra { get; set; }
    }
}
