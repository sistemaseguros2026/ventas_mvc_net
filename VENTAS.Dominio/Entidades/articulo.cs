
using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
				
	namespace VENTAS.Dominio.Entidades
	{
		
		public class articulo
		{
			
			public string ID_ARTICULO {get; set;}
			public string ID_CATEGORIA {get; set;}
			public string ID_UNIDAD_MEDIDA {get; set;}
			public string NOMBRE {get; set;}
			public string DESCRIPCION {get; set;}
			public string CODIGO {get; set;}
			public string IMAGEN {get; set;}
			public int? ESTADO {get; set;}
			
		}
	}
	
