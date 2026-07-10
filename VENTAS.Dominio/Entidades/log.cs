
using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
				
	namespace VENTAS.Dominio.Entidades
	{
		
		public class log
		{
			
			public string ID_LOG {get; set;}
			public string ID_USUARIO {get; set;}
			public string ACCION {get; set;}
			public string TABLA {get; set;}
			public string DATOS_ACTUAL {get; set;}
			public string DATOS_ANTERIOR {get; set;}
			public int? ESTADO {get; set;}
			
		}
	}
	
