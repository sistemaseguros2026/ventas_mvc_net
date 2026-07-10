using System;
using System.Collections.Generic;
using System.Transactions;
using VENTAS.Servicio.Interfaces;
using VENTAS.Infraestructura.Helper;
using VENTAS.Dominio.Entidades;
using VENTAS.Dominio.EntidadesTransaccionales;
using VENTAS.Dominio.Interfaces;

namespace VENTAS.Servicio.Servicios
{
    public class SucursalService : ISucursalService
    {

        private ISucursalRepository _sucursalRepository;
        private ILogRepository _logRepository;
        public SucursalService(ISucursalRepository sucursalRepository, ILogRepository logRepository)
        {
            _sucursalRepository = sucursalRepository;
            _logRepository=logRepository;
        }

        public TransactionResponse SucursalInsertar(TransactionEntityRequest<sucursal> entidad)
        {
            var response = new TransactionResponse();
            try
            {
                using (var transaction = new TransactionScope())
                {
                    var validar = _sucursalRepository.Validar(new sucursal() { RAZON_SOCIAL = entidad.Data.RAZON_SOCIAL, RUC = entidad.Data.RUC });
                    if (string.IsNullOrEmpty(validar))
                    {
                        entidad.Data.ID_SUCURSAL = string.Format("{0}{1}", DateTime.Now.ToString("yyyyMMddHHmmss"), Guid.NewGuid().ToString("N").ToUpper().Substring(0, 10));
                        response = _sucursalRepository.Insertar(entidad);

                        if (response.StateResult)
                            transaction.Complete();
                    }
                    else
                    {
                        response.StateResult = false;
                        response.Message = validar;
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

        public TransactionResponse SucursalActualizar(TransactionEntityRequest<sucursal> entidad)
        {
            var response = new TransactionResponse();
            try
            {
                using (var transaction = new TransactionScope())
                {
                    var validar = _sucursalRepository.Validar(entidad.Data);
                    if (string.IsNullOrEmpty(validar))
                    {
                        response = _sucursalRepository.Actualizar(entidad);

                        if (response.StateResult)
                            transaction.Complete();
                    }
                    else
                    {
                        response.StateResult = false;
                        response.Message = validar;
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
        public TransactionResponse SucursalEliminar(TransactionEntityRequest<sucursal> entidad)
        {
            var response = new TransactionResponse();
            try
            {
                using (var transaction = new TransactionScope())
                {
                    var existeReferencia = _logRepository.ExsiteRegistroReferencia("sucursal", entidad.Data.ID_SUCURSAL);
                    if (existeReferencia == 0)
                    {
                        response = _sucursalRepository.Eliminar(entidad);
                        if (response.StateResult)
                            transaction.Complete();
                    }else
                    {
                        response.StateResult = false;
                        response.Message = "No se puede eliminar el registro. Existen otros registros que hacen referencia.";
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
        public ResultEntityResponse<sucursal> SucursalDar(sucursal entidad)
        {
            var response = new ResultEntityResponse<sucursal>();
            try
            {
                response.Data = _sucursalRepository.Dar(entidad);
            }
            catch (Exception ex)
            {
                response.SetError();
                ex.WriteLogExeption();
            }
            return response;
        }
        public ResultEntityResponse<IEnumerable<sucursal>> SucursalListar(sucursal entidad)
        {
            var response = new ResultEntityResponse<IEnumerable<sucursal>>();
            try
            {
                response.Data = _sucursalRepository.Listar(entidad);
            }
            catch (Exception ex)
            {
                response.SetError();
                ex.WriteLogExeption();
            }
            return response;
        }

        public PaginadoResponse<sucursal> SucursalListarPaginado(PaginadoRequest<sucursal> entidad)
        {
            var response = new PaginadoResponse<sucursal>();
            try
            {
                response= _sucursalRepository.ListarPaginado(entidad);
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

