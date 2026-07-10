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
    public class ProveedorService : IProveedorService
    {

        private IProveedorRepository _proveedorRepository;
        public ProveedorService(IProveedorRepository proveedorRepository)
        {
            _proveedorRepository = proveedorRepository;
        }

        public TransactionResponse ProveedorInsertar(TransactionEntityRequest<proveedor> entidad)
        {
            var response = new TransactionResponse();
            try
            {
                using (var transaction = new TransactionScope())
                {
                    var validar = _proveedorRepository.Validar(new proveedor() { NOMBRE = entidad.Data.NOMBRE, NUMERO_DOCUMENTO = entidad.Data.NUMERO_DOCUMENTO });
                    if (string.IsNullOrEmpty(validar))
                    {
                        entidad.Data.ID_PROVEEDOR = string.Format("{0}{1}", DateTime.Now.ToString("yyyyMMddHHmmss"), Guid.NewGuid().ToString("N").ToUpper().Substring(0, 10));
                        response = _proveedorRepository.Insertar(entidad);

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

        public TransactionResponse ProveedorActualizar(TransactionEntityRequest<proveedor> entidad)
        {
            var response = new TransactionResponse();
            try
            {
                using (var transaction = new TransactionScope())
                {
                    var validar = _proveedorRepository.Validar(entidad.Data);
                    if (string.IsNullOrEmpty(validar))
                    {
                        response = _proveedorRepository.Actualizar(entidad);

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
        public TransactionResponse ProveedorEliminar(TransactionEntityRequest<proveedor> entidad)
        {
            var response = new TransactionResponse();
            try
            {
                using (var transaction = new TransactionScope())
                {
                    response = _proveedorRepository.Eliminar(entidad);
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
        public ResultEntityResponse<proveedor> ProveedorDar(proveedor entidad)
        {
            var response = new ResultEntityResponse<proveedor>();
            try
            {
                response = _proveedorRepository.Dar(entidad);
            }
            catch (Exception ex)
            {
                response.SetError();
                ex.WriteLogExeption();
            }
            return response;
        }
        public ResultEntityResponse<IEnumerable<proveedor>> ProveedorListar(proveedor entidad)
        {
            var response = new ResultEntityResponse<IEnumerable<proveedor>>();
            try
            {
                response = _proveedorRepository.Listar(entidad);
            }
            catch (Exception ex)
            {
                response.SetError();
                ex.WriteLogExeption();
            }
            return response;
        }
        public ResultEntityResponse<IEnumerable<proveedor>> ProveedorListarAutocomplete(proveedor entidad)
        {
            var response = new ResultEntityResponse<IEnumerable<proveedor>>();
            try
            {
                response = _proveedorRepository.ListarAutocomplete(entidad);
            }
            catch (Exception ex)
            {
                response.SetError();
                ex.WriteLogExeption();
            }
            return response;
        }
        public PaginadoResponse<proveedor> ProveedorListarPaginado(PaginadoRequest<proveedor> entidad)
        {
            var response = new PaginadoResponse<proveedor>();
            try
            {
                response = _proveedorRepository.ListarPaginado(entidad);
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

