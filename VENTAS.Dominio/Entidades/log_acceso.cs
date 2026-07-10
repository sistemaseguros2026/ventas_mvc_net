
using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
				
	namespace VENTAS.Dominio.Entidades
	{
		
		public class log_acceso
		{
			
			public string ID_LOG_ACCESO {get; set;}
			public string ID_USUARIO {get; set;}
			public string RUTA {get; set;}
			public DateTime? FECHA_INGRESO {get; set;}
			public DateTime? FECHA_SALIDA {get; set;}
			public int? ESTADO {get; set;}
			
		}
	}
	
