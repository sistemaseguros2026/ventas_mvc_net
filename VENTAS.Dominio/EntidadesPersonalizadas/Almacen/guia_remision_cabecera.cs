using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using VENTAS.Dominio.Entidades;

namespace VENTAS.Dominio.Entidades
{
    public class guia_remision_cabecera : traslado
    {
        public string ID_MOTIVO_TRASLADO_DESC { get; set; }
        public string ID_VENTA_DESC { get; set; }
        //SUCURSAL
        public string RUC { get; set; }
        public string SUCURSAL_NOMBRE { get; set; }
        public string SUCURSAL_DIRECCION { get; set; }
        public string SUCURSAL_TELEFONO { get; set; }
        public string SUCURSAL_UBIGEO { get; set; }


        //PARTIDA
        public string PARTIDA_UBIGEO_DESC { get; set; }

        //LLEGADA
        public string LLEGADA_UBIGEO_DESC { get; set; }


        //CLIENTE DESTINO
        public string ID_CLIENTE_DESTINO { get; set; }
        public string ID_CLIENTE_RUC { get; set; }
    }
}
