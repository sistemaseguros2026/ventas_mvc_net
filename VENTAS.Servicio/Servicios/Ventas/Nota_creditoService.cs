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
using System.IO;

namespace VENTAS.Servicio.Servicios
{
    public class Nota_creditoService : INota_creditoService
    {

        private INota_creditoRepository _nota_creditoRepository;
        private IArticuloRepository _articuloRepository;
        private IFlujo_cajaRepository _flujoCajaRepository;
        private IVentaRepository _ventaRepository;

        public Nota_creditoService(INota_creditoRepository nota_creditoRepository,
            IArticuloRepository articuloRepository,
            IFlujo_cajaRepository flujoCajaRepository,
            IVentaRepository ventaRepository)
        {
            _nota_creditoRepository = nota_creditoRepository;
            _articuloRepository = articuloRepository;
            _flujoCajaRepository = flujoCajaRepository;
            _ventaRepository = ventaRepository;
        }

        public PaginadoResponse<nota_credito_listar> ListarPaginado(PaginadoRequest<nota_credito_filtro> filtro)
        {
            var response = new PaginadoResponse<nota_credito_listar>();
            try
            {
                response = _nota_creditoRepository.ListarPaginado(filtro);
            }
            catch (Exception ex)
            {
                response.SetError();
                ex.WriteLogExeption();
            }
            return response;
        }
        public ResultEntityResponse<venta_listar> ObtenerVenta(nota_credito_filtro data)
        {
            var response = new ResultEntityResponse<venta_listar>();
            try
            {
                response.Data = _nota_creditoRepository.ObtenerVenta(data);

            }
            catch (Exception ex)
            {
                response.SetError();
                ex.WriteLogExeption();
            }
            return response;
        }
        public ResultEntityResponse<venta_listar> ObtenerVentaDetalle(venta entidad)
        {
            var response = new ResultEntityResponse<venta_listar>();
            try
            {
                response.Data.PedidoDetalle = _nota_creditoRepository.ObtenerVentaDetalle(entidad);
            }
            catch (Exception ex)
            {
                response.SetError();
                ex.WriteLogExeption();
            }
            return response;
        }

        public TransactionEntityResponse<nota_credito_registrar> NotaCreditoElectronicaInsert(TransactionEntityRequest<nota_credito_registrar> entidad)
        {
            var response = new TransactionEntityResponse<nota_credito_registrar>() { StateResult = true };
            //0. VALIDAMOS LOS CAMBIOS
            var valido = InsertValida(entidad.Data);
            if (valido.Any())
            {
                response.Messages = valido;
                response.StateResult = false;
                response.StateError = true;

                return response;
            }
            try
            {
                //OBTENEMOS EL DETALLE DE LA VENTA o ULTIMA NOTA DE CREDITO
                //var ventaDetalle = _nota_creditoRepository.ObtenerVentaDetalle(new venta() { ID_VENTA = entidad.Data.ID_VENTA });

                using (var transaction = new TransactionScope())
                {
                    #region NOTA CREDITO
                    if (response.StateResult)
                    {
                        var idGenerado = $"{DateTime.Now:yyyyMMddHHmmss}{Guid.NewGuid().ToString("N").ToUpper().Substring(0, 10)}";

                        //1. INSERTAMOS NOTA DE CREDITO
                        entidad.Data.ID_NOTA_CREDITO = idGenerado;
                        entidad.Data.FECHA_EMISION = DateTime.Now;
                        entidad.Data.USUARIO_CREACION = entidad.UsuarioId;
                        var correlativo = _nota_creditoRepository.Insertar(entidad.Data);

                        if (!string.IsNullOrEmpty(correlativo.SERIE_COMPROBANTE) &&
                            !string.IsNullOrEmpty(correlativo.NUMERO_COMPROBANTE))
                        {
                            entidad.Data.SERIE_COMPROBANTE = correlativo.SERIE_COMPROBANTE;
                            entidad.Data.NUMERO_COMPROBANTE = correlativo.NUMERO_COMPROBANTE;
                        }
                        else
                        {
                            response.StateResult = false;
                        }

                        //2. INSERTAMOS DETALLE DE LA NOTA DE CREDITO
                        if (response.StateResult)
                        {
                            var numItem = 1;
                            #region DETALLE
                            foreach (var item in entidad.Data.Detalle)
                            {
                                item.ID_NOTA_CREDITO_DETALLE = $"{numItem}{DateTime.Now:yyyyMMddHHmmssfff}";
                                item.ID_NOTA_CREDITO = entidad.Data.ID_NOTA_CREDITO;
                                item.ID_SUCURSAL = entidad.Data.ID_SUCURSAL;
                                item.USUARIO_CREACION = entidad.UsuarioId;

                                response.StateResult = _nota_creditoRepository.InsertarDetalle(item);

                                if (!response.StateResult)
                                {
                                    break;
                                }

                                #region STOCK

                                if (entidad.Data.ID_TIPO_MOTIVO_SUSTENTO == MotivoSustento.ANULACION_OPERACION ||
                                    entidad.Data.ID_TIPO_MOTIVO_SUSTENTO == MotivoSustento.ANULACION_ERROR_RUC ||
                                    entidad.Data.ID_TIPO_MOTIVO_SUSTENTO == MotivoSustento.DEVOLUCION_ITEM)
                                {
                                    //var cantidadDevolucion = 0;
                                    //if (entidad.Data.ID_TIPO_MOTIVO_SUSTENTO == MotivoSustento.DEVOLUCION_ITEM)
                                    //{
                                    //    cantidadDevolucion = item?.CANTIDAD ?? 0;
                                    //}

                                    var stock = new articulo_stock()
                                    {
                                        ID_ARTICULO_STOCK = item.ID_NOTA_CREDITO_DETALLE,
                                        ID_SUCURSAL = entidad.Data.ID_SUCURSAL,
                                        ID_ARTICULO = (int)item.ID_ARTICULO,
                                        STOCK_TOTAL = item?.CANTIDAD ?? 0,//ventaItem.CANTIDAD - cantidadDevolucion,
                                        OPERACION = "NOTA CREDITO",
                                        ID_OPERACION = item.ID_NOTA_CREDITO,
                                        CODIGO_TRIBUTO_IGV = item.CODIGO_TRIBUTO_IGV
                                    };

                                    var stockResponse = _articuloRepository.ActualizarStockIngreso(new TransactionEntityRequest<articulo_stock>()
                                    {
                                        Data = stock,
                                        UsuarioId = entidad.UsuarioId

                                    });

                                    if (!stockResponse.StateResult)
                                    {
                                        response.StateResult = false;
                                        break;
                                    }
                                }

                                #endregion

                                numItem++;
                            }
                            
                            #endregion

                        }

                        //3.FLUJO DE CAJA
                        #region REGISTRAR MOVIMIENTO CAJA

                        if (response.StateResult &&
                            entidad.Data.ID_TIPO_VENTA != TipoVenta.CREDITO &&
                            (entidad.Data.ID_TIPO_MOTIVO_SUSTENTO == MotivoSustento.DEVOLUCION_ITEM ||
                            entidad.Data.ID_TIPO_MOTIVO_SUSTENTO == MotivoSustento.DESCUENTO_GLOBAL ||
                             entidad.Data.ID_TIPO_MOTIVO_SUSTENTO == MotivoSustento.DESCUENTO_ITEM))
                        {


                            var flujoCaja = new flujo_caja();
                            flujoCaja.ID_FLUJO_CAJA = DateTime.Now.ToString("yyMMddHHmmssfff");
                            flujoCaja.ID_SUCURSAL = entidad.Data.ID_SUCURSAL;

                            flujoCaja.ID_OPERACION = entidad.Data.ID_NOTA_CREDITO;
                            flujoCaja.FECHA_CAJA = entidad.Data.FECHA_EMISION.Date;
                            flujoCaja.DESCRIPCION = "Nota de Crédito. Nro :" + entidad.Data.SERIE_COMPROBANTE + "-" + entidad.Data.NUMERO_COMPROBANTE;
                            flujoCaja.MONTO_ENTRADA = 0;
                            flujoCaja.MONTO_SALIDA = entidad.Data.TOTAL_VENTA; //entidad.Data.TOTAL_VENTA_ACTUAL - entidad.Data.TOTAL_VENTA;
                            flujoCaja.USUARIO_REGISTRO = entidad.UsuarioId;

                            //if (entidad.Data.ID_TIPO_MOTIVO_SUSTENTO == MotivoSustento.ANULACION_OPERACION ||
                            //    entidad.Data.ID_TIPO_MOTIVO_SUSTENTO == MotivoSustento.ANULACION_ERROR_RUC)
                            //{
                            //    flujoCaja.ID_TIPO_OPERACION = TipoOperacionNotaCredito.ANULACION_OPERACION;
                            //}
                            //else 
                            if (entidad.Data.ID_TIPO_MOTIVO_SUSTENTO == MotivoSustento.DEVOLUCION_ITEM)
                            {
                                flujoCaja.ID_TIPO_OPERACION = TipoOperacion.DEVOLUCION_ITEM;
                            }
                            else if (entidad.Data.ID_TIPO_MOTIVO_SUSTENTO == MotivoSustento.DESCUENTO_ITEM)
                            {
                                flujoCaja.ID_TIPO_OPERACION = TipoOperacion.DESCUENTO_ITEM;
                            }
                            else if (entidad.Data.ID_TIPO_MOTIVO_SUSTENTO == MotivoSustento.DESCUENTO_GLOBAL)
                            {
                                flujoCaja.ID_TIPO_OPERACION = TipoOperacion.DESCUENTO_GLOBAL;
                            }


                            response.StateResult = _flujoCajaRepository.Insertar(flujoCaja);

                        }

                        #endregion

                        //COMPLETAMOS LA TRANSACCION
                        if (response.StateResult)
                        {
                            transaction.Complete();
                            response.Data = new nota_credito_registrar();
                            response.Data = entidad.Data;

                        }
                    }
                    #endregion
                }

                if (response.StateResult)
                {
                    #region FACTURADOR SUNAT
                    ////PROCEDIMIENTO A LOS ARCHIVOS CON EL FACTURADOR SUNAT
                    var tipoComprobanteSunat = TipoComprobanteSunat.NOTA_CREDITO;
                    var facturadorSunat = new facturador_sunat()
                    {
                        NUM_RUC = entidad.Data.RUC_SUCURSAL,
                        TIP_DOCU = tipoComprobanteSunat,
                        NUM_DOCU = $"{entidad.Data.SERIE_COMPROBANTE}-{entidad.Data.NUMERO_COMPROBANTE}",
                        FEC_CARG = DateTime.Now.ToString("dd/MM/yyyy"),
                        DES_OBSE = entidad.Data.MOTIVO_SUSTENTO,
                        NOM_ARCH = $"{entidad.Data.RUC_SUCURSAL}-{tipoComprobanteSunat}-{entidad.Data.SERIE_COMPROBANTE}-{entidad.Data.NUMERO_COMPROBANTE}",
                        IND_SITU = FacturadorSunatSituacion.POR_GENERAR_XML,
                        TIP_ARCH = "TXT",
                        FIRM_DIGITAL = "-"
                    };

                    ////**************ARCHIVOS PLANOS FACTURADOR SUNAT****************
                    _nota_creditoRepository.GenerarArchivoPlano(entidad.Data);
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
                            _nota_creditoRepository.ActualizarEstadoSunat(new nota_credito_registrar()
                            {
                                ID_NOTA_CREDITO = entidad.Data.ID_NOTA_CREDITO,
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

        /// <summary>
        /// Sirve para registrar notas de credito anteriores sin afectar stock y caja
        /// </summary>
        /// <param name="entidad"></param>
        /// <returns></returns>
        public TransactionEntityResponse<nota_credito_registrar> NotaCreditoElectronicaInsertTemp(TransactionEntityRequest<nota_credito_registrar> entidad)
        {
            var response = new TransactionEntityResponse<nota_credito_registrar>() { StateResult = true };
            //0. VALIDAMOS LOS CAMBIOS
            var valido = InsertValida(entidad.Data);
            if (valido.Any())
            {
                response.Messages = valido;
                response.StateResult = false;
                response.StateError = true;

                return response;
            }
            try
            {
                //OBTENEMOS EL DETALLE DE LA VENTA o ULTIMA NOTA DE CREDITO
                var ventaDetalle = _nota_creditoRepository.ObtenerVentaDetalle(new venta() { ID_VENTA = entidad.Data.ID_VENTA });

                using (var transaction = new TransactionScope())
                {
                    #region NOTA CREDITO
                    if (response.StateResult)
                    {
                        var idGenerado = $"{DateTime.Now:yyyyMMddHHmmss}{Guid.NewGuid().ToString("N").ToUpper().Substring(0, 10)}";

                        //1. INSERTAMOS NOTA DE CREDITO
                        entidad.Data.ID_NOTA_CREDITO = idGenerado;
                        entidad.Data.FECHA_EMISION = DateTime.Now;
                        entidad.Data.USUARIO_CREACION = entidad.UsuarioId;
                        var correlativo = _nota_creditoRepository.Insertar(entidad.Data);

                        if (!string.IsNullOrEmpty(correlativo.SERIE_COMPROBANTE) &&
                            !string.IsNullOrEmpty(correlativo.NUMERO_COMPROBANTE))
                        {
                            entidad.Data.SERIE_COMPROBANTE = correlativo.SERIE_COMPROBANTE;
                            entidad.Data.NUMERO_COMPROBANTE = correlativo.NUMERO_COMPROBANTE;
                        }
                        else
                        {
                            response.StateResult = false;
                        }

                        //2. INSERTAMOS DETALLE DE LA NOTA DE CREDITO
                        if (response.StateResult)
                        {
                            var numItem = 1;
                            #region DETALLE
                            foreach (var item in entidad.Data.Detalle)
                            {
                                item.ID_NOTA_CREDITO_DETALLE = $"{numItem}{DateTime.Now:yyyyMMddHHmmssfff}";
                                item.ID_NOTA_CREDITO = entidad.Data.ID_NOTA_CREDITO;
                                item.ID_SUCURSAL = entidad.Data.ID_SUCURSAL;
                                item.USUARIO_CREACION = entidad.UsuarioId;

                                response.StateResult = _nota_creditoRepository.InsertarDetalle(item);

                                if (!response.StateResult)
                                {
                                    break;
                                }
                               
                                numItem++;
                            }

                            #endregion

                        }

                       
                        //COMPLETAMOS LA TRANSACCION
                        if (response.StateResult)
                        {
                            transaction.Complete();
                            response.Data = new nota_credito_registrar();
                            response.Data = entidad.Data;

                        }
                    }
                    #endregion
                }

                if (response.StateResult)
                {
                    #region FACTURADOR SUNAT
                    ////PROCEDIMIENTO A LOS ARCHIVOS CON EL FACTURADOR SUNAT
                    var tipoComprobanteSunat = TipoComprobanteSunat.NOTA_CREDITO;
                    var facturadorSunat = new facturador_sunat()
                    {
                        NUM_RUC = entidad.Data.RUC_SUCURSAL,
                        TIP_DOCU = tipoComprobanteSunat,
                        NUM_DOCU = $"{entidad.Data.SERIE_COMPROBANTE}-{entidad.Data.NUMERO_COMPROBANTE}",
                        FEC_CARG = DateTime.Now.ToString("dd/MM/yyyy"),
                        DES_OBSE = entidad.Data.MOTIVO_SUSTENTO,
                        NOM_ARCH = $"{entidad.Data.RUC_SUCURSAL}-{tipoComprobanteSunat}-{entidad.Data.SERIE_COMPROBANTE}-{entidad.Data.NUMERO_COMPROBANTE}",
                        IND_SITU = FacturadorSunatSituacion.POR_GENERAR_XML,
                        TIP_ARCH = "TXT",
                        FIRM_DIGITAL = "-"
                    };

                    ////**************ARCHIVOS PLANOS FACTURADOR SUNAT****************
                    _nota_creditoRepository.GenerarArchivoPlano(entidad.Data);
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
                            _nota_creditoRepository.ActualizarEstadoSunat(new nota_credito_registrar()
                            {
                                ID_NOTA_CREDITO = entidad.Data.ID_NOTA_CREDITO,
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

        #region VALIDAR

        private List<string> InsertValida(nota_credito_registrar data)
        {
            try
            {
                var result = new List<string>();

                //motivo
                if (string.IsNullOrEmpty(data.MOTIVO_SUSTENTO.Trim()))
                {
                    result.Add("Debe ingresar un motivo de sustento.");
                }

                //POR MOTIVO
                //ANULACION
                if (data.ID_TIPO_MOTIVO_SUSTENTO == MotivoSustento.ANULACION_OPERACION || data.ID_TIPO_MOTIVO_SUSTENTO == MotivoSustento.ANULACION_ERROR_RUC)
                {
                    result = ValidaAnulacionOperacion(data);
                }//DESCUENTO GLOBAL
                else if (data.ID_TIPO_MOTIVO_SUSTENTO == MotivoSustento.DESCUENTO_GLOBAL)
                {
                    result = ValidaDescuentoGlobal(data);
                }
                //DESCUENTO POR ITEM
                else if (data.ID_TIPO_MOTIVO_SUSTENTO == MotivoSustento.DESCUENTO_ITEM)
                {
                    result = ValidaDescuentoItem(data);
                }//DEVOLUCION
                else if (data.ID_TIPO_MOTIVO_SUSTENTO == MotivoSustento.DEVOLUCION_ITEM)
                {
                    result = ValidaDevolucionItem(data);
                }//NO EXISTE
                else
                {
                    result.Add("No se reconoce el motivo de sustento");
                }

                return result;
            }
            catch (Exception ex)
            {
                ex.WriteLogExeption();
                return new List<string> { "Ocurrió un error al validar los datos" };
            }
        }
        private List<string> ValidaAnulacionOperacion(nota_credito_registrar data)
        {
            try
            {
                var result = new List<string>();

                return result;
            }
            catch (Exception ex)
            {
                ex.WriteLogExeption();
                return new List<string> { "Ocurrió un error al validar los datos" };
            }
        }
        private List<string> ValidaDescuentoGlobal(nota_credito_registrar data)
        {
            try
            {
                var result = new List<string>();
                if (data.TOTAL_VENTA <= 0)
                {
                    result.Add("El total de la venta es igual a cero(0). Uds puede optar por anular la operación");
                }

                return result;
            }
            catch (Exception ex)
            {
                ex.WriteLogExeption();
                return new List<string> { "Ocurrió un error al validar los datos" };
            }
        }
        private List<string> ValidaDescuentoItem(nota_credito_registrar data)
        {
            try
            {
                var result = new List<string>();
                if (data.TOTAL_VENTA <= 0)
                {
                    result.Add("El total de la venta es igual a cero(0). Uds puede optar por anular la operación");
                }

                return result;
            }
            catch (Exception ex)
            {
                ex.WriteLogExeption();
                return new List<string> { "Ocurrió un error al validar los datos" };
            }
        }
        private List<string> ValidaDevolucionItem(nota_credito_registrar data)
        {
            try
            {
                var result = new List<string>();
                if (!data.Detalle.Any())
                {
                    result.Add("No se encontraron articulos para el tipo de motivo. Uds puede optar por anular la operación");
                }

                return result;
            }
            catch (Exception ex)
            {
                ex.WriteLogExeption();
                return new List<string> { "Ocurrió un error al validar los datos" };
            }
        }
        #endregion

        #region IMPRIMIR
        public ResultEntityResponse<boleta_nota_credito> GetDatosImprimir(string id)
        {
            var response = new ResultEntityResponse<boleta_nota_credito>();
            try
            {
                var cabecera = _nota_creditoRepository.ComprobanteCabeceraAsync(id);
                var detalle = _nota_creditoRepository.ComprobanteDetalleAsync(id);
                Task.WhenAll(cabecera, detalle);

                response.Data.Cabecera = cabecera.Result;
                response.Data.Detalle = detalle.Result;

                var fileName = string.Format("{0}-{1}-{2}-{3}", response.Data.Cabecera.RUC, TipoComprobanteSunat.NOTA_CREDITO, response.Data.Cabecera.SERIE_COMPROBANTE, response.Data.Cabecera.NUMERO_COMPROBANTE);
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
                        TIP_DOCU = TipoComprobanteSunat.NOTA_CREDITO,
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

