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
    public class TrasladoIngresoValidacion
    {

        private readonly ITrasladoRepository _trasladoRepository;
        

        public TrasladoIngresoValidacion(ITrasladoRepository trasladoRepository)
        {
            _trasladoRepository = trasladoRepository;
        }

        public List<string> Update(traslado_registrar data)
        {
            try
            {
                var result = new List<string>();

                //INGRESO
                var ingreso = _trasladoRepository.IngresoDar(data);

                if (ingreso.ID_TRASLADO_ESTADO == TrasladoEstado.RECIBIDO_CONFORME || ingreso.ID_TRASLADO_ESTADO == TrasladoEstado.RECIBIDO_OBSERVADO)
                {
                    result.Add("El ingreso ya se ha recibido");
                    try { throw new Exception($"El ingreso {data.ID_TRASLADO} ya se ha recibido"); } catch (Exception ex) { ex.WriteLogExeption(); }
                }

                //SALIDA
                var salida= _trasladoRepository.SalidaDar(new traslado() {ID_TRASLADO = ingreso.ID_TRASLADO_SALIDA});
                if (salida.ESTADO != Estado.ACTIVO)
                {
                    result.Add("La guía de remisión en la sucursal de origen fue eliminado");
                }


                //DETALLE
                #region DETALLE

                if (!data.Detalle.Any())
                {
                    result.Add("Debe agregar un artículo en el detalle");
                }
                else
                {
                    var articuloSinCantidad = data.Detalle.Any(x => x.CANTIDAD == null);
                    if (articuloSinCantidad)
                    {
                        result.Add("Debe agregar cantidad a todos los artículos");
                    }
                }
                #endregion


                return result;
            }
            catch (Exception ex)
            {
                ex.WriteLogExeption();
                return new List<string> { "Ocurrió un error al validar los datos" };
            }

        }
        public List<string> Delete(traslado_registrar data)
        {
            try
            {
                var result = new List<string>();
                var traslado = _trasladoRepository.IngresoDar(new traslado() { ID_TRASLADO = data.ID_TRASLADO });

                if (traslado.ESTADO != Estado.ACTIVO)
                {
                    result.Add("La guía de remisión ya fue eliminado");
                }

                if (string.IsNullOrEmpty(data.ELIMINAR_SUSTENTO))
                {
                    result.Add("Debe ingresar un motivo de sustento por el cual se está eliminando la guía de remisión");
                }

                return result;
            }
            catch (Exception ex)
            {
                ex.WriteLogExeption();
                return new List<string> { "Ocurrió un error al validar los datos" };
            }

        }
    }
}

