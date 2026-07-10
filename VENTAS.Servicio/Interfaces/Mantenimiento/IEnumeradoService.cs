using System.Collections.Generic;
using VENTAS.Dominio.EntidadesTransaccionales;
using VENTAS.Dominio.Entidades;

namespace VENTAS.Servicio.Interfaces
{

    public interface IEnumeradoService
    {


        ResultEntityResponse<IEnumerable<enumerado>> EnumeradoListar(enumerado entidad);
        ResultEntityResponse<IEnumerable<bancos>> BancosListar();

    }
}

