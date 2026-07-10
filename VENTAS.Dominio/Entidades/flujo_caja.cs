
using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
				
	namespace VENTAS.Dominio.Entidades
	{
		
		public class flujo_caja
		{
			
			public string ID_FLUJO_CAJA {get; set;}
			public string ID_SUCURSAL {get; set;}
			public string ID_TIPO_OPERACION {get; set;}
			public string ID_OPERACION {get; set;}
			public DateTime? FECHA_CAJA {get; set;}
			public string DESCRIPCION {get; set;}
			public decimal? MONTO_ENTRADA {get; set;}
			public decimal? MONTO_SALIDA {get; set;}
			public string USUARIO_REGISTRO {get; set;}
			public int? ESTADO {get; set;}
		    public int? NRO_PAGO { get; set; }

    }
	}
	
