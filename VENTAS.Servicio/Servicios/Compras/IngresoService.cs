using System;
using System.Collections.Generic;
using System.Transactions;
using VENTAS.Servicio.Interfaces;
using VENTAS.Infraestructura.Helper;
using VENTAS.Dominio.Entidades;
using VENTAS.Dominio.EntidadesTransaccionales;
using VENTAS.Dominio.Interfaces;
using VENTAS.Dominio.Enumerados;
using System.Linq;

namespace VENTAS.Servicio.Servicios
{
    public class IngresoService : IIngresoService
    {

        private readonly IIngresoRepository _ingresoRepository;
        private readonly IIngreso_detalleRepository _ingresoDetalleRepository;
        private readonly IFlujo_cajaRepository _flujoCajaRepository;
        private readonly IArticuloRepository _articuloRepository;
        private readonly CompraValidacion _compraValidacion;

        public IngresoService(IIngresoRepository ingresoRepository,
            IIngreso_detalleRepository ingresoDetalleRepository,
            IFlujo_cajaRepository flujoCajaRepository,
            IArticuloRepository articuloRepository,
            CompraValidacion compraValidacion)
        {
            _ingresoRepository = ingresoRepository;
            _ingresoDetalleRepository = ingresoDetalleRepository;
            _flujoCajaRepository = flujoCajaRepository;
            _articuloRepository = articuloRepository;
            _compraValidacion = compraValidacion;
        }

        public TransactionEntityResponse<ingreso_registrar> IngresoInsertar(TransactionEntityRequest<ingreso_registrar> entidad)
        {
            var response = new TransactionEntityResponse<ingreso_registrar>();

            //VERIFICAMOS SI SE INSERTÓ
            var insert = _ingresoRepository.Dar(new ingreso()
            {
                ID_INGRESO = entidad.Data.ID_INSERT,
                ID_SUCURSAL = entidad.Data.ID_SUCURSAL
                
            });

            if (insert != null)
            {
                entidad.Data.ID_INGRESO = entidad.Data.ID_INSERT;
                response=IngresoActualizar(entidad);
            }
            else
            {
                try
                {
                    using (var transaction = new TransactionScope())
                    {
                        //1. REGISTRAR INGRESO
                        entidad.Data.ID_INGRESO = entidad.Data.ID_INSERT;//DateTime.Now.ToString("yyMMddHHmmss");//string.Format("{0}", DateTime.Now.ToString("yyMMddHHmmss"));
                        entidad.Data.ESTADO_INGRESO = EstadoIngreso.PENDIENTE;
                        if (entidad.Data.ID_TIPO_MONEDA == TipoMoneda.DOLARES)
                        {
                            entidad.Data.TOTAL_SOLES = entidad.Data.TOTAL * entidad.Data.TIPO_CAMBIO;
                        }
                        else
                        {
                            entidad.Data.TOTAL_SOLES = entidad.Data.TOTAL;
                        }

                        var resultIngreso = _ingresoRepository.Insertar(entidad);
                        response.StateResult = resultIngreso.StateResult;

                        //2. REGISTRAR INGRESO DETALLE
                        #region REGISTRAR INGRESO DETALLE Y ARTICULO STOCK
                        if (response.StateResult)
                        {
                            var nro = 1;
                            foreach (var articulo in entidad.Data.Articulos)
                            {
                                articulo.ID_INGRESO_DETALLE = $"{DateTime.Now:yyMMddHHmmssfff}{nro}";//string.Format("{0}{1}", Guid.NewGuid().ToString("N").ToUpper().Substring(0, 10), DateTime.Now.ToString("yyyyMMddHHmmss"));
                                articulo.ID_SUCURSAL = entidad.Data.ID_SUCURSAL;
                                articulo.ID_INGRESO = entidad.Data.ID_INGRESO;
                                articulo.USUARIO_REGISTRO = entidad.UsuarioId;
                                articulo.ORDEN = nro;

                                response.StateResult = _ingresoDetalleRepository.Insertar(articulo);

                                if (!response.StateResult)
                                    break;
                                nro++;

                            }
                        }
                        #endregion

                        //3. REGISTRAR MOVIMIENTO CAJA
                        #region REGISTRAR MOVIMIENTO CAJA
                        //if (response.StateResult)
                        //{
                        //    var flujoCaja = new flujo_caja();
                        //    flujoCaja.ID_FLUJO_CAJA = DateTime.Now.ToString("yyMMddHHmmssfff");//string.Format("{0}{1}", Guid.NewGuid().ToString("N").ToUpper().Substring(0, 10), DateTime.Now.ToString("yyyyMMddHHmmss"));
                        //    flujoCaja.ID_SUCURSAL = entidad.Data.ID_SUCURSAL;
                        //    flujoCaja.ID_TIPO_OPERACION = TipoOperacion.INGRESO_ALMACEN;
                        //    flujoCaja.ID_OPERACION = entidad.Data.ID_INGRESO;
                        //    flujoCaja.FECHA_CAJA = entidad.Data.FECHA_COMPRA.Value.Date;
                        //    flujoCaja.DESCRIPCION = "Compra de articulos, Comprobante:" + $"{entidad.Data.SERIE_COMPROBANTE}-{entidad.Data.NUMERO_COMPROBANTE}";
                        //    flujoCaja.MONTO_ENTRADA = 0;
                        //    flujoCaja.MONTO_SALIDA = entidad.Data.TOTAL_SOLES;
                        //    flujoCaja.USUARIO_REGISTRO = entidad.UsuarioId;

                        //    response.StateResult = _flujoCajaRepository.Insertar(flujoCaja);
                        //    entidad.Data.ID_FLUJO_CAJA = flujoCaja.ID_FLUJO_CAJA;
                        //}
                        #endregion


                        //4.COMPLETAR TRANSACCION
                        #region COMPLETAR TRANSACCION
                        if (response.StateResult)
                        {
                            transaction.Complete();
                            response.Data = new ingreso_registrar();
                            response.Data = entidad.Data;
                        }
                        else
                        {
                            response.Message = "Ocurrió un problema al registrar el ingreso. Intente nuevamente";
                        }
                        #endregion
                    }

                }
                catch (Exception ex)
                {
                    response.SetError();
                    ex.WriteLogExeption();
                }
            }

            
            return response;
        }
        public TransactionEntityResponse<ingreso_registrar> IngresoActualizar(TransactionEntityRequest<ingreso_registrar> entidad)
        {
            var response = new TransactionEntityResponse<ingreso_registrar>();
            var validaMgs = _compraValidacion.Actualizar(entidad.Data);

            if (validaMgs.Any())
            {
                response.Messages = validaMgs;
                response.StateResult = false;
                return response;
            }
            try
            {
                using (var transaction = new TransactionScope())
                {
                    if (entidad.Data.ID_TIPO_MONEDA == TipoMoneda.DOLARES)
                    {
                        entidad.Data.TOTAL_SOLES = entidad.Data.TOTAL * entidad.Data.TIPO_CAMBIO;
                    }
                    else
                    {
                        entidad.Data.TOTAL_SOLES = entidad.Data.TOTAL;
                    }
                    var resultIngreso = _ingresoRepository.Actualizar(entidad);
                    response.StateResult = resultIngreso.StateResult;

                    //2. REGISTRAR INGRESO DETALLE
                    #region REGISTRAR INGRESO DETALLE Y ARTICULO STOCK
                    if (response.StateResult)
                    {
                        var articulosRegistrados = _ingresoDetalleRepository.Listar(new ingreso { ID_INGRESO = entidad.Data.ID_INGRESO });
                        var idArticulos = entidad.Data.Articulos.Select(x => x.ID_ARTICULO);
                        //Eliminar articulos
                        var articulosAElminar = articulosRegistrados.Where(x => !idArticulos.Contains(x.ID_ARTICULO)).ToList();
                        if (articulosAElminar.Any())
                        {
                            foreach (var articulo in articulosAElminar)
                            {
                                response.StateResult = _ingresoDetalleRepository.Eliminar(articulo);
                                if (!response.StateResult)
                                    break;
                            }
                        }

                        //Insertar y actualizar articulos
                        if (response.StateResult)
                        {
                            var nro = 1;
                            foreach (var articulo in entidad.Data.Articulos)
                            {
                                articulo.ORDEN = nro;
                                //Insertar
                                if (string.IsNullOrEmpty(articulo.ID_INGRESO_DETALLE))
                                {
                                    articulo.ID_INGRESO_DETALLE = $"{DateTime.Now:yyMMddHHmmssfff}{nro}";//string.Format("{0}{1}", Guid.NewGuid().ToString("N").ToUpper().Substring(0, 10), DateTime.Now.ToString("yyyyMMddHHmmss"));
                                    articulo.ID_INGRESO = entidad.Data.ID_INGRESO;
                                    articulo.ID_SUCURSAL = entidad.Data.ID_SUCURSAL;
                                    articulo.USUARIO_REGISTRO = entidad.UsuarioId;

                                    response.StateResult = _ingresoDetalleRepository.Insertar(articulo);
                                    
                                }
                                else
                                {//Actualizar
                                    articulo.USUARIO_REGISTRO = entidad.UsuarioId;
                                    articulo.ID_SUCURSAL = entidad.Data.ID_SUCURSAL;
                                    response.StateResult = _ingresoDetalleRepository.Actualizar(articulo);
                                }

                                if (!response.StateResult)
                                    break;

                                nro++;

                            }
                        }

                    }
                    #endregion

                    //3. ACTUALIZAR MOVIMIENTO CAJA
                    #region ACTUALIZAR MOVIMIENTO CAJA
                    //if (response.StateResult)
                    //{
                    //    var flujoCaja = new flujo_caja();
                    //    flujoCaja.ID_FLUJO_CAJA = entidad.Data.ID_FLUJO_CAJA;
                    //    flujoCaja.FECHA_CAJA = entidad.Data.FECHA_COMPRA.Value.Date;
                    //    flujoCaja.DESCRIPCION = "Compra de articulos, Comprobante:" + $"{entidad.Data.SERIE_COMPROBANTE}-{entidad.Data.NUMERO_COMPROBANTE}";
                    //    flujoCaja.MONTO_ENTRADA = 0;
                    //    flujoCaja.MONTO_SALIDA = entidad.Data.TOTAL_SOLES;
                    //    flujoCaja.USUARIO_REGISTRO = entidad.UsuarioId;

                    //    response.StateResult = _flujoCajaRepository.Actualizar(flujoCaja);

                    //}
                    #endregion


                    //4.COMPLETAR TRANSACCION
                    #region COMPLETAR TRANSACCION
                    if (response.StateResult)
                    {
                        transaction.Complete();
                        response.Data = new ingreso_registrar();
                        response.Data = entidad.Data;
                    }
                    else
                    {
                        response.Message = "Ocurrió un problema al guardar los datos del ingreso. Intente nuevamente";
                    }
                    #endregion
                }

            }
            catch (Exception ex)
            {
                response.SetError();
                ex.WriteLogExeption();
            }
            return response;
        }
        public TransactionEntityResponse<ingreso_registrar> IngresoCerrar(TransactionEntityRequest<ingreso_registrar> entidad)
        {
            var response = new TransactionEntityResponse<ingreso_registrar>();
            var validaMgs = _compraValidacion.Cerrar(entidad.Data);

            if (validaMgs.Any())
            {
                response.Messages = validaMgs;
                response.StateResult = false;
                return response;
            }

            try
            {
                using (var transaction = new TransactionScope())
                {
                    if (entidad.Data.ID_TIPO_MONEDA == TipoMoneda.DOLARES)
                    {
                        entidad.Data.TOTAL_SOLES = entidad.Data.TOTAL * entidad.Data.TIPO_CAMBIO;
                    }
                    else
                    {
                        entidad.Data.TOTAL_SOLES = entidad.Data.TOTAL;
                    }
                    entidad.Data.ESTADO_INGRESO = EstadoIngreso.INGRESADO;
                    var resultIngreso = _ingresoRepository.Actualizar(entidad);
                    response.StateResult = resultIngreso.StateResult;

                    //2. REGISTRAR INGRESO DETALLE Y ARTICULO STOCK
                    #region REGISTRAR INGRESO DETALLE Y ARTICULO STOCK
                    if (response.StateResult)
                    {
                        var articulosRegistrados = _ingresoDetalleRepository.Listar(new ingreso { ID_INGRESO = entidad.Data.ID_INGRESO });
                        var idArticulos = entidad.Data.Articulos.Select(x => x.ID_ARTICULO);
                        //Eliminar articulos
                        var articulosAElminar = articulosRegistrados.Where(x => !idArticulos.Contains(x.ID_ARTICULO)).ToList();
                        if (articulosAElminar.Any())
                        {
                            foreach (var articulo in articulosAElminar)
                            {
                                response.StateResult = _ingresoDetalleRepository.Eliminar(articulo);
                                if (!response.StateResult)
                                    break;
                            }
                        }

                        //Insertar y actualizar articulos
                        if (response.StateResult)
                        {
                            var nro = 1;
                            foreach (var articulo in entidad.Data.Articulos)
                            {
                                articulo.ORDEN = nro;
                                //Insertar
                                if (string.IsNullOrEmpty(articulo.ID_INGRESO_DETALLE))
                                {
                                    articulo.ID_INGRESO_DETALLE = $"{DateTime.Now:yyMMddHHmmssfff}{nro}";//string.Format("{0}{1}", Guid.NewGuid().ToString("N").ToUpper().Substring(0, 10), DateTime.Now.ToString("yyyyMMddHHmmss"));
                                    articulo.ID_INGRESO = entidad.Data.ID_INGRESO;
                                    articulo.ID_SUCURSAL = entidad.Data.ID_SUCURSAL;
                                    articulo.USUARIO_REGISTRO = entidad.UsuarioId;

                                    response.StateResult = _ingresoDetalleRepository.Insertar(articulo);
                                    nro++;
                                }
                                else
                                {//Actualizar
                                    articulo.USUARIO_REGISTRO = entidad.UsuarioId;
                                    articulo.ID_SUCURSAL = entidad.Data.ID_SUCURSAL;
                                    response.StateResult = _ingresoDetalleRepository.Actualizar(articulo);
                                }

                                if (entidad.Data.AFECTA_STOCK)
                                {
                                    var articuloStock = _articuloRepository.ActualizarStockIngreso(new TransactionEntityRequest<articulo_stock>()
                                    {
                                        UsuarioId = entidad.UsuarioId,
                                        Data = new articulo_stock
                                        {
                                            ID_ARTICULO_STOCK = articulo.ID_INGRESO_DETALLE,//se envia esto en remplaz de ID_ARTICULO_STOCK
                                            ID_SUCURSAL = articulo.ID_SUCURSAL,
                                            ID_ARTICULO = articulo.ID_ARTICULO,
                                            STOCK_TOTAL = articulo.STOCK_INGRESO,
                                            STOCK_MINIMO = articulo.STOCK_MINIMO,
                                            PRECIO_VENTA_DISTRIBUIDOR = articulo.PRECIO_VENTA_DISTRIBUIDOR,
                                            PRECIO_VENTA_PUBLICO = articulo.PRECIO_VENTA_PUBLICO,
                                            PRECIO_VENTA_CREDITO = articulo.PRECIO_VENTA_CREDITO,
                                            PRECIO_COMPRA = articulo.PRECIO_COMPRA,
                                            //OPERACION = "COMPRA",
                                            //ID_OPERACION = entidad.Data.ID_INGRESO,
                                            OPERACION_NOMBRE = "COMPRA",
                                            OPERACION_ACCION = "ACTUALIZAR",
                                            OPERACION_IDENTIFICADOR = entidad.Data.ID_INGRESO
                                        }
                                    });

                                    response.StateResult = articuloStock.StateResult;
                                }


                                if (!response.StateResult)
                                    break;

                            }
                        }

                    }
                    #endregion

                    //3. ACTUALIZAR MOVIMIENTO CAJA
                    #region ACTUALIZAR MOVIMIENTO CAJA
                    //if (response.StateResult)
                    //{
                    //    var flujoCaja = new flujo_caja();
                    //    flujoCaja.ID_FLUJO_CAJA = entidad.Data.ID_FLUJO_CAJA;
                    //    flujoCaja.FECHA_CAJA = entidad.Data.FECHA_COMPRA.Value.Date;
                    //    flujoCaja.DESCRIPCION = "Compra de articulos, Comprobante:" + $"{entidad.Data.SERIE_COMPROBANTE}-{entidad.Data.NUMERO_COMPROBANTE}";
                    //    flujoCaja.MONTO_ENTRADA = 0;
                    //    flujoCaja.MONTO_SALIDA = entidad.Data.TOTAL_SOLES;
                    //    flujoCaja.USUARIO_REGISTRO = entidad.UsuarioId;

                    //    response.StateResult = _flujoCajaRepository.Actualizar(flujoCaja);

                    //}
                    if (response.StateResult)
                    {
                        var flujoCaja = new flujo_caja();
                        flujoCaja.ID_FLUJO_CAJA = DateTime.Now.ToString("yyMMddHHmmssfff");//string.Format("{0}{1}", Guid.NewGuid().ToString("N").ToUpper().Substring(0, 10), DateTime.Now.ToString("yyyyMMddHHmmss"));
                        flujoCaja.ID_SUCURSAL = entidad.Data.ID_SUCURSAL;
                        flujoCaja.ID_TIPO_OPERACION = TipoOperacion.INGRESO_ALMACEN;
                        flujoCaja.ID_OPERACION = entidad.Data.ID_INGRESO;
                        flujoCaja.FECHA_CAJA = entidad.Data.FECHA_COMPRA.Value.Date;
                        flujoCaja.DESCRIPCION = "Compra de articulos, Comprobante:" + $"{entidad.Data.SERIE_COMPROBANTE}-{entidad.Data.NUMERO_COMPROBANTE}";
                        flujoCaja.MONTO_ENTRADA = 0;
                        flujoCaja.MONTO_SALIDA = entidad.Data.TOTAL_SOLES;
                        flujoCaja.USUARIO_REGISTRO = entidad.UsuarioId;

                        response.StateResult = _flujoCajaRepository.Insertar(flujoCaja);
                        entidad.Data.ID_FLUJO_CAJA = flujoCaja.ID_FLUJO_CAJA;
                    }
                    #endregion


                    //4.COMPLETAR TRANSACCION
                    #region COMPLETAR TRANSACCION
                    if (response.StateResult)
                    {
                        transaction.Complete();
                        response.Data = new ingreso_registrar();
                        response.Data = entidad.Data;
                    }
                    else
                    {
                        response.Message = "Ocurrió un problema al guardar los datos del ingreso. Intente nuevamente";
                    }
                    #endregion
                }

            }
            catch (Exception ex)
            {
                response.SetError();
                ex.WriteLogExeption();
            }
            return response;
        }
        
        public TransactionEntityResponse<ingreso_registrar> IngresoEliminar(TransactionEntityRequest<ingreso_registrar> entidad)
        {
            var response = new TransactionEntityResponse<ingreso_registrar>();
            var validaMgs = _compraValidacion.Eliminar(entidad.Data);

            if (validaMgs.Any())
            {
                response.Messages = validaMgs;
                response.StateResult = false;
                return response;
            }
            try
            {
                using (var transaction = new TransactionScope())
                {
                    
                    var resultIngreso = _ingresoRepository.Eliminar(entidad);
                    response.StateResult = resultIngreso.StateResult;

                    //COMPLETAR TRANSACCION
                    #region COMPLETAR TRANSACCION
                    if (response.StateResult)
                    {
                        transaction.Complete();
                        response.Data = new ingreso_registrar();
                        response.Data = entidad.Data;
                    }
                    else
                    {
                        response.Message = "Ocurrió un problema al eliminar la compra. Intente nuevamente";
                    }
                    #endregion
                }

            }
            catch (Exception ex)
            {
                response.SetError();
                ex.WriteLogExeption();
            }
            return response;
        }
        public ResultEntityResponse<ingreso_dar> IngresoDar(ingreso entidad)
        {
            var response = new ResultEntityResponse<ingreso_dar>();
            try
            {
                response.Data = _ingresoRepository.Dar(entidad);
                response.Data.Articulos = _ingresoDetalleRepository.Listar(entidad);
            }
            catch (Exception ex)
            {
                response.SetError();
                ex.WriteLogExeption();
            }
            return response;
        }
        public ResultEntityResponse<IEnumerable<ingreso_listar>> IngresoListar(ingreso_listar entidad)
        {
            var response = new ResultEntityResponse<IEnumerable<ingreso_listar>>();
            try
            {
                response.Data = _ingresoRepository.Listar(entidad);
            }
            catch (Exception ex)
            {
                response.SetError();
                ex.WriteLogExeption();
            }
            return response;
        }

        public PaginadoResponse<ingreso_listar> IngresoListarPaginado(PaginadoRequest<ingreso_listar> entidad)
        {
            var response = new PaginadoResponse<ingreso_listar>();
            try
            {
                response = _ingresoRepository.ListarPaginado(entidad);
            }
            catch (Exception ex)
            {
                response.SetError();
                ex.WriteLogExeption();
            }
            return response;
        }
        public PaginadoResponse<articulo_stock_listar> ArticuloListarPaginado(PaginadoRequest<articulo_stock_listar> entidad)
        {
            var response = new PaginadoResponse<articulo_stock_listar>();
            try
            {
                response = _ingresoRepository.ArticuloListarPaginado(entidad);
            }
            catch (Exception ex)
            {
                response.SetError();
                ex.WriteLogExeption();
            }
            return response;
        }


        public ResultEntityResponse<IEnumerable<ingreso_detalle_listar>> IngresoDetalleListar(ingreso entidad)
        {
            var response = new ResultEntityResponse<IEnumerable<ingreso_detalle_listar>>();
            try
            {
                response.Data = _ingresoDetalleRepository.Listar(entidad);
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

