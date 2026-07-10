
using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
				
	namespace VENTAS.Dominio.Entidades
	{
		
		public class enumerado
		{
			
			public string CODIGO_ENUMERADO {get; set;}
			public string VALOR_ENUMERADO {get; set;}
			public string TEXTO_ENUMERADO {get; set;}
			public string DESCRIPCION {get; set;}
			public int? ORDEN {get; set;}
			public string EQUIVALENCIA {get; set;}
			public DateTime? FECHA_INICIO {get; set;}
			public DateTime? FECHA_FIN {get; set;}
			public int? ESTADO {get; set;}
			
		}
	}
	
