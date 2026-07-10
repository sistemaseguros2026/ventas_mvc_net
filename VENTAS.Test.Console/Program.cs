using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;
using System.Xml;
using VENTAS.Dominio.Entidades;
using VENTAS.Infraestructura.Certificado;
using System.Net.Mail;
using System.Net.Mime;
using System.Runtime.InteropServices;
using Ionic.Zip;
using VENTAS.Infraestructura.Helper;
using VENTAS.Infraestructura.Repositorio;
//using Gma.QrCodeNet.Encoding;
//using Gma.QrCodeNet.Encoding.Windows.Render;
using ZXing;
using ZXing.Common;
using ZXing.PDF417;
using ZXing.PDF417.Internal;
using ZXing.QrCode.Internal;
using Newtonsoft.Json.Linq;
using Newtonsoft.Json;
using VENTAS.Dominio.EntidadesTransaccionales;
using VENTAS.Dominio.Enumerados;
using VENTAS.Infraestructura.Dao;
using VENTAS.Servicio.Servicios;

namespace VENTAS.Test.Console
{
    class Program
    {
        static void Main(string[] args)
        {
            //GenerarArchivosPlanosNotaCredito();
            GenerarArchivosPlanos2();
            //Kardex();
            //VentaArticulosTopDetalle();
            //NotaCredito();
            //Kardex();
            //SendMail();

            //Sqlite();

            //SunatEnvio();
            //var result=SunatGenerarXml().Result;
            //var a = result;
            //ZipFile();

            //GenerateBarCode();
            //GenerateQr();
            //CheckHostFacturadorSUNAT();
            //var test = new Infraestructura.Repositorio.VentaRepository();
            //var xmlSinFirma = test.GenerarXmlBoletaSinFirma(new venta_registrar());
            //var firmaResponse = new FirmaResponse();

            //using (var firmaDigital = new FirmaDigitalClient())
            //{
            //    firmaResponse = firmaDigital.GetXmlFirmado(new FirmaRequest()
            //                                                {
            //                                                    pathFile = @"C:\sunat_archivos\sfs\CERT\cert_villiang.pfx",
            //                                                    password = "vwGcNgbaJgCpGPu9",
            //                                                    XmlSinFirma = xmlSinFirma

            //                                                });
            //}


            //var byteXmlFirmado = Encoding.Convert(Encoding.UTF8, Encoding.GetEncoding("ISO-8859-1"), Convert.FromBase64String(firmaResponse.XmlFirmado));
            //var xmlFirmado = new XmlDocument();
            //using (var msXmlFirmado = new MemoryStream(byteXmlFirmado))
            //{
            //    xmlFirmado.Load(msXmlFirmado);
            //}
            //xmlFirmado.Save(@"D:\xavi\VENTAS\SISTEMA\VENTAS\VENTAS.Presentacion.Web\PlantillasXml\NewXMLBoleta.xml");
        }
        public static void CheckHostFacturadorSUNAT()
        {
            var result = Uri.CheckHostName("http://localhost:9000");
        }
        public static void Sqlite()
        {
            var sql = new VentaRepository();
            sql.GetDatosFacturadorSunatDataBase(new facturador_sunat()
            {
                NUM_RUC = "20602378030",//"20602378030",
                TIP_DOCU = "03",
                NUM_DOCU = "B001-00000069",
                FEC_CARG = DateTime.Now.ToString("dd/MM/yyyy"),
                FEC_GENE = DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss"),
                DES_OBSE = "-",
                NOM_ARCH = string.Format("{0}-{1}-{2}-{3}", "20602378030", "03", "B001", "00000069"),
                IND_SITU = FacturadorSunatSituacion.XML_GENERADO,
                TIP_ARCH = "TXT",
                FIRM_DIGITAL = "-"
            });
        }
        public static async Task<SunatGenerarXmlResponse> SunatGenerarXml()
        {
            try
            {
                var content = new SunatGenerarXmlRequest()
                {
                    num_docu = "F001-00000321",
                    num_ruc = "20602378030",
                    tip_docu = "01"
                };
                var generarXml = new VentaRepository();
                var result = await generarXml.GenerarXmlFirmadoFacturadorSunatAsync(content);
                return result;
                //using (var client = new HttpClient())
                //{
                //    client.DefaultRequestHeaders.Accept.Clear();
                //    client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
                //    client.BaseAddress = new Uri("http://localhost:9000");

                //    //var content = new { num_docu= "F001-00000312", num_ruc= "20602378030", tip_docu="01" };
                //    var content = new SunatGenerarXmlRequest()
                //    {
                //        num_docu = "F001-00000312",
                //        num_ruc= "20602378030",
                //        tip_docu="01"
                //    };
                //    var result = await client.PostAsJsonAsync("/api/GenerarComprobante.htm", content);
                //    string resultContent = await result.Content.ReadAsStringAsync();
                //    var type = typeof(SunatGenerarXmlResponse);
                //    var response=JsonConvert.DeserializeObject(resultContent.ToString(), type);
                //    //JObject oJson = JObject.Parse(resultContent);

                //}
            }
            catch (Exception ex)
            {

                throw ex;
            }

        }
        public static void SunatEnvio()
        {
            var sql = new VentaRepository();
            sql.GenerarEnvioFacturadorSunatBoleta(new facturador_sunat()
            {
                NUM_RUC = "20602378030",
                TIP_DOCU = "03",
                NUM_DOCU = "B001-00000081",
                FEC_CARG = DateTime.Now.ToString("dd/MM/yyyy"),
                FEC_GENE = DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss"),
                DES_OBSE = "-",
                NOM_ARCH = string.Format("{0}-{1}-{2}-{3}", "20602378030", "03", "B001", "00000081"),
                IND_SITU = FacturadorSunatSituacion.XML_GENERADO,
                TIP_ARCH = "TXT",
                FIRM_DIGITAL = "-"
            });
        }
        public static void SendMail()
        {
            try
            {
                //MailMessage mail = new MailMessage();
                //SmtpClient SmtpServer = new SmtpClient("smtp.gmail.com");

                //mail.From = new MailAddress("almir616@gmail.com");
                //mail.To.Add("jcardenas@minedu.gob.pe");
                //mail.Subject = "Test Mail";
                //mail.Body = "Este es un correo de prueba";

                //SmtpServer.Port = 587;
                //SmtpServer.Credentials = new System.Net.NetworkCredential("jcardenas", "opep20176");
                //SmtpServer.EnableSsl = true;

                //SmtpServer.Send(mail);
                /************************************************************/
                //SmtpClient client = new SmtpClient();
                //client.Port = 587;
                //client.Host = "smtp.gmail.com";
                //client.EnableSsl = true;
                //client.Timeout = 10000;
                //client.DeliveryMethod = SmtpDeliveryMethod.Network;
                //client.UseDefaultCredentials = false;
                //client.Credentials = new System.Net.NetworkCredential("almir616@gmail.com", "4lm1rv13r1616");
                ////client.Credentials = new System.Net.NetworkCredential("jcardenas@minedu.gob.pe", "opep20176");

                //MailMessage mm = new MailMessage("almir616@gmail.com", "jcardenas@minedu.gob.pe", "test subject", "test body");
                //mm.BodyEncoding = UTF8Encoding.UTF8;
                //mm.DeliveryNotificationOptions = DeliveryNotificationOptions.OnFailure;

                //client.Send(mm);
                /***************************************************************/
                System.Net.Mail.SmtpClient mailClient = new System.Net.Mail.SmtpClient("smtp.gmail.com", 587);
                //System.Net.Mail.MailMessage MyMailMessage = new System.Net.Mail.MailMessage("almir616@gmail.com", "jcardenas@minedu.gob.pe","mail subject", "mail body");
                System.Net.Mail.MailMessage MyMailMessage = new System.Net.Mail.MailMessage("jcardenas@minedu.gob.pe", "almir616@gmail.com", "mail subject", "mail body");
                MyMailMessage.IsBodyHtml = false;

                //Proper Authentication Details need to be passed when sending email from gmail
                System.Net.NetworkCredential mailAuthentication = new System.Net.NetworkCredential("almir616@gmail.com", "4lm1rv13r1616");

                mailClient.DeliveryMethod = SmtpDeliveryMethod.Network;
                //mailClient.ServicePoint.Address;
                mailClient.EnableSsl = true;
                mailClient.UseDefaultCredentials = false;

                mailClient.Credentials = mailAuthentication;
                mailClient.Send(MyMailMessage);


                //**************************************************************************
                //MailMessage mail = new MailMessage();
                //SmtpClient SmtpServer = new SmtpClient("smtp.gmail.com");
                //mail.From = new MailAddress("your mail@gmail.com");
                //mail.To.Add("to_mail@gmail.com");
                //mail.Subject = "Test Mail - 1";
                //mail.Body = "mail with attachment";

                //System.Net.Mail.Attachment attachment;
                //attachment = new System.Net.Mail.Attachment("c:/textfile.txt");
                //mail.Attachments.Add(attachment);

                //SmtpServer.Port = 587;
                //SmtpServer.Credentials = new System.Net.NetworkCredential("your mail@gmail.com", "your password");
                //SmtpServer.EnableSsl = true;

                //SmtpServer.Send(mail);

                //**************************************************************************
                //System.Net.Mail.MailMessage msg = new System.Net.Mail.MailMessage();
                //msg.To.Add("destinatario@dominio.com");
                //msg.From = new MailAddress("micuenta@gmail.com", "Tu Nombre", Encoding.UTF8);
                //msg.Subject = "Prueba de correo a GMail";
                //msg.SubjectEncoding = System.Text.Encoding.UTF8;
                //msg.Body = "Cuerpo del mensaje";
                //msg.BodyEncoding = System.Text.Encoding.UTF8;
                //msg.IsBodyHtml = false; 

                ////Aquí es donde se hace lo especial
                //SmtpClient client = new SmtpClient();
                //client.Credentials = new System.Net.NetworkCredential("micuenta@gmail.com", "miclave");
                //client.Port = 587;
                //client.Host = "smtp.gmail.com";
                //client.EnableSsl = true; //Esto es para que vaya a través de SSL que es obligatorio con GMail
                //client.Send(msg);
            }
            catch (Exception ex)
            {
                throw ex;
            }



        }

        public static void ZipFile()
        {
            //ZIP
            using (var zip = new ZipFile())
            {
                //using (var ms=new MemoryStream())
                //{

                //}
                //zip.AddFile(fileName + ".xml", Configuracion.GetXmlFirmadoPathFile);
                zip.AddFile(@"C:\sunat_archivos\sfs\ENVIO\sunat_archivos\sfs\FIRMA\20602378030-03-B001-00000068.xml", "");
                var zipSavePath = Path.Combine(@"C:\sunat_archivos\sfs\ENVIO\Prueba.zip");
                zip.Save(zipSavePath);
            }
        }

        public static void GenerateBarCode()
        {

            /**********************************************************************/
            //var barcode = new BarcodeWriter()
            //{
            //    Format = BarcodeFormat.QR_CODE,
            //    Options =
            //    {
            //        Width = 160,
            //        Height = 160,
            //    }

            //};
            //barcode.Options.Hints.Add(EncodeHintType.ERROR_CORRECTION, ErrorCorrectionLevel.Q);
            //barcode.Options.Hints.Add(EncodeHintType.CHARACTER_SET, "utf-8");
            ////barcode.Options.Hints.Add(EncodeHintType.MARGIN, 2);

            //var bitmap = barcode.Write("6|20601378030|1|-|03|B001-00000095|2018-01-10||28.00|SFjJt42/wkUPbZuRvy0ZMit80Uw=");
            //bitmap.Save(DateTime.Now.ToString("HHmmss") + "B001-00000095.jpeg", ImageFormat.Jpeg);
            /**********************************************************************/
            /**********************************************************************/

            //var barcode = new BarcodeWriter()
            //{
            //    Format = BarcodeFormat.PDF_417,
            //    Options =
            //    {
            //        Width = 480,
            //        Height = 120,
            //    }

            //};

            //barcode.Options.Hints.Add(EncodeHintType.ERROR_CORRECTION, PDF417ErrorCorrectionLevel.L5);
            //barcode.Options.Hints.Add(EncodeHintType.PDF417_COMPACTION, Compaction.BYTE);
            //barcode.Options.Hints.Add(EncodeHintType.MARGIN, 4);
            ////var dimension=new Dimensions();
            ////barcode.Options.Hints.Add(new KeyValuePair<EncodeHintType, object>(EncodeHintType.PDF417_DIMENSIONS, dimension));

            //var bitmap = barcode.Write("6|20601378030|1|-|03|B001-00000095|2018-01-10||28.00|SFjJt42/wkUPbZuRvy0ZMit80Uw=");
            //bitmap.Save(DateTime.Now.ToString("HHmmss") + "B001-00000095.jpeg", ImageFormat.Jpeg);
            /**********************************************************************/
            var sql = new VentaRepository();
            //20602378030-01-F001-00000004
            sql.GenerarCodigoPdf147(new facturador_sunat()
            {
                NUM_RUC = "20602378030",
                TIP_DOCU = "01",
                NUM_DOCU = "F001-00000004",
                NOM_ARCH = string.Format("{0}-{1}-{2}-{3}", "20602378030", "01", "F001", "00000004"),

            });
            /**********************************************************************/


        }

        public static void GenerateQr()
        {


            var sql = new VentaRepository();
            //20602378030-01-F001-00000004
            sql.GenerarCodigoQr(new facturador_sunat()
            {
                TIP_DOCU = "03",
                NOM_ARCH = "20602378030-03-B001-00000726",

            });
            /**********************************************************************/


        }
        public static void Kardex()
        {
            var articulo = new ArticuloService(new ArticuloRepository());

            var kardex = articulo.kardex(new articulo_kardex_filter()
            {
                ID_SUCURSAL = "201810122117329CD7543341",
                ID_ARTICULO = 338,
                NOMBRE_ARTICULO = @"RED BLANCO 0.28 MM X 3'' X 100X100M / VILIANG"

            });

            if (kardex.Data.Length > 0)
            {
                using (var fileStream = new FileStream(@"D:\File\kardex\kardex" + DateTime.Now.ToString("HHmmss") + ".xlsx", FileMode.Create, FileAccess.Write))
                {
                    fileStream.Write(kardex.Data, 0, kardex.Data.Length);
                }
            }

        }

        public static void NotaCredito()
        {
            var sqlMng = new SqlAdapter();
            System.Console.WriteLine("Obteniendo sucursales");
            var sucursales = sqlMng.Listar<sucursal>("select ID_SUCURSAL,RAZON_SOCIAL,RUC from sucursal", CommandType.Text);

            foreach (var sucursal in sucursales)
            {
                System.Console.WriteLine("**********************************");
                System.Console.WriteLine($"Sucursal: {sucursal.RAZON_SOCIAL}");
                System.Console.WriteLine();
                System.Console.WriteLine("Obteniendo ventas anuladas");
                //var ventasAnuladas= sqlMng.Listar<venta>($"select * from venta where ID_VENTA = '20190213123949FB32D2E2E7'", CommandType.Text);
                var ventasAnuladas = sqlMng.Listar<venta>($"select * from venta where DADO_BAJA = 1 and ID_SUCURSAL = '{sucursal.ID_SUCURSAL}'", CommandType.Text);

                foreach (var anulada in ventasAnuladas)
                {
                    System.Console.WriteLine("-----------------------------");
                    System.Console.WriteLine($"Venta ID: {anulada.ID_VENTA} N°:{anulada.SERIE_COMPROBANTE}-{anulada.NUMERO_COMPROBANTE}");

                    System.Console.WriteLine("Obtiendo el detalle de la venta");
                    var venta = sqlMng.Dar<venta_listar>(GetQueryVenta(anulada.ID_VENTA), CommandType.Text);
                    var ventaDetalle = new Nota_creditoRepository().ObtenerVentaDetalle(new venta() { ID_VENTA = anulada.ID_VENTA });

                    var notaCreditoService = new Nota_creditoService(new Nota_creditoRepository(), new ArticuloRepository(), new Flujo_cajaRepository(), new VentaRepository());

                    System.Console.WriteLine("Insertando nota de credito");
                    var notaDetalle = ventaDetalle.Select(x => new nota_credito_detalle_registrar()
                    {
                        ID_ARTICULO = x.ID_ARTICULO,
                        CANTIDAD = x.CANTIDAD,
                        NOMBRE = x.NOMBRE,
                        DETALLE = x.DETALLE,
                        PRECIO_VENTA = x.PRECIO_VENTA,
                        DESCUENTO = x.DESCUENTO ?? 0,
                        IMPUESTO = x.IMPUESTO ?? 0,
                        CODIGO_TRIBUTO_IGV = x.CODIGO_TRIBUTO_IGV

                    });
                    var notaCreditoResponse = notaCreditoService.NotaCreditoElectronicaInsert(
                            new TransactionEntityRequest<nota_credito_registrar>()
                            {
                                Data = new nota_credito_registrar()
                                {
                                    ID_SUCURSAL = sucursal.ID_SUCURSAL,
                                    RUC_SUCURSAL = sucursal.RUC,
                                    //-----------------
                                    MOTIVO_SUSTENTO = "Error al generar la venta",
                                    ID_TIPO_OPERACION_NOTA = "0101",//VENTA INTERNA
                                    ID_TIPO_MOTIVO_SUSTENTO = MotivoSustento.ANULACION_OPERACION,
                                    USUARIO_CREACION = "ADMIN",

                                    //-------------------
                                    ID_VENTA = venta.ID_VENTA,
                                    SERIE_COMPROBANTE_VENTA = venta.SERIE_COMPROBANTE,
                                    NUMERO_COMPROBANTE_VENTA = venta.NUMERO_COMPROBANTE,
                                    ID_TIPO_COMPROBANTE_VENTA = venta.ID_TIPO_COMPROBANTE_VENTA,
                                    IMPUESTO = venta.IMPUESTO ?? 0,
                                    TOTAL_VENTA = venta.TOTAL_VENTA,
                                    DESCUENTO = venta.DESCUENTO ?? 0,
                                    PORCENTAJE_IGV = 0,
                                    //--------------------
                                    TIPO_DOCUMENTO_CLIENTE = venta.ID_TIPO_DOCUMENTO_CLIENTE,
                                    NUMERO_DOCUMENTO_CLIENTE = venta.NUMERO_DOCUMENTO_CLIENTE,
                                    CLIENTE_NOMBRE_SIMPLE = venta.CLIENTE_NOMBRE_SIMPLE,
                                    //-------------------
                                    Detalle = notaDetalle
                                },
                                UsuarioId = "ADMIN"
                            });

                    if (notaCreditoResponse.StateResult)
                    {
                        System.Console.WriteLine("Insertado con EXITO");
                    }
                    else
                    {

                        System.Console.WriteLine("FALLÓ");
                        try
                        {
                            throw new Exception($"VENTA:{anulada.SERIE_COMPROBANTE}-{anulada.NUMERO_COMPROBANTE}\r\nID_VENTA:{anulada.ID_VENTA}");
                        }
                        catch (Exception ex)
                        {
                            ex.WriteLogExeption();
                        }
                    }
                    System.Console.WriteLine("-----------------------------");
                }


            }
            System.Console.ReadLine();
        }

        public static string GetQueryVenta(string idVenta)
        {
            return "SELECT "
                    + "V.ID_VENTA"
                    + ",V.ID_PEDIDO"
                    + ",V.NOTA_CREDITO_ACTUAL"
                    + ",V.UBIGEO"
                    + ",V.ID_TIPO_VENTA"
                    + ",V.ID_TIPO_COMPROBANTE_VENTA"
                    + ",V.SERIE_COMPROBANTE"
                    + ",V.NUMERO_COMPROBANTE"
                    + ",ISNULL(V.TOTAL_VENTA_ACTUAL, V.TOTAL_VENTA)AS 'TOTAL_VENTA'"
                    + ",V.IMPUESTO"
                    + ",V.DESCUENTO"
                    + ",V.FECHA_VENTA"
                    + ",PER.ID_PERSONA AS 'ID_CLIENTE'"
                    + ",ISNULL(PER.NOMBRES, '')            AS 'NOMBRES_CLIENTE'"
                    + ",ISNULL(PER.APELLIDO_PATERNO, '')   AS 'APELLIDO_PATERNO_CLIENTE'"
                    + ",ISNULL(PER.APELLIDO_MATERNO, '')   AS 'APELLIDO_MATERNO_CLIENTE'"
                    + ",PER.ID_TIPO_DOCUMENTO AS 'ID_TIPO_DOCUMENTO_CLIENTE'"
                    + ",ISNULL(PER.NUMERO_DOCUMENTO, '')    AS 'NUMERO_DOCUMENTO_CLIENTE'"
                    + ",(CASE WHEN P.ID_TIPO_COMPROBANTE_VENTA IN ('3', '5') THEN"
                    + "     'RUC:' + PER.NUMERO_DOCUMENTO + '-' + PER.NOMBRES"
                    + "     ELSE"
                    + "     'DNI:' + PER.NUMERO_DOCUMENTO + '-' + PER.NOMBRES + ' ' + PER.APELLIDO_PATERNO + ' ' + PER.APELLIDO_MATERNO"
                    + " END"
                    + " )AS 'CLIENTE_NOMBRE'"
                    + ",(CASE WHEN P.ID_TIPO_COMPROBANTE_VENTA IN ('3', '5') THEN"
                    + "     PER.NOMBRES"
                    + "     ELSE"
                    + "     PER.NOMBRES + ' ' + PER.APELLIDO_PATERNO + ' ' + PER.APELLIDO_MATERNO"
                    + "     END"
                    + "     )AS 'CLIENTE_NOMBRE_SIMPLE'"
                    + ",PER.DIRECCION AS 'DIRECCION_CLIENTE'"
                    + "FROM pedido P"
                    + "     INNER JOIN venta V ON P.ID_PEDIDO = V.ID_PEDIDO"
                    + "     LEFT JOIN persona PER ON P.ID_CLIENTE = PER.ID_PERSONA"
                    + "     WHERE V.ID_VENTA = '" + idVenta + "'";
        }

        public static void VentaArticulosTopDetalle()
        {
            var service = new ReporteService(new ReporteRepository());

            var lista = service.ObtenerVentaArticulosTopDetalle(new venta_articulos_top()
            {
                ID_SUCURSAL = "00010101000000A940D7BADB",
                TOP = 10,
                ORDENAR = 1,
                FECHA_INICIO = new DateTime(2019, 1, 1),
                FECHA_FIN = new DateTime(2019, 5, 2)
            });

            if (lista.Any())
            {
                var jsObject = JArray.FromObject(lista);
            }

        }

        public static void GenerarArchivosPlanos()
        {//"F001-00000522"};//, 
            var comprobantes = new string[] { "F001-00002073", "F001-00002076", "F001-00002080", "F001-00002083","F001-00002104","F001-00002107","F001-00002112","F001-00002113" };
            var ventaRepository = new VentaRepository();
            var sql = new SqlAdapter();
            foreach (var comprobante in comprobantes)
            {
                //Cabecera
                var venta = sql.Dar<venta_registrar>("USP_UTIL_ARCHIVO_PLANO_CABECERA", comprobante);
                venta.Pedido=new pedido() {CLIENTE_NOMBRE = venta.CLIENTE_NOMBRE_SIMPLE};
                //Detalle
                venta.PedidoDetalle= sql.Listar<pedido_detalle_registrar>("USP_UTIL_ARCHIVO_PLANO_DETALLE", comprobante);
                //Generar
                ventaRepository.GenerarArchivoPlano(venta);
            }

        }
        public static void GenerarArchivosPlanos2()
        {//"F001-00000522"};//, 
            var sql = new SqlAdapter();
            //var comprobantes = new string[] { "F001-00002073", "F001-00002076", "F001-00002080", "F001-00002083", "F001-00002104", "F001-00002107", "F001-00002112", "F001-00002113" };
            var query = @"select (SERIE_COMPROBANTE+'-'+NUMERO_COMPROBANTE)AS 'COMPROBANTE' 
                          from venta 
                          where ID_TIPO_COMPROBANTE_VENTA in ('2','3') 
                          and DATEDIFF(month,FECHA_VENTA,'20200531')=0";
            var comprobantes = sql.ListarArray<string>(query, CommandType.Text);

            var ventaRepository = new VentaRepository();
            
            foreach (var comprobante in comprobantes)
            {
                //Cabecera
                var venta = sql.Dar<venta_registrar>("USP_UTIL_ARCHIVO_PLANO_CABECERA", comprobante);
                venta.Pedido = new pedido() { CLIENTE_NOMBRE = venta.CLIENTE_NOMBRE_SIMPLE };
                //Detalle
                venta.PedidoDetalle = sql.Listar<pedido_detalle_registrar>("USP_UTIL_ARCHIVO_PLANO_DETALLE", comprobante);
                //Generar
                ventaRepository.GenerarArchivoPlano(venta);
            }

        }
        public static void GenerarArchivosPlanosNotaCredito()
        {//"F001-00000522"};//, 
            var comprobantes = new [] { "BN01-00000001", "BN01-00000002", "BN01-00000003", "BN01-00000004", "BN01-00000005", "BN01-00000006", "BN01-00000007", "BN01-00000008", "BN01-00000009", "BN01-00000010", "BN01-00000011", "BN01-00000012", "BN01-00000013", "BN01-00000014", "BN01-00000015", "BN01-00000016", "BN01-00000017", "BN01-00000018", "BN01-00000019", "BN01-00000020", "BN01-00000021", "BN01-00000022", "BN01-00000023", "BN01-00000024", "BN01-00000025", "BN01-00000026", "BN01-00000027", "BN01-00000028", "BN01-00000029", "BN01-00000030", "BN01-00000031", "BN01-00000032", "BN01-00000033", "BN01-00000034", "BN01-00000035", "BN01-00000036", "BN01-00000037", "BN01-00000038", "BN01-00000039", "BN01-00000040", "BN01-00000041", "BN01-00000042", "BN01-00000043", "BN01-00000044", "BN01-00000045", "BN01-00000046", "BN01-00000047", "BN01-00000048", "BN01-00000049", "BN01-00000050", "BN01-00000051", "BN01-00000052", "BN01-00000053", "BN01-00000054", "BN01-00000055", "BN01-00000056", "BN01-00000057", "BN01-00000058", "BN01-00000059", "BN01-00000060", "BN01-00000061", "BN01-00000062", "BN01-00000063", "BN01-00000064", "BN01-00000065", "BN01-00000066", "BN01-00000067", "BN01-00000068", "BN01-00000069", "BN01-00000070", "BN01-00000071", "BN01-00000072", "BN01-00000073", "BN01-00000074", "BN01-00000075", "BN01-00000076", "BN01-00000077", "BN01-00000078", "BN01-00000079", "BN01-00000080", "BN01-00000081", "BN01-00000082", "BN01-00000083", "BN01-00000084", "BN01-00000085", "BN01-00000086", "BN01-00000087", "BN01-00000088", "BN01-00000089", "BN01-00000090", "BN01-00000091", "BN01-00000092", "BN01-00000093", "BN01-00000094", "BN01-00000095", "BN01-00000096", "BN01-00000097", "BN01-00000098", "BN01-00000099", "BN01-00000100", "BN01-00000101", "BN01-00000102", "BN01-00000103", "BN01-00000104", "BN01-00000105", "BN01-00000106", "BN01-00000107", "BN01-00000108", "BN01-00000109", "BN01-00000110", "BN01-00000111", "BN01-00000112", "BN01-00000113", "BN01-00000114", "BN01-00000115", "BN01-00000116", "BN01-00000117", "BN01-00000118", "BN01-00000119", "BN01-00000120", "BN01-00000121", "BN01-00000122", "BN01-00000123", "FN01-00000001", "FN01-00000002", "FN01-00000003", "FN01-00000004", "FN01-00000005", "FN01-00000006", "FN01-00000007", "FN01-00000008", "FN01-00000009", "FN01-00000010", "FN01-00000011", "FN01-00000012", "FN01-00000013", "FN01-00000014", "FN01-00000015", "FN01-00000016", "FN01-00000017", "FN01-00000018", "FN01-00000019", "FN01-00000020", "FN01-00000021", "FN01-00000022", "FN01-00000023", "FN01-00000024", "FN01-00000025", "FN01-00000026", "FN01-00000027", "FN01-00000028", "FN01-00000029", "FN01-00000030", "FN01-00000031", "FN01-00000032", "FN01-00000033", "FN01-00000034", "FN01-00000035", "FN01-00000036", "FN01-00000037", "FN01-00000038", "FN01-00000039", "FN01-00000040", "FN01-00000041", "FN01-00000042", "FN01-00000043", "FN01-00000044", "FN01-00000045", "FN01-00000046", "FN01-00000047", "FN01-00000048", "FN01-00000049", "FN01-00000050", "FN01-00000051", "FN01-00000052", "FN01-00000053", "FN01-00000054", "FN01-00000055", "FN01-00000056", "FN01-00000057", "FN01-00000058", "FN01-00000059", "FN01-00000060", "FN01-00000061", "FN01-00000062", "FN01-00000063", "FN01-00000064", "FN01-00000065", "FN01-00000066", "FN01-00000067", "FN01-00000068", "FN01-00000069", "FN01-00000070", "FN01-00000071", "FN01-00000072", "FN01-00000073", "FN01-00000074", "FN01-00000075", "FN01-00000076", "FN01-00000077", "FN01-00000078", "FN01-00000079", "FN01-00000080", "FN01-00000081" };
            var ventaRepository = new Nota_creditoRepository();
            var sql = new SqlAdapter();
            foreach (var comprobante in comprobantes)
            {
                //Cabecera
                var nota = sql.Dar<nota_credito_registrar>("USP_UTIL_ARCHIVO_PLANO_CABECERA_NOTA", comprobante);
                //venta.Pedido = new pedido() { CLIENTE_NOMBRE = venta.CLIENTE_NOMBRE_SIMPLE };
                //Detalle
                nota.Detalle = sql.Listar<nota_credito_detalle_registrar>("USP_UTIL_ARCHIVO_PLANO_DETALLE_NOTA", comprobante);
                //Generar
                ventaRepository.GenerarArchivoPlano(nota);
            }

        }
    }
}
