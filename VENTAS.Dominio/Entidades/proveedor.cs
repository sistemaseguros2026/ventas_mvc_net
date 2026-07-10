
using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
				
	namespace VENTAS.Dominio.Entidades
	{
		
		public class proveedor
		{
			
			public string ID_PROVEEDOR {get; set;}
			public string NOMBRE {get; set;}
			public string ID_TIPO_DOCUMENTO {get; set;}
			public string NUMERO_DOCUMENTO {get; set;}
			public string ID_REPRESENTANTE {get; set;}
			public string DIRECCION {get; set;}
			public string TELEFONO {get; set;}
			public string EMAIL {get; set;}
			public int? ESTADO {get; set;}
			
		}
	}
	
