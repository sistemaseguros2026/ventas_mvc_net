using System;
using System.Collections.Generic;
using System.Transactions;
using VENTAS.Servicio.Interfaces;
using VENTAS.Infraestructura.Helper;
using VENTAS.Dominio.Entidades;
using VENTAS.Dominio.EntidadesTransaccionales;
using VENTAS.Dominio.Interfaces;

namespace VENTAS.Servicio.Servicios
{
    public class CreditoService : ICreditoService
    {

        private IVentaRepository _ventaRepository;
        private IFlujo_cajaRepository _flujoCajaRepository;
        private IVenta_forma_pagoRepository _ventaFormaPagoRepository;
        private ICreditoRepository _creditoRepository;
        public CreditoService(ICreditoRepository creditoRepository,
            IVentaRepository ventaRepository,
            IFlujo_cajaRepository flujoCajaRepository,
            IVenta_forma_pagoRepository ventaFormaPagoRepository)
        {
            _creditoRepository = creditoRepository;
            _ventaRepository = ventaRepository;
            _flujoCajaRepository = flujoCajaRepository;
            _ventaFormaPagoRepository = ventaFormaPagoRepository;

        }
        public TransactionResponse CreditoPagar(TransactionEntityRequest<venta_registrar> entidad)
        {
            var response = new TransactionEntityResponse<venta_registrar>();
            try
            {
                using (var transaction = new TransactionScope())
                {
                    //3. INSERTA VENTA
                    #region VENTA

                    //entidad.Data.ESTADO_PAGO = entidad.Data.TOTAL_PAGADO < entidad.Data.TOTAL_VENTA ? Dominio.Enumerados.EstadoPago.POR_CANCELAR : Dominio.Enumerados.EstadoPago.CANCELADO;
                    if (Math.Round(entidad.Data.TOTAL_PAGADO.Value, 2) >= Math.Round(entidad.Data.TOTAL_VENTA.Value, 2))
                    {
                        entidad.Data.ESTADO_PAGO = Dominio.Enumerados.EstadoPago.CANCELADO;
                        
                    }
                    else
                    {
                        entidad.Data.ESTADO_PAGO = Dominio.Enumerados.EstadoPago.POR_CANCELAR;
                        entidad.Data.FECHA_PAGO = null;

                    }
                    entidad.Data.USUARIO_CREACION = entidad.UsuarioId;
                    response.StateResult = _ventaRepository.ActualizarMontoPagado(entidad.Data);

                    #endregion

                    //3. INSERTA VENTA FORMA DE PAGO
                    #region FORMA PAGO
                    if (response.StateResult)
                    {
                        foreach (var item in entidad.Data.FormasPago)
                        {
                            item.ID_VENTA = entidad.Data.ID_VENTA;
                            //item.FECHA = DateTime.Now; //AHORA GUARDA LA FECHA DE PAGO
                            item.USUARIO_CREACION = entidad.UsuarioId;
                            item.NRO_PAGO = _ventaFormaPagoRepository.Insertar(item);
                            response.StateResult = item.NRO_PAGO > 0;
                            if (!response.StateResult)
                            {
                                break;
                            }
                            else
                            {
                                //7.INSERTAR FLUJO CAJA
                                #region REGISTRAR MOVIMIENTO CAJA
                                if (response.StateResult)
                                {
                                    var flujoCaja = new flujo_caja();
                                    flujoCaja.ID_FLUJO_CAJA = DateTime.Now.ToString("yyMMddHHmmssfff");
                                    flujoCaja.ID_SUCURSAL = entidad.Data.ID_SUCURSAL;
                                    flujoCaja.ID_TIPO_OPERACION = TipoOperacion.PAGO_VENTA_CREDITO;
                                    flujoCaja.ID_OPERACION = entidad.Data.ID_VENTA;
                                    flujoCaja.NRO_PAGO = item.NRO_PAGO;
                                    flujoCaja.FECHA_CAJA = item.FECHA;//AHORA GUARDA LA FECHA DE TRANSACCION
                                    flujoCaja.DESCRIPCION = "Amortización de Venta a Credito - N° " + entidad.Data.SERIE_COMPROBANTE + "-" + entidad.Data.NUMERO_COMPROBANTE;
                                    flujoCaja.MONTO_ENTRADA = entidad.Data.TOTAL_PAGADO;//entidad.Data.TOTAL_PAGADO - entidad.Data.DEVOLUCION;
                                    flujoCaja.MONTO_SALIDA = 0;
                                    flujoCaja.USUARIO_REGISTRO = entidad.UsuarioId;

                                    response.StateResult = _flujoCajaRepository.Insertar(flujoCaja);
                                    entidad.Data.ID_FLUJO_CAJA = flujoCaja.ID_FLUJO_CAJA;
                                }
                                #endregion
                            }


                        }
                    }
                    #endregion

                    

                    if (response.StateResult)
                    {
                        transaction.Complete();
                        response.Data = new venta_registrar();
                        response.Data = entidad.Data;

                    }




                }


            }
            catch (Exception ex)
            {
                response.SetError();
                ex.WriteLogExeption();
            }
            return response;
        }

        public TransactionResponse CreditoPagoActualizar(TransactionEntityRequest<venta_registrar> entidad)
        {
            var response = new TransactionEntityResponse<venta_registrar>();
            try
            {
                using (var transaction = new TransactionScope())
                {
                    //3. ACTUALIZA MONTO VENTA
                    #region VENTA

                    if (Math.Round(entidad.Data.TOTAL_PAGADO.Value, 2) >= Math.Round(entidad.Data.TOTAL_VENTA.Value, 2))
                    {
                        entidad.Data.ESTADO_PAGO = Dominio.Enumerados.EstadoPago.CANCELADO;

                    }
                    else
                    {
                        entidad.Data.ESTADO_PAGO = Dominio.Enumerados.EstadoPago.POR_CANCELAR;
                        entidad.Data.FECHA_PAGO = null;

                    }

                    entidad.Data.USUARIO_CREACION = entidad.UsuarioId;
                    response.StateResult = _ventaRepository.ActualizarMontoPagado(entidad.Data);

                    #endregion

                    //3. ACTUALIZAR VENTA FORMA DE PAGO
                    #region FORMA PAGO
                    if (response.StateResult)
                    {
                        foreach (var item in entidad.Data.FormasPago)
                        {
                            item.ID_VENTA = entidad.Data.ID_VENTA;
                            item.USUARIO_CREACION = entidad.UsuarioId;
                            response.StateResult = _ventaFormaPagoRepository.Actualizar(item);
                            
                            if (!response.StateResult)
                            {
                                break;
                            }
                            else
                            {
                                //7.ACTUALIZAR FLUJO CAJA
                                #region ACTUALIZAR MOVIMIENTO CAJA
                                if (response.StateResult)
                                {
                                    var flujoCaja = new flujo_caja();
                                    flujoCaja.ID_FLUJO_CAJA = item.ID_FLUJO_CAJA;
                                    flujoCaja.ID_SUCURSAL = entidad.Data.ID_SUCURSAL;
                                    flujoCaja.ID_TIPO_OPERACION = TipoOperacion.PAGO_VENTA_CREDITO;
                                    flujoCaja.ID_OPERACION = entidad.Data.ID_VENTA;
                                    flujoCaja.NRO_PAGO = item.NRO_PAGO;
                                    flujoCaja.FECHA_CAJA = item.FECHA;//AHORA GUARDA LA FECHA DE TRANSACCION
                                    flujoCaja.DESCRIPCION = "Pago de Venta a Credito - N° " + entidad.Data.SERIE_COMPROBANTE + "-" + entidad.Data.NUMERO_COMPROBANTE;
                                    flujoCaja.MONTO_ENTRADA = entidad.Data.TOTAL_PAGADO;
                                    flujoCaja.MONTO_SALIDA = 0;
                                    flujoCaja.USUARIO_REGISTRO = entidad.UsuarioId;

                                    response.StateResult = _flujoCajaRepository.Actualizar(flujoCaja);
                                    
                                }
                                #endregion
                            }


                        }
                    }
                    #endregion



                    if (response.StateResult)
                    {
                        transaction.Complete();
                        response.Data = new venta_registrar();
                        response.Data = entidad.Data;

                    }




                }


            }
            catch (Exception ex)
            {
                response.SetError();
                ex.WriteLogExeption();
            }
            return response;
        }

        public TransactionResponse CreditoPagoEliminar(TransactionEntityRequest<venta_registrar> entidad)
        {
            var response = new TransactionEntityResponse<venta_registrar>();
            try
            {
                using (var transaction = new TransactionScope())
                {
                    //3. ACTUALIZA MONTO VENTA
                    #region VENTA

                    if (entidad.Data.TOTAL_PAGADO < entidad.Data.TOTAL_VENTA)
                    {
                        entidad.Data.ESTADO_PAGO = Dominio.Enumerados.EstadoPago.POR_CANCELAR;
                        //entidad.Data.FECHA_PAGO = null;
                    }
                    else
                    {
                        entidad.Data.ESTADO_PAGO = Dominio.Enumerados.EstadoPago.CANCELADO;
                        //entidad.Data.FECHA_PAGO = entidad.Data.FECHA_VENTA;
                    }

                    entidad.Data.USUARIO_CREACION = entidad.UsuarioId;
                    response.StateResult = _ventaRepository.EliminarMontoPagado(entidad.Data);

                    #endregion

                    //3. ELIMINAR VENTA FORMA DE PAGO
                    #region FORMA PAGO
                    if (response.StateResult)
                    {
                        foreach (var item in entidad.Data.FormasPago)
                        {
                            item.ID_VENTA = entidad.Data.ID_VENTA;
                            item.USUARIO_CREACION = entidad.UsuarioId;
                            response.StateResult = _ventaFormaPagoRepository.Eliminar(item);

                            if (!response.StateResult)
                            {
                                break;
                            }
                            else
                            {
                                //7.ELIMINAR FLUJO CAJA
                                #region ELIMINAR MOVIMIENTO CAJA
                                if (response.StateResult)
                                {
                                    var flujoCaja = new flujo_caja();
                                    flujoCaja.ID_FLUJO_CAJA = item.ID_FLUJO_CAJA;
                                    flujoCaja.USUARIO_REGISTRO = entidad.UsuarioId;

                                    response.StateResult = _flujoCajaRepository.Eliminar(flujoCaja);

                                }
                                #endregion
                            }


                        }
                    }
                    #endregion



                    if (response.StateResult)
                    {
                        transaction.Complete();
                        response.Data = new venta_registrar();
                        response.Data = entidad.Data;

                    }




                }


            }
            catch (Exception ex)
            {
                response.SetError();
                ex.WriteLogExeption();
            }
            return response;
        }

        public ResultEntityResponse<IEnumerable<venta_forma_pago>> ListarPagos(venta entidad)
        {
            var response = new ResultEntityResponse<IEnumerable<venta_forma_pago>>();
            try
            {
                response = _creditoRepository.ListarPagos(entidad);
            }
            catch (Exception ex)
            {
                response.SetError();
                ex.WriteLogExeption();
            }
            return response;
        }
        public ResultEntityResponse<IEnumerable<venta_listar>> CreditoListar(venta_listar entidad)
        {
            var response = new ResultEntityResponse<IEnumerable<venta_listar>>();
            try
            {
                response = _creditoRepository.Listar(entidad);
            }
            catch (Exception ex)
            {
                response.SetError();
                ex.WriteLogExeption();
            }
            return response;
        }

        public PaginadoResponse<venta_listar> CreditoListarPaginado(PaginadoRequest<venta_listar> entidad)
        {
            var response = new PaginadoResponse<venta_listar>();
            try
            {
                response = _creditoRepository.ListarPaginado(entidad);
            }
            catch (Exception ex)
            {
                response.SetError();
                ex.WriteLogExeption();
            }
            return response;
        }

        public ResultEntityResponse<IEnumerable<venta_listar>> ListarCreditosPorCobrar(venta_listar entidad)
        {
            var response = new ResultEntityResponse<IEnumerable<venta_listar>>();
            try
            {
                response = _creditoRepository.ListarCreditosPorCobrar(entidad);
            }
            catch (Exception ex)
            {
                response.SetError();
                ex.WriteLogExeption();
            }
            return response;
        }
        public ResultEntityResponse<IEnumerable<venta_listar>> ListarCreditosPorCobrarDetalle(venta_listar entidad)
        {
            var response = new ResultEntityResponse<IEnumerable<venta_listar>>();
            try
            {
                response = _creditoRepository.ListarCreditosPorCobrarDetalle(entidad);
            }
            catch (Exception ex)
            {
                response.SetError();
                ex.WriteLogExeption();
            }
            return response;
        }

    }
}

