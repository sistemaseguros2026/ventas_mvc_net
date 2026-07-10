using System;
using System.Data;
using System.Data.SqlClient;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Configuration;
using System.Data.SQLite;
using System.Drawing.Imaging;
using System.Dynamic;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using System.Xml;
using System.Xml.Linq;
using System.Xml.Serialization;
using Ionic.Zip;

using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using VENTAS.Dominio.Entidades;
using VENTAS.Dominio.EntidadesTransaccionales;
using VENTAS.Infraestructura.Dao;
using VENTAS.Infraestructura.Helper;
using VENTAS.Dominio.Interfaces;
using VENTAS.Infraestructura.Certificado;
using ZXing;
using ZXing.Common;
using ZXing.PDF417.Internal;
using ZXing.QrCode.Internal;
using VENTAS.Dominio.Enumerados;
using System.Net.Http.Headers;
using OfficeOpenXml;

//using VENTAS.Infraestructura.Certificado;

namespace VENTAS.Infraestructura.Repositorio
{

    public class VentaRepository : IVentaRepository
    {

        #region LISTAR/OBTENER
        public PaginadoResponse<venta_listar> ListarPaginado(PaginadoRequest<venta_listar> entidad)
        {
            var response = new PaginadoResponse<venta_listar>() { StateResult = true };
            try
            {
                var result = new SqlAdapter().Paginar<venta_listar>("USP_SEL_VENTA_PAGINAR",
                                        entidad.Data.ID_SUCURSAL,
                                        //entidad.Data.ID_TIPO_VENTA,
                                        //entidad.Data.ID_TIPO_COMPROBANTE_VENTA,
                                        entidad.Data.NUMERO_PEDIDO,
                                        //entidad.Data.SERIE_COMPROBANTE,
                                        //entidad.Data.NUMERO_COMPROBANTE,
                                        entidad.Data.FECHA_VENTA,
                                        entidad.PageNumber, entidad.PageSize
                );

                response.Data = result;

            }
            catch (Exception ex)
            {
                response.StateResult = false;
                ex.WriteLogExeption();

            }
            return response;
        }
        public PaginadoResponse<venta_listar> ListarPedidoPendientePaginado(PaginadoRequest<venta_listar> entidad)
        {
            var response = new PaginadoResponse<venta_listar>() { StateResult = true };
            try
            {
                var result = new SqlAdapter().Paginar<venta_listar>("USP_SEL_VENTA_PENDIENTE_PAGINAR",
                                        entidad.Data.ID_SUCURSAL,
                                        entidad.PageNumber, entidad.PageSize
                );

                response.Data = result;

            }
            catch (Exception ex)
            {
                response.StateResult = false;
                ex.WriteLogExeption();

            }
            return response;
        }
        public IEnumerable<empleado_sucursal_listar> ListarEmpleadoSucursal(empleado_sucursal entidad)
        {

            IEnumerable<empleado_sucursal_listar> response = null;
            var sqlAdapter = new SqlAdapter();
            try
            {
                response = sqlAdapter.Listar<empleado_sucursal_listar>("USP_SEL_EMPLEADO_SUCURSAL", entidad.ID_SUCURSAL, entidad.ID_CARGO);

            }
            catch (Exception ex)
            {
                ex.WriteLogExeption();
            }
            return response;
        }
        public IEnumerable<ubigeo> ListarDepartamentos()
        {

            IEnumerable<ubigeo> response = null;
            var sqlAdapter = new SqlAdapter();
            try
            {
                response = sqlAdapter.Listar<ubigeo>("USP_SEL_DEPARTAMENTOS");

            }
            catch (Exception ex)
            {
                ex.WriteLogExeption();
            }
            return response;
        }
        public IEnumerable<ubigeo> ListarProvincias(ubigeo ubigeo)
        {

            IEnumerable<ubigeo> response = null;
            var sqlAdapter = new SqlAdapter();
            try
            {
                response = sqlAdapter.Listar<ubigeo>("USP_SEL_PROVINCIAS", ubigeo.UBIGEO);

            }
            catch (Exception ex)
            {
                ex.WriteLogExeption();
            }
            return response;
        }
        public IEnumerable<ubigeo> ListarDistritos(ubigeo ubigeo)
        {

            IEnumerable<ubigeo> response = null;
            var sqlAdapter = new SqlAdapter();
            try
            {
                response = sqlAdapter.Listar<ubigeo>("USP_SEL_DISTRITOS", ubigeo.UBIGEO);

            }
            catch (Exception ex)
            {
                ex.WriteLogExeption();
            }
            return response;
        }

        public PaginadoResponse<articulo_stock_listar> ArticuloListarPaginado(PaginadoRequest<articulo_stock_listar> entidad)
        {
            var response = new PaginadoResponse<articulo_stock_listar>() { StateResult = true };
            try
            {
                var result = new SqlAdapter().Paginar<articulo_stock_listar>("USP_SEL_VENTA_ARTICULO_STOCK_PAGINAR",
                                        entidad.Data.NOMBRE, entidad.Data.ID_SUCURSAL, entidad.PageNumber, entidad.PageSize
                );

                response.Data = result;

            }
            catch (Exception ex)
            {
                response.SetError();
                ex.WriteLogExeption();

            }
            return response;
        }

        public venta_listar Dar(venta entidad)
        {
            var response = new venta_listar();
            try
            {
                var data = new SqlAdapter().Dar<venta_listar>("USP_SEL_VENTA",
                                        entidad.ID_VENTA
                                    );

                response = data;
            }
            catch (Exception ex)
            {
                ex.WriteLogExeption();

            }
            return response;
        }
        #endregion

        #region INSERTAR/ACTUALIZAR/ELIMINAR
        public venta Insertar(venta entidad)
        {
            var response = new venta();
            var sqlAdapter = new SqlAdapter();
            try
            {


                response = sqlAdapter.Dar<venta>("USP_INS_VENTA",
                                              entidad.ID_VENTA,
                                              entidad.ID_PEDIDO,
                                              entidad.ID_SUCURSAL,
                                              entidad.ID_EMPLEADO_SUCURSAL,
                                              entidad.ID_TIPO_VENTA,
                                              entidad.ID_TIPO_COMPROBANTE_VENTA,
                                              //entidad.SERIE_COMPROBANTE,
                                              //entidad.NUMERO_COMPROBANTE,
                                              entidad.FECHA_VENTA,
                                              entidad.IMPUESTO,
                                              entidad.TOTAL_VENTA,
                                              entidad.TOTAL_PAGADO,
                                              entidad.DEVOLUCION,//EN EL SP SE GUARDA COMO 0
                                              entidad.DESCUENTO,
                                              entidad.ESTADO_PAGO,
                                              entidad.UBIGEO,
                                              entidad.USUARIO_CREACION
                      );




            }
            catch (Exception ex)
            {
                ex.WriteLogExeption();
            }
            return response;
        }

        public bool InsertarManual(venta entidad)
        {
            bool response = false;
            var sqlAdapter = new SqlAdapter();
            try
            {

                var id = sqlAdapter.ExecuteQuery("USP_INS_VENTA_MANUAL",
                                              entidad.ID_VENTA,
                                              entidad.ID_PEDIDO,
                                              entidad.ID_SUCURSAL,
                                              entidad.ID_EMPLEADO_SUCURSAL,
                                              entidad.ID_TIPO_VENTA,
                                              entidad.ID_TIPO_COMPROBANTE_VENTA,
                                              entidad.SERIE_COMPROBANTE,
                                              entidad.NUMERO_COMPROBANTE,
                                              entidad.FECHA_VENTA,
                                              entidad.IMPUESTO,
                                              entidad.TOTAL_VENTA,
                                              entidad.TOTAL_PAGADO,
                                              entidad.DEVOLUCION,
                                              entidad.DESCUENTO,
                                              entidad.ESTADO_PAGO,
                                              entidad.UBIGEO,
                                              entidad.USUARIO_CREACION
                );

                response = id > 0;


            }
            catch (Exception ex)
            {
                ex.WriteLogExeption();
            }
            return response;
        }
        public bool ActualizarMontoPagado(venta entidad)
        {
            bool response = false;
            var sqlAdapter = new SqlAdapter();
            try
            {

                var id = sqlAdapter.ExecuteQuery("USP_UPD_VENTA_MONTO_PAGADO",
                                              entidad.ID_VENTA,
                                              entidad.TOTAL_PAGADO,
                                              entidad.TOTAL_ANTERIOR,
                                              entidad.DEVOLUCION,
                                              entidad.ESTADO_PAGO,
                                              entidad.FECHA_PAGO,
                                              entidad.USUARIO_CREACION
                );

                response = id > 0;


            }
            catch (Exception ex)
            {
                ex.WriteLogExeption();
            }
            return response;
        }
        public bool EliminarMontoPagado(venta entidad)
        {
            bool response = false;
            var sqlAdapter = new SqlAdapter();
            try
            {

                var id = sqlAdapter.ExecuteQuery("USP_DEL_VENTA_MONTO_PAGADO",
                                              entidad.ID_VENTA,
                                              entidad.TOTAL_PAGADO,
                                              entidad.ESTADO_PAGO,
                                              //entidad.FECHA_PAGO,
                                              entidad.USUARIO_CREACION
                );

                response = id > 0;


            }
            catch (Exception ex)
            {
                ex.WriteLogExeption();
            }
            return response;
        }

        public bool ActualizarEstadoSunat(venta entidad)
        {
            bool response = false;
            var sqlAdapter = new SqlAdapter();
            try
            {

                var id = sqlAdapter.ExecuteQuery("UPD_VENTA_ESTADO_SUNAT",
                                              entidad.ID_VENTA,
                                              entidad.ESTADO_SUNAT,
                                              entidad.FECHA_GENERACION_SUNAT,
                                              entidad.FECHA_ENVIO_SUNAT
                );

                response = id > 0;


            }
            catch (Exception ex)
            {
                ex.WriteLogExeption();
            }
            return response;
        }
        #endregion

        #region SUNAT
        public void GenerarArchivoPlano(venta_registrar venta)
        {
            try
            {
                var directoryPath = ConfigurationManager.AppSettings["FACT.VENTAS.PLANOS"];

                dynamic cab = new ExpandoObject();
                var tipoComprobanteSunat = venta.ID_TIPO_COMPROBANTE_VENTA == TipoComprobanteVenta.BOLETA_ELECTRONICA ? TipoComprobanteSunat.BOLETA : TipoComprobanteSunat.FACTURA;

                //*****************CABECERA- ARCHIVO .CAB*******************//

                cab.tipOperacion = "0101";//segun catalogo 51--01
                cab.fecEmision = venta.FECHA_VENTA.Value.ToString("yyyy-MM-dd");//02
                cab.horEmision = DateTime.Now.ToString("hh:mm:ss");//FS-v1.2  03
                cab.fecVencimiento = '-';//FS-v1.2  04
                cab.codLocalEmisor = Convert.ToInt16(venta.COD_LOCAL_EMISOR);//0;//05
                cab.tipDocUsuario = string.IsNullOrEmpty(venta.TIPO_DOCUMENTO_CLIENTE) ? "0" : venta.TIPO_DOCUMENTO_CLIENTE;//06
                cab.numDocUsuario = string.IsNullOrEmpty(venta.TIPO_DOCUMENTO_CLIENTE) ? "-" : (string.IsNullOrEmpty(venta.NUMERO_DOCUMENTO_CLIENTE) ? "-" : venta.NUMERO_DOCUMENTO_CLIENTE);//07
                cab.rznSocialUsuario = string.IsNullOrEmpty(venta.Pedido.CLIENTE_NOMBRE_SIMPLE) ? "---" : venta.Pedido.CLIENTE_NOMBRE_SIMPLE.Trim();//08
                cab.tipMoneda = string.IsNullOrEmpty(venta.TIPO_MONEDA) ? "PEN" : venta.TIPO_MONEDA; //"PEN";//09
                cab.sumTotTributos = venta.IMPUESTO.Value.ToString("#0.00");//"0.00";//FS-v1.2  10
                cab.sumTotValVenta = (venta.TOTAL_VENTA - venta.IMPUESTO).Value.ToString("#0.00");//venta.TOTAL_VENTA.Value.ToString("#0.00");// FS - v1.2  11
                cab.sumPrecioVenta = (venta.TOTAL_VENTA + venta.IMPUESTO).Value.ToString("#0.00");// FS - v1.2  12

                cab.sumDescTotal = "0.00";// FS - v1.2  13  // probar esto para cuando se dan regalos
                cab.sumOtrosCargos = "0.00";//FS-v1.2  14
                cab.sumTotalAnticipos = "0.00";//FS-v1.2  15

                cab.sumImpVenta = (venta.TOTAL_VENTA + venta.IMPUESTO).Value.ToString("#0.00");// FS - v1.2  16
                cab.ublVersionId = "2.1";//FS-v1.2  17
                cab.customizationId = "2.0";//FS-v1.2  18


                var nameCab = string.Format("{0}-{1}-{2}-{3}.CAB", venta.RUC_SUCURSAL, tipoComprobanteSunat, venta.SERIE_COMPROBANTE, venta.NUMERO_COMPROBANTE);
                var fileCab = Path.Combine(directoryPath, nameCab);
                var contentCab = string.Format("{0}|{1}|{2}|{3}|{4}|{5}|{6}|{7}|{8}|{9}|{10}|{11}|{12}|{13}|{14}|{15}|{16}|{17}|"
                                            , cab.tipOperacion, cab.fecEmision, cab.horEmision, cab.fecVencimiento//4
                                            , cab.codLocalEmisor, cab.tipDocUsuario, cab.numDocUsuario, cab.rznSocialUsuario//8
                                            , cab.tipMoneda, cab.sumTotTributos, cab.sumTotValVenta, cab.sumPrecioVenta//12
                                            , cab.sumDescTotal, cab.sumOtrosCargos, cab.sumTotalAnticipos, cab.sumImpVenta//16
                                            , cab.ublVersionId, cab.customizationId);//JsonConvert.SerializeObject(cab);


                //*****************DETALLE - ARCHIVO .DET*******************//

                //dynamic detJson = new ExpandoObject();
                var contentDet = new StringBuilder();
                var indexDet = 1;
                foreach (var pedido in venta.PedidoDetalle)
                {
                    dynamic item = new ExpandoObject();

                    item.codUnidadMedida = string.IsNullOrEmpty(pedido.CODIGO_UNIDAD_MEDIDA) ? "NIU" : pedido.CODIGO_UNIDAD_MEDIDA;
                    item.ctdUnidadItem = pedido.CANTIDAD.Value.ToString("#0.00");
                    item.codProducto = pedido.CODIGO;//03
                    item.codProductoSUNAT = string.IsNullOrEmpty(pedido.CODIGO_PRODUCTO_SUNAT) ? "-" : pedido.CODIGO_PRODUCTO_SUNAT;
                    item.desItem = pedido.NOMBRE.Trim() + (string.IsNullOrEmpty(pedido.DETALLE) ? "" : " - " + pedido.DETALLE.Trim());
                    //item.mtoValorUnitario = pedido.CODIGO_TRIBUTO_IGV != CodigoTipoTributoIgv.GRA ? (pedido.PRECIO_VENTA - pedido.IMPUESTO).Value.ToString("#0.00") : "0.00";
                    item.mtoValorUnitario = (pedido.PRECIO_VENTA - pedido.IMPUESTO).Value.ToString("#0.00#");//posicion 6
                    item.sumTotTributosItem = pedido.IMPUESTO.Value.ToString("#0.00");


                    item.codTriIGV = pedido.CODIGO_TRIBUTO_IGV;//"9997";//08- FS-v1.2. 
                    item.mtoIgvItem = pedido.IMPUESTO.Value.ToString("#0.00");//09
                    //item.mtoBaseIgvItem = ((pedido.PRECIO_VENTA - pedido.IMPUESTO) * pedido.CANTIDAD).Value.ToString("#0.00");//pedido.PRECIO_VENTA.Value.GetMontoBaseIgv(pedido.CODIGO_TRIBUTO_IGV, venta.PORCENTAJE_IGV.Value);//"0.00";//10- FS-v1.2.
                    item.mtoBaseIgvItem = pedido.CODIGO_TRIBUTO_IGV != CodigoTipoTributoIgv.GRA ? ((pedido.PRECIO_VENTA - pedido.IMPUESTO) * pedido.CANTIDAD).Value.ToString("#0.00") : "0.00";//posicion 10
                    item.nomTributoIgvItem = pedido.CODIGO_TRIBUTO_IGV.GetNombreTibutoIgv();//"EXO";//11- FS-v1.2. CATALOGO 05 -name. 
                    item.codTipTributoIgvItem = pedido.CODIGO_TRIBUTO_IGV.GetCodigoTipoTibutoIgv();//"VAT";//"9997";//12- FS-v1.2. lo mismo que 08
                    item.tipAfeIGV = pedido.CODIGO_TRIBUTO_IGV.GetTipoAfectaIgv();//venta.IMPUESTO > 0 ? TipoAfectacionIGV.Gravado_Operacion_Onerosa : TipoAfectacionIGV.Exonerado_Operacion_Onerosa;//13 - falta definir cuando es gratuito - CATALOGO 07
                    item.porIgvItem = venta.PORCENTAJE_IGV.Value.ToString("#0.00");//venta.IMPUESTO.Value.ToString("#0.00");//14- FS-v1.2

                    //Tributo ISC (2000)
                    item.codTriISC = "-";//"2000";//15- FS-v1.2.-catlago 05
                    item.mtoIscItem = "";//16- FS-v1.2.
                    item.mtoBaseIscItem = "";//10- esto va en el orden 10. sumando a mtoBaseIgvItem
                    item.nomTributoIscItem = "";//ISC//17- FS-v1.2.
                    item.codTipTributoIscItem = "";//2000//18- FS-v1.2.
                    item.tipSisISC = "";//20 Catalogo 08
                    item.porIscItem = "";//21- FS-v1.2.

                    //Tributo Otro 9999
                    item.codTriOtroItem = "-";//22- FS-v1.2
                    item.mtoTriOtroItem = "";//23- FS-v1.2
                    item.mtoBaseTriOtroItem = "";//24- FS-v1.2
                    item.nomTributoIOtroItem = "";//25- FS-v1.2-catalogo 05-name
                    item.codTipTributoIOtroItem = "";//26- FS-v1.2-catalogo 05
                    item.porTriOtroItem = "";//27- FS-v1.2

                    //Tributo ICBPER 7152 (Bolsas plasticas)
                    item.codTriIcbper = "-";//28- FS-v1.3
                    item.mtoTriIcbperItem = "";//29- FS-v1.3
                    item.ctdBolsasTriIcbperItem = "";//30- FS-v1.3
                    item.nomTributoIcbperItem = "";//31- FS-v1.3
                    item.codTipTributoIcbperItem = "";//32- FS-v1.3
                    item.mtoTriIcbperUnidad = "";//33- FS-v1.3

                    item.mtoPrecioVentaUnitario = (pedido.PRECIO_VENTA + pedido.IMPUESTO).Value.ToString("#0.00#");//pedido.PRECIO_VENTA.Value.ToString("#0.00");//28- FS-v1.2//aca poner el descuento o regalo
                    item.mtoValorVentaItem = (pedido.PRECIO_VENTA * pedido.CANTIDAD).Value.ToString("#0.00");//35
                    item.mtoValorReferencialUnitario = "0";//36 -Valor REFERENCIAL unitario (gratuitos) 

                    contentDet.AppendFormat("{0}{1}|{2}|{3}|{4}|{5}|{6}|{7}|{8}|{9}|{10}|{11}|{12}|{13}|{14}|{15}|{16}|{17}|{18}|{19}|{20}|{21}|{22}|{23}|{24}|{25}|{26}|{27}|{28}|{29}|{30}|{31}|{32}|{33}|{34}|{35}|{36}|"
                                                , indexDet == 1 ? "" : "\r\n"//eso es para salto de linea
                                                , item.codUnidadMedida, item.ctdUnidadItem, item.codProducto, item.codProductoSUNAT, item.desItem//5
                                                , item.mtoValorUnitario, item.sumTotTributosItem, item.codTriIGV, item.mtoIgvItem, item.mtoBaseIgvItem//10
                                                , item.nomTributoIgvItem, item.codTipTributoIgvItem, item.tipAfeIGV, item.porIgvItem, item.codTriISC//15
                                                , item.mtoIscItem, item.mtoBaseIscItem, item.nomTributoIscItem, item.codTipTributoIscItem, item.tipSisISC, item.porIscItem//21
                                                , item.codTriOtroItem, item.mtoTriOtroItem, item.mtoBaseTriOtroItem, item.nomTributoIOtroItem, item.codTipTributoIOtroItem, item.porTriOtroItem//27
                                                , item.codTriIcbper, item.mtoTriIcbperItem, item.ctdBolsasTriIcbperItem, item.nomTributoIcbperItem, item.codTipTributoIcbperItem, item.mtoTriIcbperUnidad//33
                                                , item.mtoPrecioVentaUnitario, item.mtoValorVentaItem, item.mtoValorReferencialUnitario//36
                                                );


                    indexDet++;
                }

                var nameDet = string.Format("{0}-{1}-{2}-{3}.DET", venta.RUC_SUCURSAL, tipoComprobanteSunat, venta.SERIE_COMPROBANTE, venta.NUMERO_COMPROBANTE);
                var fileDet = Path.Combine(directoryPath, nameDet);
                //var contentDet = JsonConvert.SerializeObject(detJson);


                //*****************LEYENDA*******************//

                var nameLey = string.Format("{0}-{1}-{2}-{3}.LEY", venta.RUC_SUCURSAL, tipoComprobanteSunat, venta.SERIE_COMPROBANTE, venta.NUMERO_COMPROBANTE);
                var fileLey = Path.Combine(directoryPath, nameLey);
                var contentLey = new StringBuilder();

                contentLey.AppendLine(string.Format("{0}|{1}|", "1000", Funciones.ConvertNumericToGlosa((venta.TOTAL_VENTA + venta.IMPUESTO).Value)));


                //*****************TRIBUTOS*******************//
                var listaTributoIgv = venta.PedidoDetalle
                                           .GroupBy(x => new { x.CODIGO_TRIBUTO_IGV })
                                           .Select(g => new
                                           {
                                               CODIGO_TRIBUTO_IGV = g.Key.CODIGO_TRIBUTO_IGV,
                                               PRECIO_VENTA = g.Sum(p => (p.PRECIO_VENTA - p.IMPUESTO) * p.CANTIDAD),
                                               IMPUESTO = g.Sum(p => p.IMPUESTO)
                                           });

                var nameTri = string.Format("{0}-{1}-{2}-{3}.TRI", venta.RUC_SUCURSAL, tipoComprobanteSunat, venta.SERIE_COMPROBANTE, venta.NUMERO_COMPROBANTE);
                var fileTri = Path.Combine(directoryPath, nameTri);
                var contenTri = new StringBuilder();

                foreach (var tributo in listaTributoIgv)
                {
                    contenTri.AppendLine(string.Format("{0}|{1}|{2}|{3}|{4}|",
                        tributo.CODIGO_TRIBUTO_IGV,
                        tributo.CODIGO_TRIBUTO_IGV.GetNombreTibutoIgv(),
                        tributo.CODIGO_TRIBUTO_IGV.GetCodigoTipoTibutoIgv(),
                        //venta.ID_TIPO_COMPROBANTE_VENTA == TipoComprobanteVenta.BOLETA_ELECTRONICA && tributo.CODIGO_TRIBUTO_IGV == "9997" ? "0.00":tributo.PRECIO_VENTA.Value.ToString("#0.00"),
                        tributo.PRECIO_VENTA.Value.ToString("#0.00"),
                        tributo.IMPUESTO.Value.ToString("#0.00")
                        ));
                }


                //*****************ESCRITURA DE ARCHIVOS*******************//
                //CAB
                using (StreamWriter w = new StreamWriter(fileCab, true))
                {
                    w.Write(contentCab);
                }

                //DET
                using (StreamWriter w = new StreamWriter(fileDet, true))
                {
                    w.Write(contentDet);
                }

                //LEY
                using (StreamWriter w = new StreamWriter(fileLey, true))
                {
                    w.Write(contentLey);
                }

                //TRI
                using (StreamWriter w = new StreamWriter(fileTri, true))
                {
                    w.Write(contenTri);
                }

            }
            catch (Exception ex)
            {
                ex.WriteLogExeption();

            }


        }
        public string GenerarXmlBoletaSinFirma(venta_registrar venta)
        {
            try
            {
                var webPath = Funciones.GetWebPathRoot();
                //var pathPlantilla = @"D:\xavi\VENTAS\SISTEMA\VENTAS\VENTAS.Presentacion.Web\PlantillasXml\Boleta.xml";// Path.Combine(webPath, "PlantillasXml/Boleta.xml");
                var pathPlantilla = Path.Combine(webPath, "PlantillasXml/Boleta.xml");

                XDocument xdoc = XDocument.Load(pathPlantilla);

                #region DATOS GENERALES
                //PayableAmount1001
                var PayableAmount1001 = (from el in xdoc.Descendants(Funciones.cbcInvoice("PayableAmount"))
                                         where el.Value == "TOTAL_VENTA"
                                         select el).FirstOrDefault();

                PayableAmount1001.Value = venta.TOTAL_VENTA.Value.ToString("#.00");

                //AdditionalProperty1000
                var AdditionalProperty1000 = (from el in xdoc.Descendants(Funciones.cbcInvoice("Value"))
                                              where el.Value == "TOTAL_VENTA_GLOSA"
                                              select el).FirstOrDefault();

                AdditionalProperty1000.Value = Funciones.ConvertNumericToGlosa(venta.TOTAL_VENTA.Value);


                //ID
                var ID = (from el in xdoc.Descendants(Funciones.cbcInvoice("ID"))
                          where el.Value == "SERIE_NUMERO"
                          select el).FirstOrDefault();
                ID.Value = String.Format("{0}-{1}", venta.SERIE_COMPROBANTE, venta.NUMERO_COMPROBANTE);


                //IssueDate
                var IssueDate = (from el in xdoc.Descendants(Funciones.cbcInvoice("IssueDate"))
                                 where el.Value == "FECHA_EMISION"
                                 select el).FirstOrDefault();
                IssueDate.Value = venta.FECHA_VENTA.Value.ToString("yyyy-MM-dd");


                //CustomerAssignedAccountID
                var CustomerAssignedAccountID = (from el in xdoc.Descendants(Funciones.cbcInvoice("CustomerAssignedAccountID"))
                                                 where el.Value == "NRO_DOCUMENTO_CLIENTE"
                                                 select el).FirstOrDefault();
                CustomerAssignedAccountID.Value = venta.NUMERO_DOCUMENTO_CLIENTE;

                //AdditionalAccountID
                var AdditionalAccountID = (from el in xdoc.Descendants(Funciones.cbcInvoice("AdditionalAccountID"))
                                           where el.Value == "CODIGO_TIPO_DOCUMENTO"
                                           select el).FirstOrDefault();
                AdditionalAccountID.Value = venta.TIPO_DOCUMENTO_CLIENTE;

                //RegistrationName
                var RegistrationName = (from el in xdoc.Descendants(Funciones.cbcInvoice("RegistrationName"))
                                        where el.Value == "NOMBRE_CLIENTE"
                                        select el).FirstOrDefault();
                RegistrationName.Value = venta.Pedido.CLIENTE_NOMBRE.Trim();

                //PayableAmount
                var PayableAmount = (from el in xdoc.Descendants(Funciones.cbcInvoice("PayableAmount"))
                                     where el.Value == "TOTAL_VENTA_TOTAL"
                                     select el).FirstOrDefault();

                PayableAmount.Value = venta.TOTAL_VENTA.Value.ToString("#.00");
                #endregion

                #region DETALLE VENTA
                //DETALLE-InvoiceLine
                var InvoiceLineTemplate = (from el in xdoc.Descendants(Funciones.cacInvoice("InvoiceLine"))
                                           select el).FirstOrDefault();
                var indexDet = 0;
                foreach (var pedido in venta.PedidoDetalle)
                {
                    indexDet++;
                    var InvoiceLineNew = new XElement(InvoiceLineTemplate);

                    //*****INDEX*****
                    var INDEX = (from el in InvoiceLineNew.Descendants(Funciones.cbcInvoice("ID"))
                                 where el.Value == "INDEX"
                                 select el).FirstOrDefault();

                    INDEX.Value = indexDet.ToString();

                    //*****CANTIDAD*****
                    var CANTIDAD = (from el in InvoiceLineNew.Descendants(Funciones.cbcInvoice("InvoicedQuantity"))
                                    where el.Value == "CANTIDAD"
                                    select el).FirstOrDefault();

                    CANTIDAD.Value = pedido.CANTIDAD.Value.ToString("#.00");

                    //*****PRECIO_VENTA_TOTAL*****
                    var PRECIO_VENTA_TOTAL = (from el in InvoiceLineNew.Descendants(Funciones.cbcInvoice("LineExtensionAmount"))
                                              where el.Value == "PRECIO_VENTA_TOTAL"
                                              select el).FirstOrDefault();

                    PRECIO_VENTA_TOTAL.Value = (pedido.PRECIO_VENTA * pedido.CANTIDAD).Value.ToString("#.00");

                    //*****PRECIO_UNITARIO_1*****
                    var PRECIO_UNITARIO_1 = (from el in InvoiceLineNew.Descendants(Funciones.cbcInvoice("PriceAmount"))
                                             where el.Value == "PRECIO_UNITARIO_1"
                                             select el).FirstOrDefault();

                    PRECIO_UNITARIO_1.Value = pedido.PRECIO_VENTA.Value.ToString("#.00");

                    //*****DETALLE_ARTICULO*****
                    var DETALLE_ARTICULO = (from el in InvoiceLineNew.Descendants(Funciones.cbcInvoice("Description"))
                                            where el.Value == "DETALLE_ARTICULO"
                                            select el).FirstOrDefault();

                    DETALLE_ARTICULO.Value = pedido.NOMBRE + " - " + pedido.DETALLE;

                    //*****CODIGO_ARTICULO*****
                    var CODIGO_ARTICULO = (from el in InvoiceLineNew.Descendants(Funciones.cbcInvoice("ID"))
                                           where el.Value == "CODIGO_ARTICULO"
                                           select el).FirstOrDefault();

                    CODIGO_ARTICULO.Value = pedido.CODIGO;

                    //*****PRECIO_UNITARIO_2*****
                    var PRECIO_UNITARIO_2 = (from el in InvoiceLineNew.Descendants(Funciones.cbcInvoice("PriceAmount"))
                                             where el.Value == "PRECIO_UNITARIO_2"
                                             select el).FirstOrDefault();

                    PRECIO_UNITARIO_2.Value = pedido.PRECIO_VENTA.Value.ToString("#.00");

                    //*****ADD ITEM*****
                    xdoc.Element(Funciones.rootInvoice("Invoice")).Add(InvoiceLineNew);

                }
                InvoiceLineTemplate.Remove();
                #endregion


                string msXmlSinFirmaString;
                using (var msXmlSinFirma = new MemoryStream())
                {
                    using (var writer = XmlWriter.Create(msXmlSinFirma, new XmlWriterSettings { Encoding = Encoding.GetEncoding("ISO-8859-1") }))
                    {
                        xdoc.WriteTo(writer);
                    }
                    msXmlSinFirmaString = Convert.ToBase64String(msXmlSinFirma.ToArray());

                }
                return msXmlSinFirmaString;


            }
            catch (Exception ex)
            {
                ex.WriteLogExeption();
                return "";
            }
        }
        public void GenerarXmlBoletaFirmado(string xmlSinFirma, string ruc, string serieComprobante, string numeroComprobante)
        {
            try
            {
                var firmaResponse = new FirmaResponse();

                using (var firmaDigital = new FirmaDigitalClient())
                {
                    firmaResponse = firmaDigital.GetXmlFirmado(new FirmaRequest()
                    {
                        pathFile = Configuracion.GetCertificadoPathFile,
                        password = Configuracion.GetCertificadoPassword,
                        XmlSinFirma = xmlSinFirma

                    });
                }

                var byteXmlFirmado = Encoding.Convert(Encoding.UTF8, Encoding.GetEncoding("ISO-8859-1"), Convert.FromBase64String(firmaResponse.XmlFirmado));
                var xmlFirmado = new XmlDocument();
                using (var msXmlFirmado = new MemoryStream(byteXmlFirmado))
                {
                    xmlFirmado.Load(msXmlFirmado);
                }
                //XML
                var fileName = string.Format("{0}-03-{1}-{2}", ruc, serieComprobante, numeroComprobante);
                var xmlSavePath = Path.Combine(Configuracion.GetXmlFirmadoPathFile, fileName + ".xml");
                xmlFirmado.Save(xmlSavePath);

                //ZIP
                using (var zip = new ZipFile())
                {
                    //using (var ms=new MemoryStream())
                    //{

                    //}
                    //zip.AddFile(fileName + ".xml", Configuracion.GetXmlFirmadoPathFile);
                    zip.AddFile(xmlSavePath, "");
                    var zipSavePath = Path.Combine(Configuracion.GetXmlFirmadoEnvioPathFile, fileName + ".zip");
                    zip.Save(zipSavePath);
                }

                //GRABAR EN VENTA

            }
            catch (Exception ex)
            {
                ex.WriteLogExeption();
            }
        }
        public void GenerarRegistroFacturadorSunatBoleta(facturador_sunat sunat)
        {
            try
            {
                using (var con = new SQLiteConnection(Configuracion.GetFacturadorSunatDataBase))
                {
                    con.Open();
                    using (var cmd = new SQLiteCommand(con))
                    {

                        var sqlQuery = string.Format("INSERT INTO DOCUMENTO(NUM_RUC,TIP_DOCU,NUM_DOCU,FEC_CARG,DES_OBSE,NOM_ARCH,IND_SITU,TIP_ARCH,FIRM_DIGITAL) " +
                                                    "VALUES('{0}','{1}','{2}','{3}','{4}','{5}','{6}','{7}','{8}')",
                                                   sunat.NUM_RUC,
                                                   sunat.TIP_DOCU,
                                                   sunat.NUM_DOCU,
                                                   sunat.FEC_CARG,
                                                   //sunat.FEC_GENE,
                                                   //sunat.FEC_ENVI,
                                                   sunat.DES_OBSE,
                                                   sunat.NOM_ARCH,
                                                   sunat.IND_SITU,
                                                   sunat.TIP_ARCH,
                                                   sunat.FIRM_DIGITAL
                                                   );
                        cmd.CommandText = sqlQuery;
                        cmd.Prepare();
                        cmd.ExecuteNonQuery();
                    }
                    con.Close();
                }

            }
            catch (Exception ex)
            {
                ex.WriteLogExeption();
            }
        }
        public SunatGenerarXmlResponse GenerarXmlFirmadoFacturadorSunat(SunatGenerarXmlRequest sunat)
        {
            var response = new SunatGenerarXmlResponse() { validacion = SunatValidacionResponse.ERROR };
            try
            {
                using (var client = new HttpClient())
                {
                    client.DefaultRequestHeaders.Accept.Clear();
                    client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
                    client.BaseAddress = new Uri(Configuracion.GetSunatHost);

                    //var content = new { num_docu= "F001-00000312", num_ruc= "20602378030", tip_docu="01" };
                    var content = new SunatGenerarXmlRequest()
                    {
                        num_docu = sunat.num_docu,
                        num_ruc = sunat.num_ruc,
                        tip_docu = sunat.tip_docu
                    };
                    var result = client.PostAsJsonAsync(Configuracion.GetFacturadorSunatUrlGenerarXml, content).Result;
                    string resultContent = result.Content.ReadAsStringAsync().Result;
                    var type = typeof(SunatGenerarXmlResponse);
                    response = (SunatGenerarXmlResponse)JsonConvert.DeserializeObject(resultContent.ToString(), type);


                }




            }
            catch (Exception ex)
            {
                ex.WriteLogExeption();
            }
            return response;
        }
        public async Task<SunatGenerarXmlResponse> GenerarXmlFirmadoFacturadorSunatAsync(SunatGenerarXmlRequest sunat)
        {
            var response = new SunatGenerarXmlResponse() { validacion = SunatValidacionResponse.ERROR };
            try
            {
                using (var client = new HttpClient())
                {
                    client.DefaultRequestHeaders.Accept.Clear();
                    client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
                    client.BaseAddress = new Uri(Configuracion.GetSunatHost);

                    //var content = new { num_docu= "F001-00000312", num_ruc= "20602378030", tip_docu="01" };
                    var content = new SunatGenerarXmlRequest()
                    {
                        num_docu = sunat.num_docu,
                        num_ruc = sunat.num_ruc,
                        tip_docu = sunat.tip_docu
                    };
                    var result = await client.PostAsJsonAsync(Configuracion.GetFacturadorSunatUrlGenerarXml, content);
                    string resultContent = await result.Content.ReadAsStringAsync();
                    var type = typeof(SunatGenerarXmlResponse);
                    response = (SunatGenerarXmlResponse)JsonConvert.DeserializeObject(resultContent.ToString(), type);


                }




            }
            catch (Exception ex)
            {
                ex.WriteLogExeption();
            }
            return await Task.FromResult(response);
        }
        public async Task GenerarEnvioFacturadorSunatBoleta(facturador_sunat sunat)
        {


            try
            {
                WebClient myWebClient = new WebClient();
                NameValueCollection myNameValueCollection = new NameValueCollection();
                myNameValueCollection.Add("hddNumRuc", sunat.NUM_RUC);
                myNameValueCollection.Add("hddTipDoc", sunat.TIP_DOCU);
                myNameValueCollection.Add("hddNumDoc", sunat.NUM_DOCU);
                myNameValueCollection.Add("hddNomArc", sunat.NOM_ARCH);
                myNameValueCollection.Add("hddEstArc", sunat.IND_SITU);

                byte[] responseArray = myWebClient.UploadValues(Configuracion.GetFacturadorSunatUrlEnvio, "POST", myNameValueCollection);

                //var decodeAscci = Encoding.ASCII.GetString(responseArray);
                //var decodeUtf8= Encoding.UTF8.GetString(responseArray);

            }
            catch (Exception ex)
            {
                ex.WriteLogExeption();
            }

        }
        public facturador_sunat GetDatosFacturadorSunatDataBase(facturador_sunat sunat)
        {
            var response = new facturador_sunat();
            try
            {

                using (var con = new SQLiteConnection(Configuracion.GetFacturadorSunatDataBase))
                {
                    con.Open();
                    using (var cmd = new SQLiteCommand(con))
                    {
                        var sqlQuery = string.Format("SELECT NUM_RUC,TIP_DOCU,NUM_DOCU,FEC_CARG,FEC_GENE,FEC_ENVI,DES_OBSE,NOM_ARCH,IND_SITU,TIP_ARCH,FIRM_DIGITAL FROM TXXXX_BANDFACT WHERE NUM_RUC = '{0}' AND TIP_DOCU = '{1}' AND NUM_DOCU = '{2}' ",
                                                    sunat.NUM_RUC,
                                                    sunat.TIP_DOCU,
                                                    sunat.NUM_DOCU
                                                    );
                        cmd.CommandText = sqlQuery;

                        using (SQLiteDataReader reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                response.NUM_RUC = reader["NUM_RUC"].ToString();
                                response.TIP_DOCU = reader["TIP_DOCU"].ToString();
                                response.NUM_DOCU = reader["NUM_DOCU"].ToString();
                                response.FEC_CARG = reader.IsDBNull(3) ? "" : reader.GetString(3);
                                response.FEC_GENE = reader.IsDBNull(4) ? "" : reader.GetString(4);
                                response.FEC_ENVI = reader.IsDBNull(5) ? "" : reader.GetString(5);
                                response.DES_OBSE = reader["DES_OBSE"].ToString();
                                response.NOM_ARCH = reader["NOM_ARCH"].ToString();
                                response.IND_SITU = reader["IND_SITU"].ToString();
                                response.TIP_ARCH = reader["TIP_ARCH"].ToString();
                                response.FIRM_DIGITAL = reader["FIRM_DIGITAL"].ToString();
                            }
                        }
                    }
                    con.Close();
                }

            }
            catch (Exception ex)
            {
                ex.WriteLogExeption();
            }
            return response;
        }



        #endregion

        #region IMPRIMIR
        public boleta_cabecera VentaCabecera(string idVenta)
        {
            var response = new boleta_cabecera();
            var sqlAdapter = new SqlAdapter();
            try
            {
                response = sqlAdapter.Dar<boleta_cabecera>("USP_SEL_BOLETA_ELECTRONICA_CABECERA", idVenta);

            }
            catch (Exception ex)
            {
                ex.WriteLogExeption();
            }
            return response;
        }
        public async Task<boleta_cabecera> VentaCabeceraAsync(string idVenta)
        {
            var response = new boleta_cabecera();
            var sqlAdapter = new SqlAdapter();
            try
            {
                response = sqlAdapter.Dar<boleta_cabecera>("USP_SEL_BOLETA_ELECTRONICA_CABECERA", idVenta);

            }
            catch (Exception ex)
            {
                ex.WriteLogExeption();
            }
            return await Task.FromResult(response);
        }

        public IEnumerable<boleta_detalle> VentaDetalle(string idVenta)
        {
            IEnumerable<boleta_detalle> response = null;
            var sqlAdapter = new SqlAdapter();
            try
            {
                response = sqlAdapter.Listar<boleta_detalle>("USP_SEL_BOLETA_ELECTRONICA_DETALLE", idVenta);

            }
            catch (Exception ex)
            {
                ex.WriteLogExeption();
            }
            return response;
        }
        public async Task<IEnumerable<boleta_detalle>> VentaDetalleAsync(string idVenta)
        {
            IEnumerable<boleta_detalle> response = null;
            var sqlAdapter = new SqlAdapter();
            try
            {
                response = sqlAdapter.Listar<boleta_detalle>("USP_SEL_BOLETA_ELECTRONICA_DETALLE", idVenta);

            }
            catch (Exception ex)
            {
                ex.WriteLogExeption();
            }
            return await Task.FromResult(response);
        }
        public byte[] VentaExcelByte(boleta_cabecera cabecera, IEnumerable<boleta_detalle> detalle, Stream sfile)
        {
            //FileInfo file = new FileInfo(Configuracion.GetPathPlantillaDistrito);
            using (ExcelPackage excel = new ExcelPackage(sfile))
            {
                ExcelWorksheet sheet;
                //EL try Catch es necesario cuando la plantilla tiene formatos desconocidos
                //esto hace que continue sin importar las fallas dentro del excel
                try
                {
                    sheet = excel.Workbook.Worksheets["VENTA"];
                }
                catch (Exception)
                {
                    sheet = excel.Workbook.Worksheets["VENTA"];
                }

                //TIPO COMPROBANTE
                sheet.Cells["B1"].Value = (cabecera.ID_TIPO_COMPROBANTE_VENTA == TipoComprobanteVenta.BOLETA_ELECTRONICA
                    ? "BOLETA ELECTRONICA"
                    : "FACTURA ELECTRONICA");

                //CLIENTE
                sheet.Cells["B3"].Value = (cabecera.CLIENTE_ID_TIPO_DOCUMENTO == "6"
                    ? cabecera.CLIENTE_NOMBRES
                    : (cabecera.CLIENTE_NOMBRES + " " + cabecera.CLIENTE_APELLIDO_PATERNO + " " +
                       cabecera.CLIENTE_APELLIDO_MATERNO));

                //DIRECCION
                sheet.Cells["B4"].Value = cabecera.CLIENTE_DIRECCION;

                //DNI/RUC
                sheet.Cells["B5"].Value = (string.IsNullOrEmpty(cabecera.CLIENTE_ID_TIPO_DOCUMENTO_NOMBRE) ? "DNI" : cabecera.CLIENTE_ID_TIPO_DOCUMENTO_NOMBRE) + ":" + cabecera.CLIENTE_NUMERO_DOCUMENTO;


                //NRO COMPROBANTE
                sheet.Cells["H3"].Value = $"{cabecera.SERIE_COMPROBANTE}-{cabecera.NUMERO_COMPROBANTE}";

                //FECHA
                sheet.Cells["H4"].Value = cabecera.FECHA_VENTA.Value.ToString("dd/MM/yyyy");

                //insertan las filas
                int filaInicio = 8;
                var fila = 0;
                if (detalle.Count() > 1)
                    sheet.InsertRow(filaInicio + 1, detalle.Count() - 1, filaInicio);

                foreach (var dato in detalle)
                {

                    sheet.Cells[$"B{filaInicio + fila}"].Value = dato.CANTIDAD;
                    sheet.Cells[$"C{filaInicio + fila}"].Value = $"{dato.CODIGO}-{dato.NOMBRE}-{dato.DETALLE}";
                    sheet.Cells[$"H{filaInicio + fila}"].Value = dato.PRECIO_VENTA;

                    sheet.Cells[$"I{filaInicio + fila}"].Formula = $"B{filaInicio + fila}*H{filaInicio + fila}";//P.TOTAL

                    fila++;
                }
                sheet.Cells[$"I{filaInicio + fila}"].Formula = $"SUM(I{filaInicio}:I{filaInicio + fila - 1})";//TOTAL
                return excel.GetAsByteArray();
            }
        }

        #endregion

        #region GENERAR CODIGO QR

        public byte[] GenerarCodigoQr(facturador_sunat comprobante)
        {
            byte[] byteQr = null;
            try
            {
                //var tipDocEmisor = "";
                //var rucEmisor = "";
                //var tipDocReceptor = "";
                //var rucReceptor = "";
                var tipDocuArchivo = comprobante.TIP_DOCU;
                //var SerieNroDocuCdp = "";
                //var fechaEmision = "";
                //var montoIgv = "";
                //var montoCdp = "";
                //var digest = "";

                //*************Datos del Comprobante*******************
                //var fileXml = $"{Path.Combine(Configuracion.GetXmlFirmadoPathFile, comprobante.NOM_ARCH)}.xml";//En la version SFS 1.3, genera caracteres extraños : --&gt;
                var fileXml = $"{Path.Combine(Configuracion.GetXmlParseadoPathFile, comprobante.NOM_ARCH)}.xml";
                if (!File.Exists(fileXml))
                {
                    throw new Exception("Aún no se ha generado el archivo XML y Emviado a SUNAT");
                }
                XDocument xdoc = XDocument.Load(fileXml);

                //1
                //var tipDocEmisorAsync = GetSupplierElementAsync(xdoc, Funciones.cbcInvoice("AdditionalAccountID"));
                var accountingSupplier = xdoc.Root.Element(Funciones.cacInvoice("AccountingSupplierParty")).Element(Funciones.cacInvoice("Party")).Element(Funciones.cacInvoice("PartyIdentification"));
                var tipDocEmisorAsync = accountingSupplier.Element(Funciones.cbcInvoice("ID")).Attribute("schemeID").Value;
                var rucEmisorAsync = accountingSupplier.Element(Funciones.cbcInvoice("ID")).Value;


                //2
                var accountingCustomer = xdoc.Root.Element(Funciones.cacInvoice("AccountingCustomerParty")).Element(Funciones.cacInvoice("Party")).Element(Funciones.cacInvoice("PartyIdentification"));
                var tipDocReceptorAsync = accountingCustomer.Element(Funciones.cbcInvoice("ID")).Attribute("schemeID").Value;
                var rucReceptorAsync = accountingCustomer.Element(Funciones.cbcInvoice("ID")).Value;

                //3
                var SerieNroDocuCdpAsync = xdoc.Root.Element(Funciones.cbcInvoice("ID")).Value;
                var fechaEmisionAsync = xdoc.Root.Element(Funciones.cbcInvoice("IssueDate")).Value;

                //4 Monto Igv
                var montoIgvAsync = GetMontoIgv(xdoc);

                //5 Obtenermos el monto a pagar
                var montoCdpAsync = GetMontoAPagar(xdoc);


                //6 Buscar la Firma Digital de los UBLExtensions
                var digestAsync = GetDigest(xdoc);

                //7 Se ejecutan los metodos
                //Task.WhenAll(tipDocEmisorAsync,
                //            rucEmisorAsync,
                //            tipDocReceptorAsync,
                //            rucReceptorAsync,
                //            SerieNroDocuCdpAsync,
                //            fechaEmisionAsync,
                //            montoIgvAsync,
                //            montoCdpAsync,
                //            digestAsync);
                //Task.WhenAll(tipDocEmisorAsync);

                //*****************************************************

                //*************Config Codigo de QR*******************
                var barcode = new BarcodeWriter()
                {
                    Format = BarcodeFormat.QR_CODE,
                    Options =
                    {
                        Width = 160,
                        Height = 160,
                    }

                };
                barcode.Options.Hints.Add(new KeyValuePair<EncodeHintType, object>(EncodeHintType.ERROR_CORRECTION, ErrorCorrectionLevel.Q));
                barcode.Options.Hints.Add(new KeyValuePair<EncodeHintType, object>(EncodeHintType.CHARACTER_SET, "utf-8"));
                barcode.Options.Hints.Add(EncodeHintType.MARGIN, 2);
                //*****************************************************

                //*************Guardamos el codigo de barra*******************
                //var bitmap = barcode.Write("6|20601378030|1|-|03|B001-00000095|2018-01-10||28.00|SFjJt42/wkUPbZuRvy0ZMit80Uw=");
                var content = string.Format("{0}|{1}|{2}|{3}|{4}|{5}|{6}|{7}|{8}|{9}",
                                            tipDocEmisorAsync,
                                            rucEmisorAsync,
                                            tipDocReceptorAsync,
                                            rucReceptorAsync,
                                            tipDocuArchivo,
                                            SerieNroDocuCdpAsync,
                                            fechaEmisionAsync,
                                            montoIgvAsync,
                                            montoCdpAsync,
                                            digestAsync);

                var bitmap = barcode.Write(content);

                var fileJpeg = string.Format("{0}.jpeg", Path.Combine(Configuracion.GetCodigoQrPathFile, comprobante.NOM_ARCH));
                bitmap.Save(fileJpeg, ImageFormat.Jpeg);

                using (var ms = new MemoryStream())
                {
                    bitmap.Save(ms, ImageFormat.Jpeg);
                    byteQr = ms.ToArray();
                }

                //Guardamos el codigo HASH
                var fileHash = string.Format("{0}.txt", Path.Combine(Configuracion.GetCodigoHashPathFile, comprobante.NOM_ARCH));
                if (!File.Exists(fileHash))
                {
                    File.WriteAllText(fileHash, digestAsync);
                }
                //*****************************************************
            }
            catch (Exception ex)
            {
                ex.WriteLogExeption();
            }

            return byteQr;
        }
        //private async Task<string> GetTipDocEmisorAsync(IEnumerable<XElement> elements)
        //{
        //    var result=elements.Descendants(Funciones.cbcInvoice("AdditionalAccountID")).FirstOrDefault().Value;
        //    return await Task.FromResult(result);
        //}
        //private async Task<string> GetRucEmisorAsync(IEnumerable<XElement> elements)
        //{
        //    var result = elements.Descendants(Funciones.cbcInvoice("CustomerAssignedAccountID")).FirstOrDefault().Value;
        //    return await Task.FromResult(result);
        //}
        private async Task<string> GetDigestAsync(XDocument xdoc)
        {
            var uBLExtensionsList = (from el in xdoc.Descendants(Funciones.extInvoice("UBLExtensions")).Descendants(Funciones.extInvoice("UBLExtension"))
                                     select el).ToList();
            var digest = "";
            foreach (var uBLExtensions in uBLExtensionsList)
            {
                var signature = (from el in uBLExtensions.Descendants(Funciones.extInvoice("ExtensionContent"))
                                    .Descendants(Funciones.dsInvoice("Signature"))
                                 select el).FirstOrDefault();
                if (signature != null)
                {
                    digest = (from el in signature.Descendants(Funciones.dsInvoice("SignedInfo"))
                                .Descendants(Funciones.dsInvoice("Reference"))
                                .Descendants(Funciones.dsInvoice("DigestValue"))
                              select el.Value).FirstOrDefault();
                }
            }

            var result = digest;
            return await Task.FromResult(result);
        }
        private string GetDigest(XDocument xdoc)
        {
            var uBLExtensionsList = (from el in xdoc.Descendants(Funciones.extInvoice("UBLExtensions")).Descendants(Funciones.extInvoice("UBLExtension"))
                                     select el).ToList();
            var digest = "";
            foreach (var uBLExtensions in uBLExtensionsList)
            {
                var signature = (from el in uBLExtensions.Descendants(Funciones.extInvoice("ExtensionContent"))
                                    .Descendants(Funciones.dsInvoice("Signature"))
                                 select el).FirstOrDefault();
                if (signature != null)
                {
                    digest = (from el in signature.Descendants(Funciones.dsInvoice("SignedInfo"))
                                .Descendants(Funciones.dsInvoice("Reference"))
                                .Descendants(Funciones.dsInvoice("DigestValue"))
                              select el.Value).FirstOrDefault();
                }
            }

            var result = digest;
            return result;
        }
        private async Task<string> GetMontoAPagarAsync(XDocument xdoc)
        {
            var montoCdp = (from el in xdoc.Descendants(Funciones.cacInvoice("LegalMonetaryTotal"))
                           .Descendants(Funciones.cbcInvoice("PayableAmount"))
                            select el.Value).FirstOrDefault();

            var result = montoCdp;
            return await Task.FromResult(result);
        }
        private string GetMontoAPagar(XDocument xdoc)
        {
            var montoCdp = (from el in xdoc.Descendants(Funciones.cacInvoice("LegalMonetaryTotal"))
                           .Descendants(Funciones.cbcInvoice("PayableAmount"))
                            select el.Value).FirstOrDefault();

            var result = montoCdp;
            return result;
        }
        private async Task<string> GetMontoIgvAsync(XDocument xdoc)
        {
            var taxTotalList = xdoc.Root.Elements(Funciones.cacInvoice("TaxTotal"));
            var montoIgv = "";

            foreach (var taxTotal in taxTotalList)
            {
                var tipoImpuesto = (from el in taxTotal.Descendants(Funciones.cacInvoice("TaxSubtotal"))
                                    .Descendants(Funciones.cacInvoice("TaxCategory"))
                                    .Descendants(Funciones.cacInvoice("TaxScheme"))
                                    .Descendants(Funciones.cbcInvoice("Name"))
                                    select el.Value).FirstOrDefault();
                if (tipoImpuesto.ToUpper() == "IGV")
                {
                    montoIgv = (from el in taxTotal.Descendants(Funciones.cacInvoice("TaxSubtotal"))
                                .Descendants(Funciones.cbcInvoice("TaxAmount"))
                                select el.Value).FirstOrDefault();
                }
            }
            var result = montoIgv;
            return await Task.FromResult(result);
        }
        private string GetMontoIgv(XDocument xdoc)
        {
            var taxTotalList = xdoc.Root.Elements(Funciones.cacInvoice("TaxTotal"));
            var montoIgv = "";

            foreach (var taxTotal in taxTotalList)
            {
                var tipoImpuesto = (from el in taxTotal.Descendants(Funciones.cacInvoice("TaxSubtotal"))
                                    .Descendants(Funciones.cacInvoice("TaxCategory"))
                                    .Descendants(Funciones.cacInvoice("TaxScheme"))
                                    .Descendants(Funciones.cbcInvoice("Name"))
                                    select el.Value).FirstOrDefault();
                if (tipoImpuesto.ToUpper() == "IGV")
                {
                    montoIgv = (from el in taxTotal.Descendants(Funciones.cacInvoice("TaxSubtotal"))
                                .Descendants(Funciones.cbcInvoice("TaxAmount"))
                                select el.Value).FirstOrDefault();
                }
            }
            var result = montoIgv;
            return result;
        }
        private async Task<string> GetElementFromRootAsync(XDocument xdoc, string elementName)
        {
            var result = xdoc.Root.Element(elementName).Value;
            return await Task.FromResult(result);
        }
        private async Task<string> GetElementAsync(IEnumerable<XElement> elements, string elementName)
        {
            var result = elements.Descendants(elementName).FirstOrDefault().Value;
            return await Task.FromResult(result);
        }
        private async Task<string> GetSupplierElementAsync(XDocument xdoc, string elementName)
        {
            var elements = (from el in xdoc.Descendants(Funciones.cacInvoice("AccountingSupplierParty"))
                            select el).ToList();
            var result0 = elements.Descendants(elementName).FirstOrDefault();
            var result = elements.Descendants(elementName).FirstOrDefault().Value;
            return await Task.FromResult(result);
        }
        private async Task<string> GetCustomerElementAsync(XDocument xdoc, string elementName)
        {
            var elements = (from el in xdoc.Descendants(Funciones.cacInvoice("AccountingCustomerParty"))
                            select el).ToList();

            var result = elements.Descendants(elementName).FirstOrDefault().Value;
            return await Task.FromResult(result);
        }
        public byte[] GenerarCodigoPdf147(facturador_sunat comprobante)
        {
            byte[] byteQr = null;
            try
            {
                //var tipDocEmisor = "";
                var rucEmisor = "";
                var tipDocReceptor = "";
                var rucReceptor = "";
                var tipDocuArchivo = comprobante.TIP_DOCU;
                var SerieNroDocuCdp = "";
                var fechaEmision = "";
                var montoIgv = "";
                var montoCdp = "";
                var digest = "";
                var signatureValue = "";

                //*************Datos del Comprobante*******************
                var fileXml = string.Format("{0}.xml", Path.Combine(Configuracion.GetXmlFirmadoPathFile, comprobante.NOM_ARCH));
                XDocument xdoc = XDocument.Load(fileXml);

                var accountingSupplierParty = (from el in xdoc.Descendants(Funciones.cacInvoice("AccountingSupplierParty"))
                                               select el).ToList();
                //tipDocEmisor = accountingSupplierParty.Descendants(Funciones.cbcInvoice("AdditionalAccountID")).FirstOrDefault().Value;
                rucEmisor = accountingSupplierParty.Descendants(Funciones.cbcInvoice("CustomerAssignedAccountID")).FirstOrDefault().Value;


                var accountingCustomerParty = (from el in xdoc.Descendants(Funciones.cacInvoice("AccountingCustomerParty"))
                                               select el).ToList();
                tipDocReceptor = accountingCustomerParty.Descendants(Funciones.cbcInvoice("AdditionalAccountID")).FirstOrDefault().Value;
                rucReceptor = accountingCustomerParty.Descendants(Funciones.cbcInvoice("CustomerAssignedAccountID")).FirstOrDefault().Value;

                SerieNroDocuCdp = xdoc.Root.Element(Funciones.cbcInvoice("ID")).Value;// (from el in xdoc.Descendants(Funciones.cbcInvoice("ID")) select el.Value).FirstOrDefault();
                fechaEmision = xdoc.Root.Element(Funciones.cbcInvoice("IssueDate")).Value;// (from el in xdoc.Descendants(Funciones.cbcInvoice("IssueDate")) select el.Value).FirstOrDefault();

                //Buscar el IGV dentro de los TaxTotal

                //var taxTotalList = (from el in xdoc.Descendants(Funciones.cacInvoice("TaxTotal"))
                //                    select el).ToList();
                var taxTotalList = xdoc.Root.Elements(Funciones.cacInvoice("TaxTotal"));

                foreach (var taxTotal in taxTotalList)
                {
                    var tipoImpuesto = (from el in taxTotal.Descendants(Funciones.cacInvoice("TaxSubtotal"))
                                        .Descendants(Funciones.cacInvoice("TaxCategory"))
                                        .Descendants(Funciones.cacInvoice("TaxScheme"))
                                        .Descendants(Funciones.cbcInvoice("Name"))
                                        select el.Value).FirstOrDefault();
                    if (tipoImpuesto.ToUpper() == "IGV")
                    {
                        montoIgv = (from el in taxTotal.Descendants(Funciones.cacInvoice("TaxSubtotal"))
                                    .Descendants(Funciones.cbcInvoice("TaxAmount"))
                                    select el.Value).FirstOrDefault();
                    }
                }
                //Obtenermos el monto a pagar
                montoCdp = (from el in xdoc.Descendants(Funciones.cacInvoice("LegalMonetaryTotal"))
                            .Descendants(Funciones.cbcInvoice("PayableAmount"))
                            select el.Value).FirstOrDefault();

                //Buscar la Firma Digital de los UBLExtensions

                var uBLExtensionsList = (from el in xdoc.Descendants(Funciones.extInvoice("UBLExtensions")).Descendants(Funciones.extInvoice("UBLExtension"))
                                         select el).ToList();

                foreach (var uBLExtensions in uBLExtensionsList)
                {
                    var signature = (from el in uBLExtensions.Descendants(Funciones.extInvoice("ExtensionContent"))
                                        .Descendants(Funciones.dsInvoice("Signature"))
                                     select el).FirstOrDefault();
                    if (signature != null)
                    {
                        digest = (from el in signature.Descendants(Funciones.dsInvoice("SignedInfo"))
                                    .Descendants(Funciones.dsInvoice("Reference"))
                                    .Descendants(Funciones.dsInvoice("DigestValue"))
                                  select el.Value).FirstOrDefault();

                        signatureValue = (from el in signature.Descendants(Funciones.dsInvoice("SignatureValue"))
                                          select el.Value).FirstOrDefault();
                    }
                }
                //*****************************************************

                //*************Config Codigo de QR*******************
                var barcode = new BarcodeWriter()
                {
                    Format = BarcodeFormat.PDF_417,
                    Options =
                    {
                        Width = 390,
                        Height = 90,
                    }

                };

                barcode.Options.Hints.Add(EncodeHintType.ERROR_CORRECTION, PDF417ErrorCorrectionLevel.L5);
                barcode.Options.Hints.Add(EncodeHintType.PDF417_COMPACTION, Compaction.BYTE);
                barcode.Options.Hints.Add(EncodeHintType.MARGIN, 3);
                //*****************************************************

                //*************Guardamos el codigo de barra*******************
                var content = string.Format("{0}|{1}|{2}|{3}|{4}|{5}|{6}|{7}|{8}|{9}",
                                            rucEmisor,
                                            tipDocuArchivo,
                                            SerieNroDocuCdp,
                                            montoIgv,
                                            montoCdp,
                                            fechaEmision,
                                            tipDocReceptor,
                                            rucReceptor,
                                            digest,
                                            signatureValue);

                var bitmap = barcode.Write(content);

                var file = string.Format("{0}.jpeg", Path.Combine(Configuracion.GetCodigoPdf41PathFile, comprobante.NOM_ARCH));
                bitmap.Save(file, ImageFormat.Jpeg);

                using (var ms = new MemoryStream())
                {
                    bitmap.Save(ms, ImageFormat.Jpeg);
                    byteQr = ms.ToArray();
                }

                //Guardamos el codigo HASH
                var fileHash = string.Format("{0}.txt", Path.Combine(Configuracion.GetCodigoHashPathFile, comprobante.NOM_ARCH));
                if (!File.Exists(fileHash))
                {
                    File.WriteAllText(fileHash, digest);
                }
                //*****************************************************
            }
            catch (Exception ex)
            {
                ex.WriteLogExeption();
            }

            return byteQr;
        }


        #endregion



    }
}

