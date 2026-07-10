using System;
using System.Collections.Generic;
using VENTAS.Dominio.Entidades;
using VENTAS.Dominio.EntidadesTransaccionales;
using VENTAS.Infraestructura.Dao;
using VENTAS.Infraestructura.Helper;
using VENTAS.Dominio.Interfaces;
using System.Configuration;
using System.Dynamic;
using System.IO;
using System.Linq;
using System.Text;
using VENTAS.Dominio.Enumerados;
using System.Threading.Tasks;

namespace VENTAS.Infraestructura.Repositorio
{

    public class Nota_creditoRepository : INota_creditoRepository
    {
        public PaginadoResponse<nota_credito_listar> ListarPaginado(PaginadoRequest<nota_credito_filtro> entidad)
        {
            var response = new PaginadoResponse<nota_credito_listar>() { StateResult = true };
            try
            {
                var result = new SqlAdapter().Paginar<nota_credito_listar>("USP_SEL_NOTA_CREDITO_PAGINAR",
                                        entidad.Data.ID_SUCURSAL,
                                        entidad.Data.NUMERO_COMPROBANTE,
                                        entidad.Data.FECHA_EMISION,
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

        public venta_listar ObtenerVenta(nota_credito_filtro data)
        {
            var response = new venta_listar();
            try
            {
                var result = new SqlAdapter().Dar<venta_listar>("USP_SEL_NOTA_CREDITO_VENTA", data.ID_SUCURSAL,
                                        data.SERIE_COMPROBANTE_VENTA,
                                        data.NUMERO_COMPROBANTE_VENTA);

                response = result;
            }
            catch (Exception ex)
            {
                ex.WriteLogExeption();
            }
            return response;
        }
        public IEnumerable<pedido_detalle_registrar> ObtenerVentaDetalle(venta entidad)
        {
            IEnumerable<pedido_detalle_registrar> response = null;
            try
            {
                var data = new SqlAdapter().Listar<pedido_detalle_registrar>("USP_SEL_NOTA_CREDITO_VENTA_DETALLE", entidad.ID_VENTA);

                response = data;
            }
            catch (Exception ex)
            {
                ex.WriteLogExeption();
                throw ex;

            }
            return response;
        }
        public nota_credito Insertar(nota_credito_registrar data)
        {
            var response = new nota_credito();
            try
            {
                var result = new SqlAdapter().Dar<nota_credito>("USP_INS_NOTA_CREDITO",
                                                        data.ID_NOTA_CREDITO,
                                                        data.ID_SUCURSAL,
                                                        data.ID_TIPO_OPERACION_NOTA,
                                                        data.ID_VENTA,
                                                        data.ID_TIPO_COMPROBANTE_VENTA,
                                                        data.FECHA_EMISION,
                                                        data.ID_TIPO_MOTIVO_SUSTENTO,
                                                        data.MOTIVO_SUSTENTO,
                                                        data.IMPUESTO,
                                                        data.TOTAL_VENTA,
                                                        data.DESCUENTO,
                                                        data.USUARIO_CREACION
                                                        );

                response = result;
            }
            catch (Exception ex)
            {
                ex.WriteLogExeption();
            }
            return response;
        }

        public bool InsertarDetalle(nota_credito_detalle_registrar data)
        {
            var response = false;
            try
            {
                var result = new SqlAdapter().ExecuteQuery("USP_INS_NOTA_CREDITO_DETALLE",
                                                        data.ID_SUCURSAL,
                                                        data.ID_NOTA_CREDITO_DETALLE,
                                                        data.ID_NOTA_CREDITO,
                                                        data.ID_ARTICULO,
                                                        data.CANTIDAD,
                                                        data.DETALLE,
                                                        data.PRECIO_VENTA,
                                                        data.DESCUENTO,
                                                        data.IMPUESTO,
                                                        data.CODIGO_TRIBUTO_IGV,
                                                        data.USUARIO_CREACION
                                                        );

                response = result > 0;

            }
            catch (Exception ex)
            {
                ex.WriteLogExeption();
            }
            return response;
        }

        #region SUNAT
        public void GenerarArchivoPlano(nota_credito_registrar data)
        {
            try
            {
                var directoryPath = ConfigurationManager.AppSettings["FACT.VENTAS.PLANOS"];

                dynamic cab = new ExpandoObject();
                var tipoComprobanteSunat = TipoComprobanteSunat.NOTA_CREDITO;

                //*****************CABECERA- ARCHIVO .NOT*******************//

                cab.tipOperacion = "0101";//segun catalogo 51--01
                cab.fecEmision = data.FECHA_EMISION.ToString("yyyy-MM-dd");//02
                cab.horEmision = DateTime.Now.ToString("hh:mm:ss");//FS-v1.2  03
                cab.codLocalEmisor = 0;//05

                cab.tipDocUsuario = string.IsNullOrEmpty(data.TIPO_DOCUMENTO_CLIENTE) ? "0" : data.TIPO_DOCUMENTO_CLIENTE;//06
                cab.numDocUsuario = string.IsNullOrEmpty(data.NUMERO_DOCUMENTO_CLIENTE) ? "-" : data.NUMERO_DOCUMENTO_CLIENTE;//07
                cab.rznSocialUsuario = string.IsNullOrEmpty(data.CLIENTE_NOMBRE_SIMPLE) ? "---" : data.CLIENTE_NOMBRE_SIMPLE.Trim();//08
                cab.tipMoneda = string.IsNullOrEmpty(data.TIPO_MONEDA) ? "PEN" : data.TIPO_MONEDA; //"PEN";//09

                cab.codMotivo = data.ID_TIPO_MOTIVO_SUSTENTO;
                cab.desMotivo = data.MOTIVO_SUSTENTO;
                cab.tipDocAfectado= data.ID_TIPO_COMPROBANTE_VENTA == TipoComprobanteVenta.BOLETA_ELECTRONICA ? TipoComprobanteSunat.BOLETA : TipoComprobanteSunat.FACTURA;
                cab.numDocAfectado = $"{data.SERIE_COMPROBANTE_VENTA}-{data.NUMERO_COMPROBANTE_VENTA}";

                cab.sumTotTributos = data.IMPUESTO!=null?data.IMPUESTO.Value.ToString("#0.00"):"0.00";//"0.00";//FS-v1.2  10
                cab.sumTotValVenta = (data.TOTAL_VENTA - data.IMPUESTO).Value.ToString("#0.00");//data.TOTAL_VENTA.Value.ToString("#0.00");// FS - v1.2  11
                cab.sumPrecioVenta = (data.TOTAL_VENTA + data.IMPUESTO).Value.ToString("#0.00");// FS - v1.2  12

                cab.sumDescTotal = "0.00";// FS - v1.2  13  // probar esto para cuando se dan regalos
                cab.sumOtrosCargos = "0.00";//FS-v1.2  14
                cab.sumTotalAnticipos = "0.00";//FS-v1.2  15

                cab.sumImpVenta = (data.TOTAL_VENTA + data.IMPUESTO).Value.ToString("#0.00");// FS - v1.2  16
                cab.ublVersionId = "2.1";//FS-v1.2  17
                cab.customizationId = "2.0";//FS-v1.2  18


                var nameCab =$"{data.RUC_SUCURSAL}-{tipoComprobanteSunat}-{data.SERIE_COMPROBANTE}-{data.NUMERO_COMPROBANTE}.NOT";
                var fileNot = Path.Combine(directoryPath, nameCab);
                var contentCab = string.Format("{0}|{1}|{2}|{3}|{4}|{5}|{6}|{7}|{8}|{9}|{10}|{11}|{12}|{13}|{14}|{15}|{16}|{17}|{18}|{19}|{20}|"
                                            , cab.tipOperacion, cab.fecEmision, cab.horEmision, cab.codLocalEmisor//4
                                            , cab.tipDocUsuario, cab.numDocUsuario, cab.rznSocialUsuario, cab.tipMoneda//8
                                            , cab.codMotivo, cab.desMotivo, cab.tipDocAfectado, cab.numDocAfectado//12
                                            , cab.sumTotTributos, cab.sumTotValVenta, cab.sumPrecioVenta//15
                                            , cab.sumDescTotal, cab.sumOtrosCargos, cab.sumTotalAnticipos//18
                                            , cab.sumImpVenta, cab.ublVersionId, cab.customizationId);


                //*****************DETALLE - ARCHIVO .DET*******************//

                //dynamic detJson = new ExpandoObject();
                var contentDet = new StringBuilder();
                var indexDet = 1;
                foreach (var pedido in data.Detalle)
                {
                    dynamic item = new ExpandoObject();

                    item.codUnidadMedida = string.IsNullOrEmpty(pedido.CODIGO_UNIDAD_MEDIDA) ? "NIU" : pedido.CODIGO_UNIDAD_MEDIDA;
                    item.ctdUnidadItem = pedido.CANTIDAD.Value.ToString("#0.00");
                    item.codProducto = pedido.CODIGO;//03
                    item.codProductoSUNAT = string.IsNullOrEmpty(pedido.CODIGO_PRODUCTO_SUNAT) ? "-" : pedido.CODIGO_PRODUCTO_SUNAT;
                    item.desItem = pedido.NOMBRE.Trim() + (string.IsNullOrEmpty(pedido.DETALLE) ? "" : " - " + pedido.DETALLE.Trim());
                    item.mtoValorUnitario = (pedido.PRECIO_VENTA - pedido.IMPUESTO).Value.ToString("#0.00");//posicion 6
                    item.sumTotTributosItem = pedido.IMPUESTO.Value.ToString("#0.00");


                    item.codTriIGV = pedido.CODIGO_TRIBUTO_IGV;//"9997";//08- FS-v1.2. 
                    item.mtoIgvItem = pedido.IMPUESTO.Value.ToString("#0.00");//09
                    item.mtoBaseIgvItem = pedido.CODIGO_TRIBUTO_IGV != CodigoTipoTributoIgv.GRA ? ((pedido.PRECIO_VENTA - pedido.IMPUESTO) * pedido.CANTIDAD).Value.ToString("#0.00") : "0.00";//posicion 10
                    item.nomTributoIgvItem = pedido.CODIGO_TRIBUTO_IGV.GetNombreTibutoIgv();//"EXO";//11- FS-v1.2. CATALOGO 05 -name. 
                    item.codTipTributoIgvItem = pedido.CODIGO_TRIBUTO_IGV.GetCodigoTipoTibutoIgv();//"VAT";//"9997";//12- FS-v1.2. lo mismo que 08
                    item.tipAfeIGV = pedido.CODIGO_TRIBUTO_IGV.GetTipoAfectaIgv();//data.IMPUESTO > 0 ? TipoAfectacionIGV.Gravado_Operacion_Onerosa : TipoAfectacionIGV.Exonerado_Operacion_Onerosa;//13 - falta definir cuando es gratuito - CATALOGO 07
                    item.porIgvItem = data.PORCENTAJE_IGV.Value.ToString("#0.00");//data.IMPUESTO.Value.ToString("#0.00");//14- FS-v1.2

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

                    item.mtoPrecioVentaUnitario = (pedido.PRECIO_VENTA + pedido.IMPUESTO).Value.ToString("#0.00");//pedido.PRECIO_VENTA.Value.ToString("#0.00");//28- FS-v1.2//aca poner el descuento o regalo
                    item.mtoValorVentaItem = (pedido.PRECIO_VENTA * pedido.CANTIDAD).Value.ToString("#0.00");//29
                    item.mtoValorReferencialUnitario = "0";//30 -Valor REFERENCIAL unitario (gratuitos) 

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

                var nameDet = string.Format("{0}-{1}-{2}-{3}.DET", data.RUC_SUCURSAL, tipoComprobanteSunat, data.SERIE_COMPROBANTE, data.NUMERO_COMPROBANTE);
                var fileDet = Path.Combine(directoryPath, nameDet);
                //var contentDet = JsonConvert.SerializeObject(detJson);


                //*****************LEYENDA*******************//

                var nameLey = string.Format("{0}-{1}-{2}-{3}.LEY", data.RUC_SUCURSAL, tipoComprobanteSunat, data.SERIE_COMPROBANTE, data.NUMERO_COMPROBANTE);
                var fileLey = Path.Combine(directoryPath, nameLey);
                var contentLey = new StringBuilder();

                contentLey.AppendLine(string.Format("{0}|{1}|", "1000", Funciones.ConvertNumericToGlosa((data.TOTAL_VENTA + data.IMPUESTO).Value)));


                //*****************TRIBUTOS*******************//
                var listaTributoIgv = data.Detalle
                                           .GroupBy(x => new { x.CODIGO_TRIBUTO_IGV })
                                           .Select(g => new
                                           {
                                               CODIGO_TRIBUTO_IGV = g.Key.CODIGO_TRIBUTO_IGV,
                                               PRECIO_VENTA = g.Sum(p => (p.PRECIO_VENTA - p.IMPUESTO) * p.CANTIDAD),
                                               IMPUESTO = g.Sum(p => p.IMPUESTO)
                                           });

                var nameTri = string.Format("{0}-{1}-{2}-{3}.TRI", data.RUC_SUCURSAL, tipoComprobanteSunat, data.SERIE_COMPROBANTE, data.NUMERO_COMPROBANTE);
                var fileTri = Path.Combine(directoryPath, nameTri);
                var contenTri = new StringBuilder();

                foreach (var tributo in listaTributoIgv)
                {
                    contenTri.AppendLine(string.Format("{0}|{1}|{2}|{3}|{4}|",
                        tributo.CODIGO_TRIBUTO_IGV,
                        tributo.CODIGO_TRIBUTO_IGV.GetNombreTibutoIgv(),
                        tributo.CODIGO_TRIBUTO_IGV.GetCodigoTipoTibutoIgv(),
                        //data.ID_TIPO_COMPROBANTE_VENTA == TipoComprobanteVenta.BOLETA_ELECTRONICA && tributo.CODIGO_TRIBUTO_IGV == "9997" ? "0.00":tributo.PRECIO_VENTA.Value.ToString("#0.00"),
                        tributo.PRECIO_VENTA.Value.ToString("#0.00"),
                        tributo.IMPUESTO.Value.ToString("#0.00")
                        ));
                }


                //*****************ESCRITURA DE ARCHIVOS*******************//
                //NOT
                using (StreamWriter w = new StreamWriter(fileNot, true))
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
                var exCustom=new Exception($"N°:{data.SERIE_COMPROBANTE_VENTA}-{data.NUMERO_COMPROBANTE_VENTA}; Detalle{ex.Message}");
                exCustom.WriteLogExeption();

            }


        }
        public bool ActualizarEstadoSunat(nota_credito_registrar entidad)
        {
            bool response = false;
            var sqlAdapter = new SqlAdapter();
            try
            {

                var id = sqlAdapter.ExecuteQuery("UPD_NOTA_CREDITO_ESTADO_SUNAT",
                                              entidad.ID_NOTA_CREDITO,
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

        public async Task<boleta_nota_credito_cabecera> ComprobanteCabeceraAsync(string id)
        {
            var response = new boleta_nota_credito_cabecera();
            var sqlAdapter = new SqlAdapter();
            try
            {
                response = sqlAdapter.Dar<boleta_nota_credito_cabecera>("USP_RPT_NOTA_CREDITO_CABECERA", id);

            }
            catch (Exception ex)
            {
                ex.WriteLogExeption();
            }
            return await Task.FromResult(response);
        }
        public async Task<IEnumerable<boleta_nota_credito_detalle>> ComprobanteDetalleAsync(string id)
        {
            IEnumerable<boleta_nota_credito_detalle> response = null;
            var sqlAdapter = new SqlAdapter();
            try
            {
                response = sqlAdapter.Listar<boleta_nota_credito_detalle>("USP_RPT_NOTA_CREDITO_DETALLE", id);

            }
            catch (Exception ex)
            {
                ex.WriteLogExeption();
            }
            return await Task.FromResult(response);
        }
        #endregion
    }
}

