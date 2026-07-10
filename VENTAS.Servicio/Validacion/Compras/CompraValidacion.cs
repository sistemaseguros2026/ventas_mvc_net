using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using System.Transactions;
using VENTAS.Servicio.Interfaces;
using VENTAS.Infraestructura.Helper;
using VENTAS.Dominio.Entidades;
using VENTAS.Dominio.EntidadesTransaccionales;
using VENTAS.Dominio.Enumerados;
using VENTAS.Dominio.Interfaces;

namespace VENTAS.Servicio.Servicios
{
    public class CompraValidacion
    {

        private readonly IIngresoRepository _ingresoRepository;

        public CompraValidacion(IIngresoRepository ingresoRepository)
        {
            _ingresoRepository = ingresoRepository;
        }

        public List<string> Cerrar(ingreso data)
        {
            var response = new List<string>();
            try
            {
                var compra = _ingresoRepository.Dar(data);

                if (compra != null && compra.ESTADO_INGRESO == EstadoIngreso.INGRESADO)
                {
                    response.Add("Ya se ha cerrado la compra.");
                }

            }
            catch (Exception ex)
            {
                ex.WriteLogExeption();
                response.Add("Ocurrió un error al validar los datos");
            }
            return response;
        }
        public List<string> Actualizar(ingreso data)
        {
            var response = new List<string>();
            try
            {
                var compra = _ingresoRepository.Dar(data);
                if (compra.ESTADO_INGRESO == EstadoIngreso.INGRESADO)
                {
                    response.Add("Ya se ha cerrado la compra.");
                }

            }
            catch (Exception ex)
            {
                ex.WriteLogExeption();
                response.Add("Ocurrió un error al validar los datos");
            }
            return response;
        }
        public List<string> Eliminar(ingreso data)
        {
            var response = new List<string>();
            try
            {
                var compra = _ingresoRepository.Dar(data);
                if (compra.ESTADO_INGRESO == EstadoIngreso.INGRESADO)
                {
                    response.Add("Ya se ha cerrado la compra.");
                }

            }
            catch (Exception ex)
            {
                ex.WriteLogExeption();
                response.Add("Ocurrió un error al validar los datos");
            }
            return response;
        }

    }
}

