using System;
using System.Collections.Generic;
using System.Linq;
using System.Transactions;
using VENTAS.Servicio.Interfaces;
using VENTAS.Infraestructura.Helper;
using VENTAS.Dominio.Entidades;
using VENTAS.Dominio.EntidadesTransaccionales;
using VENTAS.Dominio.Enumerados;
using VENTAS.Dominio.Interfaces;
using System.Threading.Tasks;

namespace VENTAS.Servicio.Servicios
{
    public class TrasladoService : ITrasladoService
    {

        private readonly ITrasladoRepository _trasladoRepository;

        private readonly IArticuloRepository _articuloRepository;
        private readonly TrasladoSalidaValidacion _trasladoSalidaValidacion;
        private readonly TrasladoIngresoValidacion _trasladoIngresoValidacion;
        public TrasladoService(ITrasladoRepository trasladoRepository,
                                IArticuloRepository articuloRepository,
                                TrasladoSalidaValidacion trasladoSalidaValidacion,
                                TrasladoIngresoValidacion trasladoIngresoValidacion)
        {
            _trasladoRepository = trasladoRepository;
            _articuloRepository = articuloRepository;
            _trasladoSalidaValidacion = trasladoSalidaValidacion;
            _trasladoIngresoValidacion = trasladoIngresoValidacion;
        }


        #region SALIDA
        public ResultEntityResponse<traslado_listar> SalidaDar(traslado data)
        {
            var response = new ResultEntityResponse<traslado_listar>();
            try
            {
                response.Data = _trasladoRepository.SalidaDar(data);
                response.Data.Detalle = _trasladoRepository.DetalleListar(data);
            }
            catch (Exception ex)
            {
                response.SetError();
                ex.WriteLogExeption();
            }
            return response;
        }
        public PaginadoResponse<traslado_listar> SalidaListarPaginado(PaginadoRequest<traslado_filtro> filtro)
        {
            var response = new PaginadoResponse<traslado_listar>();
            try
            {
                response = _trasladoRepository.SalidaListarPaginado(filtro);
            }
            catch (Exception ex)
            {
                response.SetError();
                ex.WriteLogExeption();
            }
            return response;
        }
        public ResultEntityResponse<bool> SalidaValidaNumeroGuia(traslado data)
        {
            var response = new ResultEntityResponse<bool>();
            try
            {
                response.Data = _trasladoRepository.SalidaValidaNumeroGuia(data);
            }
            catch (Exception ex)
            {
                response.SetError();
                ex.WriteLogExeption();
            }
            return response;
        }
        public ResultEntityResponse<venta_listar> SalidaValidaNumeroVenta(traslado data)
        {
            var response = new ResultEntityResponse<venta_listar>();
            try
            {
                if (_trasladoRepository.SalidaValidaNumeroVenta(data))
                {
                    response.Data = _trasladoRepository.SalidaVenta(data);
                }

            }
            catch (Exception ex)
            {
                response.SetError();
                ex.WriteLogExeption();
            }
            return response;
        }

        public TransactionEntityResponse<traslado_registrar> TrasladoInsert(TransactionEntityRequest<traslado_registrar> entidad)
        {
            var response = new TransactionEntityResponse<traslado_registrar>();

            //0. VALIDAMOS LOS CAMBIOS
            var valido = _trasladoSalidaValidacion.Insert(entidad.Data);
            if (valido.Any())
            {
                response.Messages = valido;
                response.StateResult = false;
                response.StateError = true;

                return response;
            }
            try
            {

                using (var transaction = new TransactionScope())
                {
                    //1. REGISTRAMOS EL TRASLADO
                    #region TRASLADO

                    var insertTraslado = _trasladoRepository.SalidaDar(new traslado() { ID_TRASLADO = entidad.Data.ID_INSERT });
                    if (insertTraslado == null)
                    {
                        //var idGenerado = $"{DateTime.Now:yyyyMMddHHmmss}{Guid.NewGuid().ToString("N").ToUpper().Substring(0, 10)}";
                        entidad.Data.ID_TRASLADO = entidad.Data.ID_INSERT;
                        response.StateResult = _trasladoRepository.Insertar(entidad);
                    }
                    else
                    {
                        entidad.Data.ID_TRASLADO = entidad.Data.ID_INSERT;
                        response.StateResult = _trasladoRepository.Actualizar(entidad);
                    }

                    #endregion

                    #region INGRESO

                    traslado_listar validaDestinoInsert;

                    var idGeneradoIngreso = $"{DateTime.Now:yyyyMMddHHmmss}{Guid.NewGuid().ToString("N").ToUpper().Substring(0, 10)}";
                    if (entidad.Data.ID_MOTIVO_TRASLADO == MotivoTraslado.TRASLADO_MISMA_EMPRESA &&
                        entidad.Data.ID_TRASLADO_ESTADO == TrasladoEstado.EN_RUTA)
                    {
                        //VERIFICAMOS SI YA SE INSERTÓ EL DESTINO Y NO SE DUPLIQUE
                        validaDestinoInsert = _trasladoRepository.DestinoDar(new traslado()
                        {
                            ID_TRASLADO_SALIDA = entidad.Data.ID_TRASLADO,
                            ID_SUCURSAL = entidad.Data.ID_CLIENTE
                        });

                        if (validaDestinoInsert == null)
                        {
                            var sucursalIngreso = entidad.Data.Clone();//new traslado_registrar();

                            //sucursalIngreso = entidad.Data;
                            sucursalIngreso.ID_TRASLADO = idGeneradoIngreso;
                            sucursalIngreso.ID_SUCURSAL = entidad.Data.ID_CLIENTE;
                            sucursalIngreso.ID_TIPO_TRASLADO = TipoTraslado.INGRESO;
                            sucursalIngreso.ID_TRASLADO_SALIDA = entidad.Data.ID_TRASLADO;
                            response.StateResult = _trasladoRepository.Insertar(new TransactionEntityRequest<traslado_registrar>()
                            {
                                Data = sucursalIngreso,
                                UsuarioId = entidad.UsuarioId
                            });
                        }
                        else
                        {
                            //SE ASIGNA EL ID_TRASLADO
                            idGeneradoIngreso = validaDestinoInsert.ID_TRASLADO;
                        }

                    }
                    #endregion

                    if (response.StateResult)
                    {
                        //2. REGISTRAMOS EL DETALLE
                        var numItem = 1;
                        foreach (var item in entidad.Data.Detalle)
                        {
                            #region DETALLE
                            item.ID_TRASLADO_DETALLE = $"{numItem}{DateTime.Now:yyyyMMddHHmmssfff}";
                            item.ID_TRASLADO = entidad.Data.ID_TRASLADO;
                            item.ORDEN = numItem;

                            response.StateResult = _trasladoRepository.DetalleInsertar(new TransactionEntityRequest<traslado_detalle>()
                            {
                                Data = item,
                                UsuarioId = entidad.UsuarioId
                            });

                            if (!response.StateResult)
                            {
                                break;
                            }

                            #endregion


                            //AFECTA STOCK

                            if (entidad.Data.ID_MOTIVO_TRASLADO == MotivoTraslado.TRASLADO_MISMA_EMPRESA &&
                                    entidad.Data.ID_TRASLADO_ESTADO == TrasladoEstado.EN_RUTA)
                            {
                                //INGRESO
                                //numItem++;
                                #region INGRESO
                                item.ID_TRASLADO_DETALLE = $"{DateTime.Now:yyyyMMddHHmmssfff}{numItem}";
                                item.ID_TRASLADO = idGeneradoIngreso;

                                response.StateResult = _trasladoRepository.DetalleInsertar(new TransactionEntityRequest<traslado_detalle>()
                                {
                                    Data = item,
                                    UsuarioId = entidad.UsuarioId
                                });

                                if (!response.StateResult)
                                {
                                    break;
                                }

                                #endregion
                                //STOCK

                                #region STOCK
                                //VERIFICA SI LO INSERTADO NO SE ENCUENTRA EN RUTA
                                if (insertTraslado == null || (insertTraslado.ID_TRASLADO_ESTADO == TrasladoEstado.EMITIDO))
                                {
                                    //AQUI CAMBIAR LA LOGICA PARA VERIFICAR SI LA SALIDA YA ESTÁ EMITIDA
                                    //EXISTEN ERRORES DE DUPLICIDAD.
                                    //var trasladoEnRuta = _trasladoRepository.SalidaDar(new traslado() { ID_TRASLADO = entidad.Data.ID_TRASLADO });
                                    //if (trasladoEnRuta != null && trasladoEnRuta.ID_TRASLADO_ESTADO != TrasladoEstado.EMITIDO)
                                    //{
                                    //    try
                                    //    {

                                    //        throw new Exception($"El traslado salida {entidad.Data.ID_TRASLADO} ya se encuentra en ruta con el articulo {item.ID_ARTICULO} y con la cantidad {item.CANTIDAD}");
                                    //    }
                                    //    catch (Exception ex)
                                    //    {
                                    //        ex.WriteLogExeption();
                                    //    }
                                    //}
                                    //else
                                    //{
                                    //    //
                                    //}
                                    var articuloStock = _articuloRepository.ActualizarStockSalida(new TransactionEntityRequest<articulo_stock>()
                                    {
                                        UsuarioId = entidad.UsuarioId,
                                        Data = new articulo_stock
                                        {
                                            ID_SUCURSAL = entidad.Data.ID_SUCURSAL,
                                            ID_ARTICULO = item.ID_ARTICULO,
                                            STOCK_TOTAL = item.CANTIDAD,
                                            PRECIO_COMPRA = item.PRECIO_UNITARIO,
                                            OPERACION = "TRASLADO SALIDA",
                                            ID_OPERACION = entidad.Data.ID_TRASLADO
                                        }
                                    });

                                    response.StateResult = articuloStock.StateResult;

                                    if (!response.StateResult)
                                    {
                                        break;
                                    }

                                }

                                #endregion


                            }
                            numItem++;

                        }

                        //3. EJECUTAMOS LOS CAMBIOS
                        if (response.StateResult)
                        {
                            transaction.Complete();
                            response.Data = new traslado_registrar();
                            response.Data = entidad.Data;

                        }
                        else
                        {
                            response.Messages = new List<string>() { "Ocurrió un error al registrar los articulos" };
                            response.StateResult = false;
                            response.StateError = true;
                        }
                    }
                    else
                    {
                        response.Messages = new List<string>() { "Ocurrió un error al registrar la salida" };
                        response.StateResult = false;
                        response.StateError = true;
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
        public TransactionEntityResponse<traslado_registrar> TrasladoUpdate(TransactionEntityRequest<traslado_registrar> entidad)
        {
            var response = new TransactionEntityResponse<traslado_registrar>();

            //0. VALIDAMOS LOS CAMBIOS
            var valido = _trasladoSalidaValidacion.Update(entidad.Data);
            if (valido.Any())
            {
                response.Messages = valido;
                response.StateResult = false;
                response.StateError = true;

                return response;
            }
            try
            {

                using (var transaction = new TransactionScope())
                {
                    //1. REGISTRAMOS EL TRASLADO
                    entidad.Data.ID_TRASLADO = string.IsNullOrEmpty(entidad.Data.ID_TRASLADO) ? entidad.Data.ID_INSERT : entidad.Data.ID_TRASLADO;

                    var insertTraslado = _trasladoRepository.SalidaDar(new traslado() { ID_TRASLADO = entidad.Data.ID_TRASLADO });
                    response.StateResult = string.IsNullOrEmpty(entidad.Data.ID_TRASLADO) ? _trasladoRepository.Insertar(entidad) : _trasladoRepository.Actualizar(entidad);

                    #region INGRESO
                    traslado_listar validaDestinoInsert;
                    var idGeneradoIngreso = $"{DateTime.Now:yyyyMMddHHmmss}{Guid.NewGuid().ToString("N").ToUpper().Substring(0, 10)}";
                    if (entidad.Data.ID_MOTIVO_TRASLADO == MotivoTraslado.TRASLADO_MISMA_EMPRESA &&
                        entidad.Data.ID_TRASLADO_ESTADO == TrasladoEstado.EN_RUTA)
                    {
                        //VERIFICAMOS SI YA SE INSERTÓ EL DESTINO Y NO SE DUPLIQUE
                        validaDestinoInsert = _trasladoRepository.DestinoDar(new traslado()
                        {
                            ID_TRASLADO_SALIDA = entidad.Data.ID_TRASLADO,
                            ID_SUCURSAL = entidad.Data.ID_CLIENTE
                        });

                        if (validaDestinoInsert == null)
                        {
                            var sucursalIngreso = entidad.Data.Clone();//new traslado_registrar();

                            //sucursalIngreso = entidad.Data;
                            sucursalIngreso.ID_TRASLADO = idGeneradoIngreso;
                            sucursalIngreso.ID_SUCURSAL = entidad.Data.ID_CLIENTE;
                            sucursalIngreso.ID_TIPO_TRASLADO = TipoTraslado.INGRESO;
                            sucursalIngreso.ID_TRASLADO_SALIDA = entidad.Data.ID_TRASLADO;
                            response.StateResult = _trasladoRepository.Insertar(new TransactionEntityRequest<traslado_registrar>()
                            {
                                Data = sucursalIngreso,
                                UsuarioId = entidad.UsuarioId
                            });
                        }
                        else
                        {
                            //SE ASIGNA EL ID_TRASLADO
                            idGeneradoIngreso = validaDestinoInsert.ID_TRASLADO;
                        }

                    }
                    #endregion


                    if (response.StateResult)
                    {
                        //2.1 ELIMINAMOS LOS REGISTRO QUE YA NO EXISTEN
                        var articulosDelete = entidad.Data.Detalle.Where(x => !string.IsNullOrEmpty(x.ID_TRASLADO_DETALLE)).Select(x => x.ID_TRASLADO_DETALLE);
                        if (articulosDelete.Any())
                        {
                            response.StateResult = _trasladoRepository.DetalleEliminar(new TransactionEntityRequest<traslado_detalle>()
                            {
                                Data = new traslado_detalle()
                                {
                                    ID_TRASLADO = entidad.Data.ID_TRASLADO,
                                    ID_TRASLADO_DETALLE = string.Join(",", articulosDelete)

                                },
                                UsuarioId = entidad.UsuarioId

                            });
                        }
                        //2.2 REGISTRAMOS EL DETALLE
                        var numItem = 1;
                        foreach (var item in entidad.Data.Detalle)
                        {
                            //INSERTAMOS DETALLE
                            if (string.IsNullOrEmpty(item.ID_TRASLADO_DETALLE))
                            {
                                #region INSERTAR DETALLE
                                item.ID_TRASLADO_DETALLE = $"{numItem}{DateTime.Now:yyyyMMddHHmmssfff}";
                                item.ID_TRASLADO = entidad.Data.ID_TRASLADO;
                                item.ORDEN = numItem;

                                response.StateResult = _trasladoRepository.DetalleInsertar(
                                        new TransactionEntityRequest<traslado_detalle>()
                                        {
                                            Data = item,
                                            UsuarioId = entidad.UsuarioId
                                        });

                                if (!response.StateResult)
                                {
                                    break;
                                }
                                #endregion

                            }
                            else
                            {//ACTUALIZAMOS DETALLE
                                #region ACTUALIZAR DETALLE
                                response.StateResult = _trasladoRepository.DetalleActualizar(
                                        new TransactionEntityRequest<traslado_detalle>()
                                        {
                                            Data = item,
                                            UsuarioId = entidad.UsuarioId
                                        });

                                if (!response.StateResult)
                                {
                                    break;
                                }
                                #endregion

                            }

                            //AFECTA STOCK

                            if (entidad.Data.ID_MOTIVO_TRASLADO == MotivoTraslado.TRASLADO_MISMA_EMPRESA && entidad.Data.ID_TRASLADO_ESTADO == TrasladoEstado.EN_RUTA)
                            {
                                //numItem++;
                                #region INGRESO DETALLE DEL INGRESO
                                item.ID_TRASLADO_DETALLE = $"{DateTime.Now:yyyyMMddHHmmss}{numItem}";
                                item.ID_TRASLADO = idGeneradoIngreso;

                                response.StateResult = _trasladoRepository.DetalleInsertar(new TransactionEntityRequest<traslado_detalle>()
                                {
                                    Data = item,
                                    UsuarioId = entidad.UsuarioId
                                });

                                if (!response.StateResult)
                                {
                                    break;
                                }

                                #endregion

                                #region STOCK
                                //VERIFICA SI LO INSERTADO NO SE ENCUENTRA EN RUTA
                                if (insertTraslado != null && insertTraslado.ID_TRASLADO_ESTADO == TrasladoEstado.EMITIDO)
                                {
                                    //AQUI CAMBIAR LA LOGICA PARA VERIFICAR SI LA SALIDA YA ESTÁ EMITIDA
                                    //EXISTEN ERRORES DE DUPLICIDAD.
                                    //var trasladoEnRuta = _trasladoRepository.SalidaDar(new traslado() { ID_TRASLADO = entidad.Data.ID_TRASLADO });
                                    //if (trasladoEnRuta != null && trasladoEnRuta.ID_TRASLADO_ESTADO != TrasladoEstado.EMITIDO)
                                    //{
                                    //    try
                                    //    {

                                    //        throw new Exception($"El traslado salida {entidad.Data.ID_TRASLADO} ya se encuentra en ruta con el articulo {item.ID_ARTICULO} y con la cantidad {item.CANTIDAD}");
                                    //    }
                                    //    catch (Exception ex)
                                    //    {
                                    //        ex.WriteLogExeption();
                                    //    }
                                    //}
                                    //else
                                    //{
                                    //    ///
                                    //}
                                    var articuloStock = _articuloRepository.ActualizarStockSalida(new TransactionEntityRequest<articulo_stock>()
                                    {
                                        UsuarioId = entidad.UsuarioId,
                                        Data = new articulo_stock
                                        {
                                            ID_SUCURSAL = entidad.Data.ID_SUCURSAL,
                                            ID_ARTICULO = item.ID_ARTICULO,
                                            STOCK_TOTAL = item.CANTIDAD,
                                            PRECIO_COMPRA = item.PRECIO_UNITARIO,
                                            OPERACION = "TRASLADO SALIDA",
                                            ID_OPERACION = entidad.Data.ID_TRASLADO
                                        }
                                    });

                                    response.StateResult = articuloStock.StateResult;

                                    if (!response.StateResult)
                                    {
                                        break;
                                    }


                                }

                                #endregion

                            }
                            numItem++;
                        }

                        //3. EJECUTAMOS LOS CAMBIOS
                        if (response.StateResult)
                        {
                            transaction.Complete();
                            response.Data = new traslado_registrar();
                            response.Data = entidad.Data;

                        }
                        else
                        {
                            response.Messages = new List<string>() { "Ocurrió un error al registrar los articulos" };
                            response.StateResult = false;
                            response.StateError = true;
                        }
                    }
                    else
                    {
                        response.Messages = new List<string>() { "Ocurrió un error al registrar la salida" };
                        response.StateResult = false;
                        response.StateError = true;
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
        public TransactionEntityResponse<traslado_registrar> TrasladoDelete(TransactionEntityRequest<traslado_registrar> entidad)
        {
            var response = new TransactionEntityResponse<traslado_registrar>();

            //0. VALIDAMOS LOS CAMBIOS
            var valido = _trasladoSalidaValidacion.Delete(entidad.Data);
            if (valido.Any())
            {
                response.Messages = valido;
                response.StateResult = false;
                response.StateError = true;

                return response;
            }
            try
            {
                using (var transaction = new TransactionScope())
                {
                    //1. ACTUALIZAMOS EL TRASLADO COMO ELIMINADO
                    response.StateResult = _trasladoRepository.Eliminar(entidad);

                    
                    if (response.StateResult && entidad.Data.ID_MOTIVO_TRASLADO == MotivoTraslado.TRASLADO_MISMA_EMPRESA &&  entidad.Data.ID_TRASLADO_ESTADO != TrasladoEstado.EMITIDO)
                    {
                        //ACTUALIZAMOS EL STOCK
                        var detalle = _trasladoRepository.DetalleListar(entidad.Data);
                        foreach (var item in detalle)
                        {
                            //STOCK
                            #region STOCK
                            var articuloStock = _articuloRepository.ActualizarStockIngreso(new TransactionEntityRequest<articulo_stock>()
                            {
                                UsuarioId = entidad.UsuarioId,
                                Data = new articulo_stock
                                {
                                    ID_ARTICULO_STOCK = item.ID_TRASLADO_DETALLE,
                                    ID_SUCURSAL = entidad.Data.ID_SUCURSAL,
                                    ID_ARTICULO = item.ID_ARTICULO,
                                    STOCK_TOTAL = item.CANTIDAD,
                                    PRECIO_COMPRA = item.PRECIO_UNITARIO,
                                    OPERACION = "TRASLADO ELIMINAR",
                                    ID_OPERACION = item.ID_TRASLADO
                                }
                            });

                            response.StateResult = articuloStock.StateResult;

                            if (!response.StateResult)
                            {
                                break;
                            }

                            #endregion

                        }
                    }

                    if (response.StateResult)
                    {
                        transaction.Complete();
                        response.Data = new traslado_registrar();
                        response.Data = entidad.Data;
                    }
                    else
                    {
                        response.Messages = new List<string>() { "Ocurrió un error al eliminar el registro" };
                        response.StateResult = false;
                        response.StateError = true;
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
        public TransactionEntityResponse<traslado_registrar> TrasladoEntrega(TransactionEntityRequest<traslado_registrar> entidad)
        {
            var response = new TransactionEntityResponse<traslado_registrar>();

            try
            {
                using (var transaction = new TransactionScope())
                {
                    //1. REGISTRAMOS EL TRASLADO
                    response.StateResult = _trasladoRepository.Entregado(entidad);

                    if (response.StateResult)
                    {
                        transaction.Complete();
                        response.Data = new traslado_registrar();
                        response.Data = entidad.Data;
                    }
                    else
                    {
                        response.Messages = new List<string>() { "Ocurrió un error al eliminar el registro" };
                        response.StateResult = false;
                        response.StateError = true;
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

        #endregion

        #region INGRESO
        public ResultEntityResponse<traslado_listar> IngresoDar(traslado data)
        {
            var response = new ResultEntityResponse<traslado_listar>();
            try
            {
                response.Data = _trasladoRepository.IngresoDar(data);
                response.Data.Detalle = _trasladoRepository.DetalleListar(data);
            }
            catch (Exception ex)
            {
                response.SetError();
                ex.WriteLogExeption();
            }
            return response;
        }
        public PaginadoResponse<traslado_listar> IngresoListarPaginado(PaginadoRequest<traslado_filtro> filtro)
        {
            var response = new PaginadoResponse<traslado_listar>();
            try
            {
                response = _trasladoRepository.IngresoListarPaginado(filtro);
            }
            catch (Exception ex)
            {
                response.SetError();
                ex.WriteLogExeption();
            }
            return response;
        }
        public TransactionEntityResponse<traslado_registrar> TrasladoIngresoUpdate(TransactionEntityRequest<traslado_registrar> entidad)
        {
            var response = new TransactionEntityResponse<traslado_registrar>();

            //0. VALIDAMOS LOS CAMBIOS
            var valido = _trasladoIngresoValidacion.Update(entidad.Data);
            if (valido.Any())
            {
                response.Messages = valido;
                response.StateResult = false;
                response.StateError = true;

                return response;
            }
            try
            {
                var ingreso = _trasladoRepository.IngresoDar(entidad.Data);

                using (var transaction = new TransactionScope())
                {
                    //1. ACTUALIZAMOS EL INGRESO Y EL ESTADO DE LA SALIDA
                    response.StateResult = _trasladoRepository.ActualizarIngreso(entidad);


                    if (response.StateResult)
                    {

                        //2.2 REGISTRAMOS EL DETALLE
                        foreach (var item in entidad.Data.Detalle)
                        {
                            //ACTUALIZAMOS DETALLE
                            #region ACTUALIZAR DETALLE

                            if (entidad.Data.ID_TRASLADO_ESTADO == TrasladoEstado.RECIBIDO_OBSERVADO)
                            {
                                response.StateResult = _trasladoRepository.DetalleActualizar(
                                    new TransactionEntityRequest<traslado_detalle>()
                                    {
                                        Data = item,
                                        UsuarioId = entidad.UsuarioId
                                    });

                                if (!response.StateResult)
                                {
                                    break;
                                }
                            }

                            #endregion

                            //STOCK
                            #region STOCK
                            //VERIFICA SI LO INSERTADO NO SE ENCUENTRA EN RUTA
                            if (ingreso != null && ingreso.ID_TRASLADO_ESTADO == TrasladoEstado.EN_RUTA)
                            {
                                //var ingresoRecibido = _trasladoRepository.IngresoDar(new traslado() {ID_TRASLADO = item.ID_TRASLADO });

                                //if (ingresoRecibido.ID_TRASLADO_ESTADO == TrasladoEstado.RECIBIDO_CONFORME ||
                                //    ingresoRecibido.ID_TRASLADO_ESTADO == TrasladoEstado.RECIBIDO_OBSERVADO)
                                //{

                                //    try
                                //    {
                                //        throw new Exception($"El ingreso {item.ID_TRASLADO} ya se ha recibido el articulo {item.ID_ARTICULO} con la cantidad {item.CANTIDAD}");
                                //    }
                                //    catch (Exception ex)
                                //    {
                                //        ex.WriteLogExeption();
                                //    }
                                //}
                                //else
                                //{
                                //    //
                                //}
                                var articuloStock = _articuloRepository.ActualizarStockIngreso(new TransactionEntityRequest<articulo_stock>()
                                {
                                    UsuarioId = entidad.UsuarioId,
                                    Data = new articulo_stock
                                    {
                                        ID_ARTICULO_STOCK = item.ID_TRASLADO_DETALLE,
                                        ID_SUCURSAL = entidad.Data.ID_SUCURSAL,
                                        ID_ARTICULO = item.ID_ARTICULO,
                                        STOCK_TOTAL = item.CANTIDAD,
                                        PRECIO_COMPRA = item.PRECIO_UNITARIO,
                                        OPERACION = "INGRESO TRASLADO",
                                        ID_OPERACION = item.ID_TRASLADO
                                    }
                                });

                                response.StateResult = articuloStock.StateResult;
                                if (!response.StateResult)
                                {
                                    break;
                                }


                            }

                            #endregion

                        }

                        //3. EJECUTAMOS LOS CAMBIOS
                        if (response.StateResult)
                        {
                            transaction.Complete();
                            response.Data = new traslado_registrar();
                            response.Data = entidad.Data;

                        }
                        else
                        {
                            response.Messages = new List<string>() { "Ocurrió un error al registrar los articulos" };
                            response.StateResult = false;
                            response.StateError = true;
                        }
                    }
                    else
                    {
                        response.Messages = new List<string>() { "Ocurrió un error al registrar la salida" };
                        response.StateResult = false;
                        response.StateError = true;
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

        public TransactionEntityResponse<traslado_registrar> TrasladoIngresoDelete(TransactionEntityRequest<traslado_registrar> entidad)
        {
            var response = new TransactionEntityResponse<traslado_registrar>();

            //0. VALIDAMOS LOS CAMBIOS
            var valido = _trasladoIngresoValidacion.Delete(entidad.Data);
            if (valido.Any())
            {
                response.Messages = valido;
                response.StateResult = false;
                response.StateError = true;

                return response;
            }
            try
            {
                using (var transaction = new TransactionScope())
                {
                    //1. ACTUALIZAMOS EL TRASLADO COMO ELIMINADO
                    response.StateResult = _trasladoRepository.Eliminar(entidad);


                    if (response.StateResult && entidad.Data.ID_TRASLADO_ESTADO != TrasladoEstado.EN_RUTA)
                    {
                        //ACTUALIZAMOS EL STOCK
                        var detalle = _trasladoRepository.DetalleListar(entidad.Data);
                        foreach (var item in detalle)
                        {
                            //STOCK
                            #region STOCK
                            

                            var articuloStock = _articuloRepository.ActualizarStockSalida(new TransactionEntityRequest<articulo_stock>()
                            {
                                UsuarioId = entidad.UsuarioId,
                                Data = new articulo_stock
                                {
                                    ID_SUCURSAL = entidad.Data.ID_SUCURSAL,
                                    ID_ARTICULO = item.ID_ARTICULO,
                                    STOCK_TOTAL = item.CANTIDAD,
                                    PRECIO_COMPRA = item.PRECIO_UNITARIO,
                                    OPERACION = "INGRESO ELIMINAR",
                                    ID_OPERACION = entidad.Data.ID_TRASLADO
                                }
                            });
                            response.StateResult = articuloStock.StateResult;

                            if (!response.StateResult)
                            {
                                break;
                            }

                            #endregion

                        }
                    }

                    if (response.StateResult)
                    {
                        transaction.Complete();
                        response.Data = new traslado_registrar();
                        response.Data = entidad.Data;
                    }
                    else
                    {
                        response.Messages = new List<string>() { "Ocurrió un error al eliminar el registro" };
                        response.StateResult = false;
                        response.StateError = true;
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
        #endregion

        #region GUIA REMISION
        public ResultEntityResponse<guia_remision> GetDatosGuiaRemision(traslado data)
        {
            var response = new ResultEntityResponse<guia_remision>();
            try
            {
                var cabecera = _trasladoRepository.GuiaRemisionCabecera(data);
                var detalle = _trasladoRepository.GuiaRemisionDetalle(data);
                Task.WhenAll(cabecera, detalle);

                response.Data.Cabecera = cabecera.Result;
                response.Data.Detalle = detalle.Result;

            }
            catch (Exception ex)
            {
                response.SetError();
                ex.WriteLogExeption();
            }
            return response;
        }
        #endregion
    }
}

