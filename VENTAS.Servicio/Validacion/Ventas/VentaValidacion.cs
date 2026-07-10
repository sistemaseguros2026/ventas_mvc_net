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
    public class VentaValidacion
    {

        private IPedidoRepository _pedidoRepository;
        private IPersonaRepository _personaRepository;

        public VentaValidacion(IPedidoRepository pedidoRepository,
            IPersonaRepository personaRepository)
        {
            _pedidoRepository = pedidoRepository;
            _personaRepository = personaRepository;

        }

        public List<string> VentaElectronicaValidaInsertar(venta_registrar data)
        {
            var response = new List<string>();
            try
            {
                var persona = _personaRepository.Dar(new persona() { ID_PERSONA = data.Pedido.ID_CLIENTE });
                if (persona != null && persona.ID_TIPO_CLIENTE == TipoCliente.MOROSO)
                {
                    response.Add("No está permitido realizar ventas a este cliente.");
                }
                else
                {
                    //SI ES VENTA AL CONTADO
                    if (data.ID_TIPO_VENTA == TipoVenta.CONTADO)
                    {
                        if (data.TOTAL_PAGADO < data.TOTAL_VENTA)
                        {
                            response.Add("El Importe debe ser mayor o igual a Total a Pagar.");
                        }
                    }
                    else if (data.ID_TIPO_VENTA == TipoVenta.CREDITO)
                    {
                        #region VENTA CREDITO
                        if (string.IsNullOrEmpty(data.Pedido.ID_CLIENTE))
                        {
                            response.Add("No se ha asignado un cliente.");
                        }
                        else
                        {
                            //var persona = _personaRepository.Dar(new persona() { ID_PERSONA = data.Pedido.ID_CLIENTE });
                            #region VALIDA CON RENIEC
                            if (persona != null && persona.ID_TIPO_DOCUMENTO == TipoDocumento.DNI)
                            {
                                var personaReniec = _personaRepository.PersonarReniec(new persona() { NUMERO_DOCUMENTO = persona.NUMERO_DOCUMENTO });

                                if (personaReniec != null)
                                {
                                    if (persona.VALIDADO_RENIEC != null && !persona.VALIDADO_RENIEC.Value)
                                    {
                                        persona.NOMBRES = personaReniec.NOMBRES;
                                        persona.APELLIDO_PATERNO = personaReniec.APELLIDO_PATERNO;
                                        persona.APELLIDO_MATERNO = personaReniec.APELLIDO_MATERNO;
                                        persona.SEXO = personaReniec.SEXO;
                                        persona.FECHA_NACIMIENTO = personaReniec.FECHA_NACIMIENTO;
                                        persona.PERSONA_FALLECIDA = personaReniec.PERSONA_FALLECIDA;
                                        persona.VALIDADO_RENIEC = true;

                                        _personaRepository.Actualizar(new TransactionEntityRequest<persona>
                                        {
                                            Data = persona,
                                            Usuario = data.USUARIO_CREACION
                                        });
                                    }
                                }
                                //else
                                //{
                                //    response.Add("El número de DNI no es válido.");
                                //}

                            }
                            #endregion

                            //var persona = _personaRepository.Dar(new persona() { ID_PERSONA = data.ID_CLIENTE });
                            if (persona != null && persona.ID_TIPO_DOCUMENTO == TipoDocumento.DNI)
                            {
                                if (persona.PERSONA_FALLECIDA != null && (bool)persona.PERSONA_FALLECIDA)
                                {
                                    response.Add("El número de DNI pertenece a una persona fallecida.");
                                }


                                if (persona.FECHA_NACIMIENTO != null && persona.FECHA_NACIMIENTO.Value.AddYears(18) > DateTime.Now)
                                {
                                    response.Add("El número de DNI corresponde a un menor de edad.");
                                }
                            }

                            if (string.IsNullOrEmpty(persona.TELEFONO) && string.IsNullOrEmpty(persona.CELULAR))
                                response.Add("Debe agregar al cliente el número de Teléfono Fijo o Celular para ventas a CRÉDITO.");

                            //VALIDAR CREDITOS PENDIENTES
                            if (persona.ID_TIPO_CLIENTE == TipoCliente.NORMAL)//if (!persona.CLIENTE_PREMIUM.Value)
                            {
                                var creditos = _pedidoRepository.ListarCreditoPendienteCliente(new pedido() { ID_CLIENTE = data.Pedido.ID_CLIENTE }).ToList();

                                if (creditos.Any())
                                {
                                    if (creditos.Count() >= VentaCreditoValid.NRO_CREDITOS_VENCIDOS)
                                    {
                                        response.Add($"El Cliente ya cuenta con {creditos.Count()} créditos pendientes");
                                    }

                                    //if (creditos.Max(x => x.DIAS_ULTIMA_FECHA_PAGO).Value > VentaCreditoValid.DIAS_CREDITO_VENCIDO)
                                    //{
                                    //    response.Add($"El Cliente cuenta con un crédito con más de {VentaCreditoValid.DIAS_CREDITO_VENCIDO} de su última fecha de pago");
                                    //}
                                    var creditosEnMora = creditos.Where(x => x.DIAS_MORA > 0).ToList();
                                    if (creditosEnMora.Any())
                                    {
                                        var msgMora = "<b>Existen créditos que superan los días de plazo:</b><br>";
                                        creditosEnMora.ForEach(x =>
                                        {
                                            msgMora += $"{x.SERIE_COMPROBANTE}-{x.NUMERO_COMPROBANTE} con más de {x.DIAS_MORA} <br>";
                                        });

                                        response.Add(msgMora);
                                    }
                                }
                            }



                        }
                        #endregion
                    }

                    //VERIFICAR TIPO DE VENTA CON FACTURA ELECTRONICA
                    if (data.ID_TIPO_COMPROBANTE_VENTA == TipoComprobanteVenta.FACTURA_ELECTRONICA)
                    {
                        if (string.IsNullOrEmpty(data.Pedido.ID_CLIENTE))
                        {
                            response.Add("No se ha asignado un cliente.");
                        }
                        else
                        {
                            //var persona = _personaRepository.Dar(new persona() { ID_PERSONA = data.Pedido.ID_CLIENTE });

                            if (persona.ID_TIPO_DOCUMENTO != TipoDocumento.RUC)
                                response.Add("El tipo de documento del cliente no es RUC.");

                            //if (!Regex.IsMatch(persona.NUMERO_DOCUMENTO, RegexEnum.RUC))
                            //    response.Add($"El número de RUC {persona.NUMERO_DOCUMENTO} no tiene el formato correcto.");
                        }

                    }//BOLETA ELECTRONICA
                    else if (data.ID_TIPO_COMPROBANTE_VENTA == TipoComprobanteVenta.BOLETA_ELECTRONICA)
                    {
                        if (data.TOTAL_VENTA > MontoClienteObligado.BOLETA && string.IsNullOrEmpty(data.Pedido.ID_CLIENTE))
                        {
                            response.Add("Por favor ingrese el cliente.");
                        }

                        if (persona.ID_TIPO_DOCUMENTO == TipoDocumento.RUC)
                            response.Add("El tipo de documento del cliente debe ser diferente de RUC.");
                    }



                    //VERIFICA SI ALGUNO DE LOS ARTICULOS NO TIENE PRECIO VENTA
                    var precios = data.PedidoDetalle.Where(x => x.PRECIO_VENTA == null || x.PRECIO_VENTA <= 0).ToList();
                    precios.ForEach(x =>
                    {
                        response.Add($"El articulo {x.CODIGO} - {x.NOMBRE} </ br > no tiene precio de venta");
                    });


                    //VERIFICA SI TIENE VENTA
                    if (!string.IsNullOrEmpty(data.Pedido.ID_PEDIDO))
                    {
                        //VERIFICA SI TIENE VENTA
                        var pedido = _pedidoRepository.Dar(data.Pedido);
                        if (!string.IsNullOrEmpty(pedido.ID_VENTA))
                        {
                            response.Add($"Ya se ha generado la venta  {pedido.SERIE_COMPROBANTE}-{pedido.NUMERO_COMPROBANTE} del pedido. Verificar en la bandeja de pedidos");
                        }
                    }
                }


            }
            catch (Exception ex)
            {
                ex.WriteLogExeption();
                response.Add("Ocurrió un error al validar el pedido");
            }
            return response;
        }
        public List<string> VentaManualValidaInsertar(venta_registrar data)
        {
            var response = new List<string>();
            try
            {
                //SI ES VENTA AL CONTADO
                if (data.ID_TIPO_VENTA == TipoVenta.CONTADO)
                {
                    if (data.TOTAL_PAGADO < data.TOTAL_VENTA)
                    {
                        response.Add("El Importe debe ser mayor o igual a Total a Pagar.");
                    }
                }
                else if (data.ID_TIPO_VENTA == TipoVenta.CREDITO)
                {
                    if (string.IsNullOrEmpty(data.Pedido.ID_CLIENTE))
                    {
                        response.Add("No se ha asignado un cliente.");
                    }
                    else
                    {
                        var persona = _personaRepository.Dar(new persona() { ID_PERSONA = data.Pedido.ID_CLIENTE });

                        if (string.IsNullOrEmpty(persona.TELEFONO) && string.IsNullOrEmpty(persona.CELULAR))
                            response.Add("Debe agregar al cliente el número de Teléfono Fijo o Celular para ventas a CRÉDITO.");

                        //VALIDAR CREDITOS PENDIENTES
                        var creditos = _pedidoRepository.ListarCreditoPendienteCliente(new pedido() { ID_CLIENTE = data.Pedido.ID_CLIENTE }).ToList();

                        if (creditos.Any())
                        {
                            if (creditos.Count() >= VentaCreditoValid.NRO_CREDITOS_VENCIDOS)
                            {
                                response.Add($"El Cliente ya cuenta con {creditos.Count()} créditos pendientes");
                            }

                            //if (creditos.Max(x => x.DIAS_ULTIMA_FECHA_PAGO).Value > VentaCreditoValid.DIAS_CREDITO_VENCIDO)
                            //{
                            //    response.Add($"El Cliente cuenta con un crédito con más de {VentaCreditoValid.DIAS_CREDITO_VENCIDO} de su última fecha de pago");
                            //}
                            var creditosEnMora = creditos.Where(x => x.DIAS_MORA > 0).ToList();
                            if (creditosEnMora.Any())
                            {
                                var msgMora = "<b>Existen créditos que superan los días de plazo:</b><br>";
                                creditosEnMora.ForEach(x =>
                                {
                                    msgMora += $"{x.SERIE_COMPROBANTE}-{x.NUMERO_COMPROBANTE} con más de {x.DIAS_MORA} <br>";
                                });

                                response.Add(msgMora);
                            }
                        }


                    }
                }

                //VERIFICAR TIPO DE VENTA CON FACTURA ELECTRONICA
                if (data.ID_TIPO_COMPROBANTE_VENTA == TipoComprobanteVenta.FACTURA)
                {
                    if (string.IsNullOrEmpty(data.Pedido.ID_CLIENTE))
                    {
                        response.Add("No se ha asignado un cliente.");
                    }
                    else
                    {
                        var persona = _personaRepository.Dar(new persona() { ID_PERSONA = data.Pedido.ID_CLIENTE });

                        if (persona.ID_TIPO_DOCUMENTO != TipoDocumento.RUC)
                            response.Add("El tipo de documento del cliente no es RUC.");

                        //if (!Regex.IsMatch(persona.NUMERO_DOCUMENTO, RegexEnum.RUC))
                        //    response.Add($"El número de RUC {persona.NUMERO_DOCUMENTO} no tiene el formato correcto.");
                    }

                }//BOLETA ELECTRONICA
                else if (data.ID_TIPO_COMPROBANTE_VENTA == TipoComprobanteVenta.BOLETA)
                {
                    if (data.TOTAL_VENTA > MontoClienteObligado.BOLETA && string.IsNullOrEmpty(data.Pedido.ID_CLIENTE))
                    {
                        response.Add("Por favor ingrese el cliente.");
                    }
                }



                //VERIFICA SI ALGUNO DE LOS ARTICULOS NO TIENE PRECIO VENTA
                var precios = data.PedidoDetalle.Where(x => x.PRECIO_VENTA == null || x.PRECIO_VENTA <= 0).ToList();
                precios.ForEach(x =>
                {
                    response.Add($"El articulo {x.CODIGO} - {x.NOMBRE} </ br > no tiene precio de venta");
                });


                //VERIFICA SI TIENE VENTA
                if (!string.IsNullOrEmpty(data.Pedido.ID_PEDIDO))
                {
                    //VERIFICA SI TIENE VENTA
                    var pedido = _pedidoRepository.Dar(data.Pedido);
                    if (!string.IsNullOrEmpty(pedido.ID_VENTA))
                    {
                        response.Add($"Ya se ha generado la venta  {pedido.SERIE_COMPROBANTE}-{pedido.NUMERO_COMPROBANTE} del pedido. Verificar en la bandeja de pedidos");
                    }
                }

            }
            catch (Exception ex)
            {
                ex.WriteLogExeption();
                response.Add("Ocurrió un error al validar el pedido");
            }
            return response;
        }
    }
}

