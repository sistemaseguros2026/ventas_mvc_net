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
    public class TrasladoSalidaValidacion
    {

        private readonly ITrasladoRepository _trasladoRepository;
        private readonly IVentaRepository _ventaRepository;
        public TrasladoSalidaValidacion(ITrasladoRepository trasladoRepository,
            IVentaRepository ventaRepository)
        {
            _trasladoRepository = trasladoRepository;
            _ventaRepository = ventaRepository;
        }

        public List<string> Insert(traslado_registrar data)
        {
            try
            {
                var result = new List<string>();
                //GENERAL
                #region GENERAL

                if (data.NUMERO_COMPROBANTE.Length != 6)
                {
                    result.Add("El número de guía debe tener 06 dígitos");
                }

                //0.
                var salidaValidaNumeroGuia = _trasladoRepository.SalidaValidaNumeroGuia(new traslado()
                {
                    ID_SUCURSAL = data.ID_SUCURSAL,
                    SERIE_COMPROBANTE = data.SERIE_COMPROBANTE,
                    NUMERO_COMPROBANTE = data.NUMERO_COMPROBANTE,
                });
                if (!salidaValidaNumeroGuia)
                {
                    result.Add("El número de comprobante de guía ya se encuentra en uso");
                }
                //ID_CLIENTE

                if (data.FECHA_EMISION == null)
                {
                    result.Add("No se ha ingresado la fecha de emisión");
                }

                //ID_CLIENTE
                if (string.IsNullOrEmpty(data.ID_CLIENTE))
                {
                    result.Add("No se ha identificado al cliente. vuelva a seleccionar");
                }
                //LLEGADA_DIRECCION
                if (string.IsNullOrEmpty(data.LLEGADA_DIRECCION))
                {
                    result.Add("No se ha ingresado la dirección de destino");
                }

                if (data.ID_TRASLADO_ESTADO == TrasladoEstado.EN_RUTA)
                {
                    if (data.FECHA_TRASLADO == null)
                    {
                        result.Add("No se ha ingresado la fecha de traslado");
                    }

                    var traslado = _trasladoRepository.SalidaDar(new traslado() { ID_TRASLADO = data.ID_INSERT });
                    if (traslado != null && traslado.ID_TRASLADO_ESTADO != TrasladoEstado.EMITIDO)
                    {
                        result.Add("Ya se ha registrado la salida");
                    }
                }
                #endregion

                //VENTA
                #region VENTA
                if (data.ID_MOTIVO_TRASLADO == MotivoTraslado.VENTA)
                {

                    //1.
                    var venta = _ventaRepository.Dar(new venta() { ID_VENTA = data.ID_VENTA });
                    if (venta == null)
                    {
                        result.Add("No se pudo encontrar el identificador de la venta");
                    }

                    //2
                    var salidaValidaNumeroVenta = _trasladoRepository.SalidaValidaNumeroVenta(new traslado()
                    {
                        ID_SUCURSAL = data.ID_SUCURSAL,
                        SERIE_COMPROBANTE = data.SERIE_COMPROBANTE_VENTA,
                        NUMERO_COMPROBANTE = data.NUMERO_COMPROBANTE_VENTA,
                    });
                    if (!salidaValidaNumeroVenta)
                    {
                        result.Add("El número de comprobante de venta no se encuentra disponible");
                    }
                }
                #endregion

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
        public List<string> Update(traslado_registrar data)
        {
            try
            {
                var result = new List<string>();
                #region GENERAL
                //0.
                var salidaValidaNumeroGuia = _trasladoRepository.SalidaValidaNumeroGuia(new traslado()
                {
                    ID_SUCURSAL = data.ID_SUCURSAL,
                    SERIE_COMPROBANTE = data.SERIE_COMPROBANTE,
                    NUMERO_COMPROBANTE = data.NUMERO_COMPROBANTE,
                    ID_TRASLADO = data.ID_TRASLADO
                });
                if (!salidaValidaNumeroGuia)
                {
                    result.Add("El número de comprobante de guía ya se encuentra en uso");
                }
                //ID_CLIENTE

                if (data.FECHA_EMISION == null)
                {
                    result.Add("No se ha ingresado la fecha de emisión");
                }

                //ID_CLIENTE
                if (string.IsNullOrEmpty(data.ID_CLIENTE))
                {
                    result.Add("No se ha identificado al cliente. vuelva a seleccionar");
                }
                //LLEGADA_DIRECCION
                if (string.IsNullOrEmpty(data.LLEGADA_DIRECCION))
                {
                    result.Add("No se ha ingresado la dirección de destino");
                }

                if (data.ID_TRASLADO_ESTADO == TrasladoEstado.EN_RUTA)
                {
                    if (data.FECHA_TRASLADO == null)
                    {
                        result.Add("No se ha ingresado la fecha de traslado");
                    }

                    var traslado = _trasladoRepository.SalidaDar(new traslado() { ID_TRASLADO = data.ID_INSERT });
                    if (traslado != null && traslado.ID_TRASLADO_ESTADO != TrasladoEstado.EMITIDO)
                    {
                        result.Add("Ya se ha registrado la salida");
                    }
                }
                #endregion

                //VENTA
                #region VENTA
                if (data.ID_MOTIVO_TRASLADO == MotivoTraslado.VENTA)
                {

                    //1.
                    var venta = _ventaRepository.Dar(new venta() { ID_VENTA = data.ID_VENTA });
                    if (venta == null)
                    {
                        result.Add("No se pudo encontrar el identificador de la venta");
                    }

                    //2
                    var salidaValidaNumeroVenta = _trasladoRepository.SalidaValidaNumeroVenta(new traslado()
                    {
                        ID_SUCURSAL = data.ID_SUCURSAL,
                        SERIE_COMPROBANTE = data.SERIE_COMPROBANTE_VENTA,
                        NUMERO_COMPROBANTE = data.NUMERO_COMPROBANTE_VENTA,
                        ID_TRASLADO = data.ID_TRASLADO
                    });
                    if (!salidaValidaNumeroVenta)
                    {
                        result.Add("El número de comprobante de venta no se encuentra disponible");
                    }
                }
                #endregion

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
                var traslado = _trasladoRepository.SalidaDar(new traslado() { ID_TRASLADO = data.ID_TRASLADO });

                if (traslado.ESTADO != Estado.ACTIVO)
                {
                    result.Add("La guía de remisión ya fue eliminado");
                }

                if (traslado.ID_TRASLADO_ESTADO != TrasladoEstado.EMITIDO &&
                    string.IsNullOrEmpty(data.ELIMINAR_SUSTENTO))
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

