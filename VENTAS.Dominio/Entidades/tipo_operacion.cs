
using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
				
	namespace VENTAS.Dominio.Entidades
	{
		
		public class tipo_operacion
		{
			
			public string ID_TIPO_OPERACION {get; set;}
			public string ID_TIPO_FLUJO {get; set;}
			public string NOMBRE {get; set;}
			public string DESCRIPCION {get; set;}
			public DateTime FECHA_REGISTRO {get; set;}
			public int? ESTADO {get; set;}
			
		}
	}
	
