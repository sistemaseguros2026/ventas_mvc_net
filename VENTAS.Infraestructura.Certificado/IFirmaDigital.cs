using System;
using System.Collections.Generic;
using System.Linq;
using System.ServiceModel;
using System.Text;
using System.Threading.Tasks;

namespace VENTAS.Infraestructura.Certificado
{
    [ServiceContract]
    public interface IFirmaDigital
    {
        [OperationContract]
        FirmaResponse GetXmlFirmado(FirmaRequest firmaRequest);
    }
}
