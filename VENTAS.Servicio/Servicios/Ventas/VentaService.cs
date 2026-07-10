using System;
using System.Collections.Generic;
using System.Configuration;
using System.IO;
using System.Text;
using System.Transactions;
using System.Xml;
using VENTAS.Servicio.Interfaces;
using VENTAS.Infraestructura.Helper;
using VENTAS.Dominio.Entidades;
using VENTAS.Dominio.EntidadesTransaccionales;
using VENTAS.Dominio.Interfaces;
using VENTAS.Infraestructura.Certificado;
using System.Linq;
using VENTAS.Dominio.Enumerados;
using System.Threading.Tasks;

namespace VENTAS.Servicio.Servicios
{
    public class VentaService : IVentaService
    {

        private readonly IVentaRepository _ventaRepository;
        private readonly IPedidoRepository _pedidoRepository;
        private readonly IPedido_detalleRepository _pedidoDetalleRepository;
        private readonly IFlujo_cajaRepository _flujoCajaRepository;
        private readonly IVenta_forma_pagoRepository _ventaFormaPagoRepository;
        private readonly VentaValidacion _ventaValidacion;

        public VentaService(IVentaRepository ventaRepository,
            IPedidoRepository pedidoRepository,
            IPedido_detalleRepository pedidoDetalleRepository,
            IFlujo_cajaRepository flujoCajaRepository,
            IVenta_forma_pagoRepository ventaFormaPagoRepository,
            VentaValidacion ventaValidacion
            )
        {
            _ventaRepository = ventaRepository;
            _pedidoRepository = pedidoRepository;
            _pedidoDetalleRepository = pedidoDetalleRepository;
            _flujoCajaRepository = flujoCajaRepository;
            _ventaFormaPagoRepository = ventaFormaPagoRepository;
            _ventaValidacion = ventaValidacion;
        }

        #region LISTAR
        public PaginadoResponse<articulo_stock_listar> ArticuloListarPaginado(PaginadoRequest<articulo_stock_listar> entidad)
        {
            var response = new PaginadoResponse<articulo_stock_listar>();
            try
            {
                response = _ventaRepository.ArticuloListarPaginado(entidad);
            }
            catch (Exception ex)
            {
                response.SetError();
                ex.WriteLogExeption();
            }
            return response;
        }
        public PaginadoResponse<venta_listar> VentaListarPaginado(PaginadoRequest<venta_listar> entidad)
        {
            var response = new PaginadoResponse<venta_listar>();
            try
            {
                if (entidad.Data.PEDIDOS_PENDIENTES)
                {
                    response = _ventaRepository.ListarPedidoPendientePaginado(entidad);
                }
                else
                {
                    response = _ventaRepository.ListarPaginado(entidad);
                }

            }
            catch (Exception ex)
            {
                response.SetError();
                ex.WriteLogExeption();
            }
            return response;
        }
        public IEnumerable<empleado_sucursal_listar> ListarEmpleadoSucursal(empleado_sucursal entidad)
        {

            var response = new List<empleado_sucursal_listar>();

            try
            {
                response = _ventaRepository.ListarEmpleadoSucursal(entidad).ToList();

            }
            catch (Exception ex)
            {
                ex.WriteLogExeption();
            }
            return response;
        }
        public IEnumerable<ubigeo> ListarDepartamentos()
        {

            var response = new List<ubigeo>();

            try
            {
                response = _ventaRepository.ListarDepartamentos().ToList();

            }
            catch (Exception ex)
            {
                ex.WriteLogExeption();
            }
            return response;
        }
        public IEnumerable<ubigeo> ListarProvincias(ubigeo ubigeo)
        {

            var response = new List<ubigeo>();

            try
            {
                response = _ventaRepository.ListarProvincias(ubigeo).ToList();

            }
            catch (Exception ex)
            {
                ex.WriteLogExeption();
            }
            return response;
        }
        public IEnumerable<ubigeo> ListarDistritos(ubigeo ubigeo)
        {

            var response = new List<ubigeo>();

            try
            {
                response = _ventaRepository.ListarDistritos(ubigeo).ToList();

            }
            catch (Exception ex)
            {
                ex.WriteLogExeption();
            }
            return response;
        }
        #endregion

        #region INSERTAR
        public TransactionEntityResponse<venta_registrar> VentaElectronicaInsert(TransactionEntityRequest<venta_registrar> entidad)
        {
            var response = new TransactionEntityResponse<venta_registrar>();

            var validaMgs = _ventaValidacion.VentaElectronicaValidaInsertar(entidad.Data);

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
                    //Verifica si tiene un ID_PEDIDO asignado
                    var actualizarPedido = true;

                    entidad.Data.Pedido.USUARIO_CREACION = entidad.UsuarioId;
                    entidad.Data.Pedido.ID_EMPLEADO_SUCURSAL = entidad.Data.ID_EMPLEADO_SUCURSAL;
                    entidad.Data.Pedido.UBIGEO = entidad.Data.UBIGEO;

                    if (string.IsNullOrEmpty(entidad.Data.Pedido.ID_PEDIDO))
                    {
                        entidad.Data.Pedido.ID_PEDIDO = entidad.Data.ID_INSERT;
                        
                        var insert = _pedidoRepository.Dar(new pedido() { ID_PEDIDO = entidad.Data.ID_INSERT });
                        if (insert == null)
                        {
                            //var idGenerado = $"{DateTime.Now:yyyyMMddHHmmss}{Guid.NewGuid().ToString("N").ToUpper().Substring(0, 10)}";
                           
                            //1. INSERTAR PEDIDO
                            entidad.Data.Pedido.NUMERO_PEDIDO = _pedidoRepository.Insertar(entidad.Data.Pedido);
                            response.StateResult = !string.IsNullOrEmpty(entidad.Data.Pedido.NUMERO_PEDIDO);
                        }
                        //else
                        //{
                        //    entidad.Data.Pedido.ID_PEDIDO = entidad.Data.ID_INSERT;
                        //    entidad.Data.Pedido.USUARIO_CREACION = entidad.UsuarioId;
                        //    //2. ACTUALIZAR PEDIDO
                        //    response.StateResult = _pedidoRepository.Actualizar(entidad.Data.Pedido);


                        //}


                    }
                    
                    if(actualizarPedido)
                    {
                        var articulosRegistrados = _pedidoDetalleRepository.Listar(new pedido() { ID_PEDIDO = entidad.Data.Pedido.ID_PEDIDO }).ToList();
                        response.StateResult = _pedidoRepository.Actualizar(entidad.Data.Pedido);

                        //Retornamos el stock de los registros guardados
                        if (response.StateResult)
                        {
                            if (articulosRegistrados.Any())
                            {
                                foreach (var articulo in articulosRegistrados)
                                {
                                    articulo.ID_SUCURSAL = entidad.Data.ID_SUCURSAL;
                                    articulo.USUARIO_CREACION = entidad.UsuarioId;
                                    response.StateResult = _pedidoDetalleRepository.DevolverStock(articulo);

                                    if (!response.StateResult)
                                    {

                                        if (response.Messages == null)
                                            response.Messages = new List<string>();

                                        response.StateResult = false;
                                        response.Messages.Add("Ocurrió un error al retornar el stock");
                                        break;
                                    }
                                }
                            }


                        }
                    }


                    //2. INSERTAR PEDIDO DETALLE Y ACTUALIZA STOCK ARTICULO
                    #region PEDIDO DETALLE Y STOCK ARTICULO
                    if (response.StateResult)
                    {
                        var numItem = 1;
                        foreach (var item in entidad.Data.PedidoDetalle)
                        {
                            item.ID_PEDIDO_DETALLE = $"{numItem}{DateTime.Now:yyyyMMddHHmmssfff}";
                            item.ID_PEDIDO = entidad.Data.Pedido.ID_PEDIDO;
                            item.ID_SUCURSAL = entidad.Data.Pedido.ID_SUCURSAL;
                            item.USUARIO_CREACION = entidad.UsuarioId;
                            item.ESTADO_PEDIDO = entidad.Data.Pedido.ESTADO_PEDIDO;
                            item.ORDEN = numItem;

                            var stockDevuelto = _pedidoDetalleRepository.Insertar(item);

                            if (stockDevuelto < 0)
                            {
                                if (response.Messages == null)
                                    response.Messages = new List<string>();

                                response.StateResult = false;
                                response.Messages.Add($"No existe la cantidad suficiente para el articulo con código {item.CODIGO}. Vuelva a consultar el stock del artículo");
                                break;
                            }
                            numItem++;
                        }
                    }
                    #endregion

                    //3. INSERTA VENTA
                    #region VENTA
                    if (response.StateResult)
                    {
                        //ver como se van a generar la SERIE Y  NUMERO DE COMPROBANTE
                        entidad.Data.ESTADO_PAGO = Dominio.Enumerados.EstadoPago.CANCELADO;
                        if (entidad.Data.ID_TIPO_VENTA == Dominio.Enumerados.TipoVenta.CREDITO)
                        {
                            //entidad.Data.ESTADO_PAGO = entidad.Data.TOTAL_PAGADO < entidad.Data.TOTAL_VENTA ?
                            //                            Dominio.Enumerados.EstadoPago.POR_CANCELAR :
                            //                            Dominio.Enumerados.EstadoPago.CANCELADO;
                            if (entidad.Data.TOTAL_PAGADO < entidad.Data.TOTAL_VENTA)
                            {
                                entidad.Data.ESTADO_PAGO = Dominio.Enumerados.EstadoPago.POR_CANCELAR;
                                entidad.Data.FECHA_PAGO = null;
                            }
                            else
                            {
                                entidad.Data.ESTADO_PAGO = Dominio.Enumerados.EstadoPago.CANCELADO;
                                entidad.Data.FECHA_PAGO = entidad.Data.FECHA_VENTA;
                            }
                        }

                        entidad.Data.ID_VENTA = entidad.Data.Pedido.ID_PEDIDO;
                        entidad.Data.ID_PEDIDO = entidad.Data.Pedido.ID_PEDIDO;
                        entidad.Data.USUARIO_CREACION = entidad.UsuarioId;
                        var correlativoVenta = _ventaRepository.Insertar(entidad.Data);

                        if (!string.IsNullOrEmpty(correlativoVenta.SERIE_COMPROBANTE) &&
                            !string.IsNullOrEmpty(correlativoVenta.NUMERO_COMPROBANTE))
                        {
                            entidad.Data.SERIE_COMPROBANTE = correlativoVenta.SERIE_COMPROBANTE;
                            entidad.Data.NUMERO_COMPROBANTE = correlativoVenta.NUMERO_COMPROBANTE;
                        }
                        else
                        {
                            response.StateResult = false;
                        }
                    }
                    #endregion

                    //3. INSERTA VENTA FORMA DE PAGO
                    #region FORMA PAGO
                    if (response.StateResult)
                    {
                        //var nroPago = 1;
                        var devolucion = entidad.Data.DEVOLUCION;
                        foreach (var item in entidad.Data.FormasPago)
                        {
                            item.ID_VENTA = entidad.Data.ID_VENTA;
                            //item.NRO_PAGO = nroPago;
                            item.FECHA = entidad.Data.FECHA_VENTA.Value.Date;
                            item.USUARIO_CREACION = entidad.UsuarioId;
                            item.ID_BANCO = (item.ID_TIPO_FORMA_PAGO == TipoFormaPago.EFECTIVO ? null : item.ID_BANCO);

                            //DEVOLUCION
                            if (devolucion > 0 && item.ID_TIPO_FORMA_PAGO == TipoFormaPago.EFECTIVO)
                            {
                                item.MONTO = item.MONTO >= devolucion ? item.MONTO - devolucion : 0;
                                devolucion = devolucion - item.MONTO;
                            }


                            response.StateResult = _ventaFormaPagoRepository.Insertar(item) > 0;
                            //nroPago++;

                            if (!response.StateResult)
                            {
                                break;
                            }
                        }
                    }
                    #endregion

                    //7.INSERTAR FLUJO CAJA
                    #region REGISTRAR MOVIMIENTO CAJA
                    if (response.StateResult)
                    {
                        //var tipoOperacion = entidad.Data.ID_TIPO_VENTA == Dominio.Enumerados.TipoVenta.CREDITO ? TipoOperacion.PAGO_VENTA_CREDITO : TipoOperacion.VENTA;

                        var flujoCaja = new flujo_caja();
                        flujoCaja.ID_FLUJO_CAJA = DateTime.Now.ToString("yyMMddHHmmssfff");
                        flujoCaja.ID_SUCURSAL = entidad.Data.ID_SUCURSAL;
                        //flujoCaja.ID_TIPO_OPERACION = tipoOperacion;
                        flujoCaja.ID_OPERACION = entidad.Data.ID_VENTA;
                        flujoCaja.FECHA_CAJA = entidad.Data.FECHA_VENTA.Value.Date;
                        flujoCaja.DESCRIPCION = "Venta Electronica. Nro :" + entidad.Data.SERIE_COMPROBANTE + "-" + entidad.Data.NUMERO_COMPROBANTE;
                        flujoCaja.MONTO_ENTRADA = entidad.Data.TOTAL_PAGADO;//entidad.Data.TOTAL_PAGADO - entidad.Data.DEVOLUCION;
                        flujoCaja.MONTO_SALIDA = 0;
                        flujoCaja.USUARIO_REGISTRO = entidad.UsuarioId;
                        if (entidad.Data.ID_TIPO_VENTA == Dominio.Enumerados.TipoVenta.CREDITO)
                        {
                            flujoCaja.ID_TIPO_OPERACION = TipoOperacion.PAGO_VENTA_CREDITO;
                            flujoCaja.NRO_PAGO = 1;
                        }
                        else
                        {
                            flujoCaja.ID_TIPO_OPERACION = TipoOperacion.VENTA;
                        }

                        response.StateResult = _flujoCajaRepository.Insertar(flujoCaja);
                        entidad.Data.ID_FLUJO_CAJA = flujoCaja.ID_FLUJO_CAJA;
                    }
                    #endregion

                    if (response.StateResult)
                    {
                        transaction.Complete();
                        response.Data = new venta_registrar();
                        response.Data = entidad.Data;

                    }




                }
                if (response.StateResult)
                {
                    #region FACTURADOR SUNAT

                    ////PROCEDIMIENTO A LOS ARCHIVOS CON EL FACTURADOR SUNAT
                    var tipoComprobanteSunat = entidad.Data.ID_TIPO_COMPROBANTE_VENTA == TipoComprobanteVenta.BOLETA_ELECTRONICA ?
                                                TipoComprobanteSunat.BOLETA : TipoComprobanteSunat.FACTURA;
                    var facturadorSunat = new facturador_sunat()
                    {
                        NUM_RUC = entidad.Data.RUC_SUCURSAL,
                        TIP_DOCU = tipoComprobanteSunat,
                        NUM_DOCU = string.Format("{0}-{1}", entidad.Data.SERIE_COMPROBANTE, entidad.Data.NUMERO_COMPROBANTE),
                        FEC_CARG = DateTime.Now.ToString("dd/MM/yyyy"),
                        //FEC_GENE = DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss"),
                        DES_OBSE = "-",
                        NOM_ARCH = string.Format("{0}-{1}-{2}-{3}", entidad.Data.RUC_SUCURSAL, tipoComprobanteSunat, entidad.Data.SERIE_COMPROBANTE, entidad.Data.NUMERO_COMPROBANTE),
                        IND_SITU = FacturadorSunatSituacion.POR_GENERAR_XML,
                        TIP_ARCH = "TXT",
                        FIRM_DIGITAL = "-"
                    };


                    ////**************ARCHIVOS PLANOS FACTURADOR SUNAT****************
                    _ventaRepository.GenerarArchivoPlano(entidad.Data);
                    _ventaRepository.GenerarRegistroFacturadorSunatBoleta(facturadorSunat);
                    ////**************GENERAR ARCHIVO XML FIRMADO****************
                    var xmlGenerado = _ventaRepository.GenerarXmlFirmadoFacturadorSunat(new SunatGenerarXmlRequest()
                    {
                        num_docu = facturadorSunat.NUM_DOCU,
                        num_ruc = facturadorSunat.NUM_RUC,
                        tip_docu = facturadorSunat.TIP_DOCU,
                    });

                    if (xmlGenerado.validacion == SunatValidacionResponse.EXITO)
                    {
                        var comprobante = xmlGenerado.listaBandejaFacturador.FirstOrDefault(x => x.num_docu == $"{entidad.Data.SERIE_COMPROBANTE}-{entidad.Data.NUMERO_COMPROBANTE}");
                        if (comprobante != null)
                        {
                            _ventaRepository.ActualizarEstadoSunat(new venta()
                            {
                                ID_VENTA = entidad.Data.ID_VENTA,
                                ESTADO_SUNAT = comprobante.ind_situ,//EstadoSunat.XML_GENERADO,
                                FECHA_GENERACION_SUNAT = DateTime.Now,
                            });
                            _ventaRepository.GenerarCodigoQr(facturadorSunat);
                        }


                    }
                    else
                    {
                        response.Message = "No se pudo generar el XML del comprobante. Comuniquese con el administrador";
                    };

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

        public TransactionEntityResponse<venta_registrar> VentaManualInsert(TransactionEntityRequest<venta_registrar> entidad)
        {
            var response = new TransactionEntityResponse<venta_registrar>();
            var validaMgs = _ventaValidacion.VentaElectronicaValidaInsertar(entidad.Data);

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
                    if (string.IsNullOrEmpty(entidad.Data.Pedido.ID_PEDIDO))
                    {
                        var insert = _pedidoRepository.Dar(new pedido() { ID_PEDIDO = entidad.Data.ID_INSERT });
                        if (insert == null)
                        {
                            //var idGenerado = string.Format("{0}{1}", DateTime.Now.ToString("yyyyMMddHHmmss"), Guid.NewGuid().ToString("N").ToUpper().Substring(0, 10));
                            entidad.Data.Pedido.ID_PEDIDO = entidad.Data.ID_INSERT;
                            //entidad.Data.Pedido.NUMERO_PEDIDO = string.Format("{0}-{1}", DateTime.Now.ToString("yyMMdd"), DateTime.Now.ToString("HHmmss"));
                            entidad.Data.Pedido.USUARIO_CREACION = entidad.UsuarioId;
                            entidad.Data.Pedido.ID_EMPLEADO_SUCURSAL = entidad.Data.ID_EMPLEADO_SUCURSAL;
                            entidad.Data.Pedido.UBIGEO = entidad.Data.UBIGEO;
                            //1. INSERTAR PEDIDO
                            //response.StateResult = _pedidoRepository.Insertar(entidad.Data.Pedido);
                            entidad.Data.Pedido.NUMERO_PEDIDO = _pedidoRepository.Insertar(entidad.Data.Pedido);
                            response.StateResult = !string.IsNullOrEmpty(entidad.Data.Pedido.NUMERO_PEDIDO);
                        }
                        else
                        {
                            entidad.Data.Pedido.ID_PEDIDO = entidad.Data.ID_INSERT;
                            entidad.Data.Pedido.USUARIO_CREACION = entidad.UsuarioId;
                            //2. ACTUALIZAR PEDIDO
                            response.StateResult = _pedidoRepository.Actualizar(entidad.Data.Pedido);

                        }

                    }
                    else
                    {
                        entidad.Data.Pedido.USUARIO_CREACION = entidad.UsuarioId;
                        response.StateResult = _pedidoRepository.Actualizar(entidad.Data.Pedido);

                    }

                    //2. INSERTAR PEDIDO DETALLE Y ACTUALIZA STOCK ARTICULO
                    //ID_PEDIDO_DETALLE- generar esto en el cliente
                    #region PEDIDO DETALLE Y STOCK ARTICULO
                    var numItem = 1;
                    if (response.StateResult)
                    {
                        foreach (var item in entidad.Data.PedidoDetalle)
                        {
                            item.ID_PEDIDO_DETALLE = string.Format("{0}{1}", numItem, DateTime.Now.ToString("yyyyMMddHHmmss"));
                            item.ID_PEDIDO = entidad.Data.Pedido.ID_PEDIDO;
                            item.ID_SUCURSAL = entidad.Data.Pedido.ID_SUCURSAL;
                            item.USUARIO_CREACION = entidad.UsuarioId;
                            item.ESTADO_PEDIDO = entidad.Data.Pedido.ESTADO_PEDIDO;
                            item.ORDEN = numItem;

                            var stockDevuelto = _pedidoDetalleRepository.Insertar(item);

                            if (stockDevuelto < 0)
                            {
                                if (response.Messages == null)
                                    response.Messages = new List<string>();

                                response.StateResult = false;
                                response.Messages.Add($"No existe la cantidad suficiente para el articulo con código {item.CODIGO}. Vuelva a consultar el stock del artículo");
                                break;
                            }
                            numItem++;
                        }
                    }
                    #endregion

                    //3. INSERTA VENTA
                    #region VENTA
                    if (response.StateResult)
                    {
                        entidad.Data.ESTADO_PAGO = Dominio.Enumerados.EstadoPago.CANCELADO;
                        if (entidad.Data.ID_TIPO_VENTA == Dominio.Enumerados.TipoVenta.CREDITO)
                        {
                            //entidad.Data.ESTADO_PAGO = entidad.Data.TOTAL_PAGADO < entidad.Data.TOTAL_VENTA ?
                            //                            Dominio.Enumerados.EstadoPago.POR_CANCELAR : Dominio.Enumerados.EstadoPago.CANCELADO;
                            if (entidad.Data.TOTAL_PAGADO < entidad.Data.TOTAL_VENTA)
                            {
                                entidad.Data.ESTADO_PAGO = Dominio.Enumerados.EstadoPago.POR_CANCELAR;
                                entidad.Data.FECHA_PAGO = null;
                            }
                            else
                            {
                                entidad.Data.ESTADO_PAGO = Dominio.Enumerados.EstadoPago.CANCELADO;
                                entidad.Data.FECHA_PAGO = entidad.Data.FECHA_VENTA;
                            }
                        }

                        entidad.Data.ID_VENTA = entidad.Data.Pedido.ID_PEDIDO;
                        entidad.Data.ID_PEDIDO = entidad.Data.Pedido.ID_PEDIDO;
                        entidad.Data.USUARIO_CREACION = entidad.UsuarioId;
                        response.StateResult = _ventaRepository.InsertarManual(entidad.Data);
                    }
                    #endregion

                    //3. INSERTA VENTA FORMA DE PAGO
                    #region FORMA PAGO
                    if (response.StateResult)
                    {
                        //var nroPago = 1;
                        foreach (var item in entidad.Data.FormasPago)
                        {
                            item.ID_VENTA = entidad.Data.ID_VENTA;
                            //item.NRO_PAGO = nroPago;
                            item.FECHA = entidad.Data.FECHA_VENTA.Value.Date;
                            item.USUARIO_CREACION = entidad.UsuarioId;
                            response.StateResult = _ventaFormaPagoRepository.Insertar(item) > 0;
                            //nroPago++;

                            if (!response.StateResult)
                            {
                                break;
                            }
                        }
                    }
                    #endregion

                    //7.INSERTAR FLUJO CAJA
                    #region REGISTRAR MOVIMIENTO CAJA
                    if (response.StateResult)
                    {
                        //var tipoOperacion = entidad.Data.ID_TIPO_VENTA == Dominio.Enumerados.TipoVenta.CREDITO ? TipoOperacion.PAGO_VENTA_CREDITO : TipoOperacion.VENTA;

                        var flujoCaja = new flujo_caja();
                        flujoCaja.ID_FLUJO_CAJA = DateTime.Now.ToString("yyMMddHHmmssfff");
                        flujoCaja.ID_SUCURSAL = entidad.Data.ID_SUCURSAL;
                        //flujoCaja.ID_TIPO_OPERACION = tipoOperacion;
                        flujoCaja.ID_OPERACION = entidad.Data.ID_VENTA;
                        flujoCaja.FECHA_CAJA = entidad.Data.FECHA_VENTA.Value.Date;
                        flujoCaja.DESCRIPCION = "Venta Manual. Nro :" + entidad.Data.SERIE_COMPROBANTE + "-" + entidad.Data.NUMERO_COMPROBANTE;
                        flujoCaja.MONTO_ENTRADA = entidad.Data.TOTAL_PAGADO - entidad.Data.DEVOLUCION;
                        flujoCaja.MONTO_SALIDA = 0;
                        flujoCaja.USUARIO_REGISTRO = entidad.UsuarioId;
                        if (entidad.Data.ID_TIPO_VENTA == Dominio.Enumerados.TipoVenta.CREDITO)
                        {
                            flujoCaja.ID_TIPO_OPERACION = TipoOperacion.PAGO_VENTA_CREDITO;
                            flujoCaja.NRO_PAGO = 1;
                        }
                        else
                        {
                            flujoCaja.ID_TIPO_OPERACION = TipoOperacion.VENTA;
                        }

                        response.StateResult = _flujoCajaRepository.Insertar(flujoCaja);
                        entidad.Data.ID_FLUJO_CAJA = flujoCaja.ID_FLUJO_CAJA;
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
        #endregion

        #region FACTURADOR SUNAT
        public ResultEntityResponse<facturador_sunat> GetDatosFacturadorSunat(facturador_sunat entidad)
        {
            var response = new ResultEntityResponse<facturador_sunat>();
            try
            {
                response.Data = _ventaRepository.GetDatosFacturadorSunatDataBase(entidad);

            }
            catch (Exception ex)
            {
                response.SetError();
                ex.WriteLogExeption();
            }
            return response;
        }
        public ResultEntityResponse<bool> VerificarXmlGeneradoFacturadorSunat(facturador_sunat entidad)
        {
            var response = new ResultEntityResponse<bool>() { Data = false };
            try
            {


                for (int i = 1; i <= 5; i++)
                {
                    System.Threading.Thread.Sleep(2000);
                    var datos = _ventaRepository.GetDatosFacturadorSunatDataBase(entidad);
                    if (datos.IND_SITU != "01")
                    {
                        response.Data = true;
                        break;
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

        #region IMPRIMIR
        public ResultEntityResponse<boleta_venta> GetDatosImprimir(string idVenta)
        {
            var response = new ResultEntityResponse<boleta_venta>();
            try
            {
                var cabecera = _ventaRepository.VentaCabeceraAsync(idVenta);
                var detalle = _ventaRepository.VentaDetalleAsync(idVenta);
                Task.WhenAll(cabecera, detalle);

                response.Data.Cabecera = cabecera.Result;
                response.Data.Detalle = detalle.Result;

                if (!string.IsNullOrEmpty(response.Data.Cabecera.ID_TIPO_COMPROBANTE_SUNAT))
                {
                    var fileName = string.Format("{0}-{1}-{2}-{3}", response.Data.Cabecera.RUC, response.Data.Cabecera.ID_TIPO_COMPROBANTE_SUNAT, response.Data.Cabecera.SERIE_COMPROBANTE, response.Data.Cabecera.NUMERO_COMPROBANTE);
                    var fileHashPath = string.Format("{0}.txt", Path.Combine(Configuracion.GetCodigoHashPathFile, fileName));

                    var fileXml = string.Format("{0}.zip", Path.Combine(Configuracion.GetXmlFirmadoEnvioPathFile, fileName));
                    if (!File.Exists(fileXml))
                    {
                        //response.Message = "Aún no se ha generado el archivo XML y Emviado a SUNAT <br/><a href=" + Configuracion.GetSunatHost + "/FacturadorSunat/index.htm" + " target='_blank'>Facturador SUNAT</a>";
                        response.Message = "Aún no se ha generado el archivo XML en el Facturador SUNAT";
                        throw new Exception("Aún no se ha generado el archivo XML en el Facturador SUNAT");
                    }

                    if (!File.Exists(fileHashPath))
                    {
                        _ventaRepository.GenerarCodigoQr(new facturador_sunat()
                        {
                            TIP_DOCU = response.Data.Cabecera.ID_TIPO_COMPROBANTE_SUNAT,
                            NOM_ARCH = fileName
                        });
                    }
                    //HASH
                    response.Data.Cabecera.CodigoHash = System.IO.File.ReadAllText(fileHashPath);
                    //CODIGO BARRAS
                    var fileImage = string.Format("{0}.jpeg", Path.Combine(Configuracion.GetCodigoQrPathFile, fileName));
                    byte[] imageArray = System.IO.File.ReadAllBytes(fileImage);
                    response.Data.Cabecera.CodigoBarra = Convert.ToBase64String(imageArray);
                }

                //response.Data.Detalle = _ventaRepository.VentaDetalle(idVenta);



            }
            catch (Exception ex)
            {
                response.SetError();
                ex.WriteLogExeption();
            }
            return response;
        }
        public byte[] GenerarCodigoQr(facturador_sunat comprobante)
        {
            byte[] response = null;
            try
            {
                response = _ventaRepository.GenerarCodigoQr(comprobante);

            }
            catch (Exception ex)
            {
                ex.WriteLogExeption();
            }
            return response;
        }
        public byte[] GenerarCodigoPdf417(facturador_sunat comprobante)
        {
            byte[] response = null;
            try
            {
                response = _ventaRepository.GenerarCodigoPdf147(comprobante);

            }
            catch (Exception ex)
            {
                ex.WriteLogExeption();
            }
            return response;
        }

        public ResultEntityResponse<KeyValuePair<string, byte[]>> GetVentaImprimirExcel(string idVenta)
        {
            var response = new ResultEntityResponse<KeyValuePair<string, byte[]>>();
            try
            {
                var cabecera = _ventaRepository.VentaCabeceraAsync(idVenta);
                var detalle = _ventaRepository.VentaDetalleAsync(idVenta);
                Task.WhenAll(cabecera, detalle);

                var CabeceraResult = cabecera.Result;
                var DetalleResult = detalle.Result;

                var pathFileTemplate = Configuracion.GetVentaTemplateExcel;
                using (StreamReader file = new StreamReader(pathFileTemplate))
                {
                    var result = _ventaRepository.VentaExcelByte(CabeceraResult, DetalleResult, file.BaseStream);
                    response.Data = new KeyValuePair<string, byte[]>($"{CabeceraResult.SERIE_COMPROBANTE}-{CabeceraResult.NUMERO_COMPROBANTE}", result);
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

        //public ResultEntityResponse<IEnumerable<comision_vendedor>> ListarComisionVendedor(comision_vendedor entidad)
        //{
        //    var response = new ResultEntityResponse<IEnumerable<comision_vendedor>>();
        //    try
        //    {
        //        response = _ventaRepository.ListarComisionVendedor(entidad);
        //    }
        //    catch (Exception ex)
        //    {
        //        response.SetError();
        //        ex.WriteLogExeption();
        //    }
        //    return response;
        //}
        //public ResultEntityResponse<IEnumerable<comision_vendedor>> ListarComisionVendedorDetalle(comision_vendedor entidad)
        //{
        //    var response = new ResultEntityResponse<IEnumerable<comision_vendedor>>();
        //    try
        //    {
        //        response = _ventaRepository.ListarComisionVendedorDetalle(entidad);
        //    }
        //    catch (Exception ex)
        //    {
        //        response.SetError();
        //        ex.WriteLogExeption();
        //    }
        //    return response;
        //}
    }
}

