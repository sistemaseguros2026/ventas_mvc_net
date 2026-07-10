
using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
				
	namespace VENTAS.Dominio.Entidades
	{
		
		public class credito
		{
			
			public string ID_CREDITO {get; set;}
			public string ID_VENTA {get; set;}
			public DateTime FECHA_PAGO {get; set;}
			public decimal? TOTAL_PAGO {get; set;}
			public int? ESTADO {get; set;}
			
		}
	}
	
