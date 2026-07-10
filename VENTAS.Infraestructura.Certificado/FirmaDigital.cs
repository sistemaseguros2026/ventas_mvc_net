using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;
using System.Security.Cryptography.X509Certificates;
using System.Security.Cryptography.Xml;
using System.Xml;
using System.Xml.Linq;

namespace VENTAS.Infraestructura.Certificado
{
    public class FirmaDigital:IFirmaDigital
    {
        public FirmaResponse GetXmlFirmado(FirmaRequest firmaRequest)
        {
            var response = new FirmaResponse();
            var certificate = new X509Certificate2(firmaRequest.pathFile, firmaRequest.password, X509KeyStorageFlags.MachineKeySet);
            var xmlDoc = new XmlDocument();
            var betterBytes = Encoding.Convert(Encoding.UTF8, Encoding.GetEncoding("ISO-8859-1"), Convert.FromBase64String(firmaRequest.XmlSinFirma));

            using (var documento = new MemoryStream(betterBytes))
            {
                xmlDoc.PreserveWhitespace = true;
                xmlDoc.Load(documento);

                //var nodoExtension = xmlDoc.GetElementsByTagName("ExtensionContent", "urn:oasis:names:specification:ubl:schema:xsd:CommonExtensionComponents-2").Item(0);
                //nodoExtension.RemoveAll();
                var nodoUblExtensions = xmlDoc.GetElementsByTagName("UBLExtensions", "urn:oasis:names:specification:ubl:schema:xsd:CommonExtensionComponents-2").Item(0);
                

                // Creamos la firma
                var signedXml = new SignedXml(xmlDoc) { SigningKey = certificate.PrivateKey };
                var xmlSignature = signedXml.Signature;

                var env = new XmlDsigEnvelopedSignatureTransform();
                
                var reference = new Reference(string.Empty);
                
                reference.AddTransform(env);
                xmlSignature.SignedInfo.AddReference(reference);

                var keyInfo = new KeyInfo();
                var x509Data = new KeyInfoX509Data(certificate);
                
                //x509Data.AddSubjectName(certificate.Subject);

                keyInfo.AddClause(x509Data);
                xmlSignature.KeyInfo = keyInfo;
                xmlSignature.Id = "SignSUNAT";
                signedXml.ComputeSignature();

                // Recuperamos el valor Hash de la firma para este documento.
                if (reference.DigestValue != null)
                    response.DigestValue = Convert.ToBase64String(reference.DigestValue);
                response.SignatureValue = Convert.ToBase64String(signedXml.SignatureValue);
                
                //Insertamos en el nodo
                var UBLExtension = xmlDoc.CreateNode(XmlNodeType.Element, "ext", "UBLExtension", "urn:oasis:names:specification:ubl:schema:xsd:CommonExtensionComponents-2");
                var ExtensionContent = xmlDoc.CreateNode(XmlNodeType.Element, "ext", "ExtensionContent", "urn:oasis:names:specification:ubl:schema:xsd:CommonExtensionComponents-2");

                var signatureXml = signedXml.GetXml();
                signatureXml.Prefix = "ds";
                SetPrefixAllChilNode(signatureXml.ChildNodes,"ds");
                
                ExtensionContent.AppendChild(signatureXml);
                UBLExtension.AppendChild(ExtensionContent);
                nodoUblExtensions.AppendChild(UBLExtension);

                //nodoExtension.AppendChild(signedXml.GetXml());
                //xmlDoc.DocumentElement.
                using (var memDoc = new MemoryStream())
                {

                    using (var writer = XmlWriter.Create(memDoc, new XmlWriterSettings { Encoding = Encoding.GetEncoding("ISO-8859-1") }))
                    {
                        xmlDoc.WriteTo(writer);
                    }

                    response.XmlFirmado = Convert.ToBase64String(memDoc.ToArray());

                }
            }

            return response;
        }

        private void SetPrefixAllChilNode(XmlNodeList nodeList,string prefix)
        {
           
                foreach (XmlNode node in nodeList)
                {
                    node.Prefix = prefix;
                    if (node.HasChildNodes)
                    {
                        SetPrefixAllChilNode(node.ChildNodes, prefix);
                    }
                }
           
        }
    }
    [DataContract]
    public class FirmaRequest
    {
        [DataMember]
        public string pathFile { get; set; }
        [DataMember]
        public string password { get; set; }
        [DataMember]
        public string XmlSinFirma { get; set; }
    }
    [DataContract]
    public class FirmaResponse
    {
        [DataMember]
        public string DigestValue { get; set; }
        [DataMember]
        public string SignatureValue { get; set; }
        [DataMember]
        public string XmlFirmado { get; set; }
    }
}
