
using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
				
	namespace VENTAS.Dominio.Entidades
	{
		
		public class ingreso_salida_pedido_detalle
		{
			
			public string INGRESO_SALIDA_PEDIDO_DETALLE {get; set;}
			public string ID_INGRESO_DETALLE {get; set;}
			public string ID_PEDIDO_DETALLE {get; set;}
			public int? CANTIDAD {get; set;}
			public decimal? PRECIO_VENTA {get; set;}
			public DateTime? FECHA_OPERACION {get; set;}
			public int? ESTADO {get; set;}
			
		}
	}
	
