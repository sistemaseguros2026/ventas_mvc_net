
using System;
using System.Collections.Generic;
using System.Runtime.Serialization;

namespace VENTAS.Dominio.Entidades
{

    public class pedido
    {
        public string ID_PEDIDO { get; set; }
        public string ID_CLIENTE { get; set; }
        public string ID_SUCURSAL { get; set; }
        public string ID_TIPO_PEDIDO { get; set; }
        public string ID_EMPLEADO_SUCURSAL { get; set; }
        public string NUMERO_PEDIDO { get; set; }
        public DateTime? FECHA_PEDIDO { get; set; }
        public int ESTADO_PEDIDO { get; set; }
        public string CLIENTE_NOMBRE { get; set; }
        public string CLIENTE_NOMBRE_SIMPLE { get; set; }
        public int? ESTADO { get; set; }
        public string USUARIO_CREACION { get; set; }
        public decimal PRECIO_VENTA { get; set; }
        public decimal IMPUESTO { get; set; }
        public string UBIGEO { get; set; }
        public string ID_TIPO_VENTA { get; set; }
        public string ID_TIPO_COMPROBANTE_VENTA { get; set; }
        public int? ID_CLIENTE_DOMICILIO { get; set; }
        public int? DIAS_CREDITO { get; set; }
        
    }
}

