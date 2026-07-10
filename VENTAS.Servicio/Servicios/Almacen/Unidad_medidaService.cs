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
    public class Unidad_medidaService : IUnidad_medidaService
    {

        private IUnidad_medidaRepository _unidad_medidaRepository;
        public Unidad_medidaService(IUnidad_medidaRepository unidad_medidaRepository)
        {
            _unidad_medidaRepository = unidad_medidaRepository;
        }

        public TransactionResponse Unidad_medidaInsertar(TransactionEntityRequest<unidad_medida> entidad)
        {
            var response = new TransactionResponse();
            try
            {
                using (var transaction = new TransactionScope())
                {
                    var validar = _unidad_medidaRepository.Validar(new unidad_medida() { NOMBRE = entidad.Data.NOMBRE});
                    if (string.IsNullOrEmpty(validar))
                    {
                        //entidad.Data.ID_UNIDAD_MEDIDA = string.Format("{0}{1}", DateTime.Now.ToString("yyyyMMddHHmmss"), Guid.NewGuid().ToString("N").ToUpper().Substring(0, 10));
                        response = _unidad_medidaRepository.Insertar(entidad);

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

        public TransactionResponse Unidad_medidaActualizar(TransactionEntityRequest<unidad_medida> entidad)
        {
            var response = new TransactionResponse();
            try
            {
                using (var transaction = new TransactionScope())
                {
                    var validar = _unidad_medidaRepository.Validar(entidad.Data);
                    if (string.IsNullOrEmpty(validar))
                    {
                        response = _unidad_medidaRepository.Actualizar(entidad);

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
        public TransactionResponse Unidad_medidaEliminar(TransactionEntityRequest<unidad_medida> entidad)
        {
            var response = new TransactionResponse();
            try
            {
                using (var transaction = new TransactionScope())
                {
                    response = _unidad_medidaRepository.Eliminar(entidad);
                    if (response.StateResult)
                        transaction.Complete();
                }

            }
            catch (Exception ex)
            {
                response.SetError();
                ex.WriteLogExeption();
            }
            return response;
        }
        public ResultEntityResponse<unidad_medida> Unidad_medidaDar(unidad_medida entidad)
        {
            var response = new ResultEntityResponse<unidad_medida>();
            try
            {
                response = _unidad_medidaRepository.Dar(entidad);
            }
            catch (Exception ex)
            {
                response.SetError();
                ex.WriteLogExeption();
            }
            return response;
        }
        public ResultEntityResponse<IEnumerable<unidad_medida_listar>> Unidad_medidaListar(unidad_medida entidad)
        {
            var response = new ResultEntityResponse<IEnumerable<unidad_medida_listar>>();
            try
            {
                response = _unidad_medidaRepository.Listar(entidad);
            }
            catch (Exception ex)
            {
                response.SetError();
                ex.WriteLogExeption();
            }
            return response;
        }

        public PaginadoResponse<unidad_medida_listar> Unidad_medidaListarPaginado(PaginadoRequest<unidad_medida> entidad)
        {
            var response = new PaginadoResponse<unidad_medida_listar>();
            try
            {
                response = _unidad_medidaRepository.ListarPaginado(entidad);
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

