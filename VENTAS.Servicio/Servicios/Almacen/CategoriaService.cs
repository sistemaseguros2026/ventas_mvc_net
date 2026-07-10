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
    public class CategoriaService : ICategoriaService
    {

        private ICategoriaRepository _categoriaRepository;
        public CategoriaService(ICategoriaRepository categoriaRepository)
        {
            _categoriaRepository = categoriaRepository;
        }

        public TransactionResponse CategoriaInsertar(TransactionEntityRequest<categoria> entidad)
        {
            var response = new TransactionResponse();
            try
            {
                using (var transaction = new TransactionScope())
                {
                    var validar = _categoriaRepository.Validar(new categoria() { NOMBRE = entidad.Data.NOMBRE });
                    if (string.IsNullOrEmpty(validar))
                    {
                        //entidad.Data.ID_CATEGORIA = string.Format("{0}{1}", DateTime.Now.ToString("yyyyMMddHHmmss"), Guid.NewGuid().ToString("N").ToUpper().Substring(0, 10));
                        response = _categoriaRepository.Insertar(entidad);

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

        public TransactionResponse CategoriaActualizar(TransactionEntityRequest<categoria> entidad)
        {
            var response = new TransactionResponse();
            try
            {
                using (var transaction = new TransactionScope())
                {
                    var validar = _categoriaRepository.Validar(entidad.Data);
                    if (string.IsNullOrEmpty(validar))
                    {
                        response = _categoriaRepository.Actualizar(entidad);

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
        public TransactionResponse CategoriaEliminar(TransactionEntityRequest<categoria> entidad)
        {
            var response = new TransactionResponse();
            try
            {
                using (var transaction = new TransactionScope())
                {
                    response = _categoriaRepository.Eliminar(entidad);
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
        public ResultEntityResponse<categoria> CategoriaDar(categoria entidad)
        {
            var response = new ResultEntityResponse<categoria>();
            try
            {
                response = _categoriaRepository.Dar(entidad);
            }
            catch (Exception ex)
            {
                response.SetError();
                ex.WriteLogExeption();
            }
            return response;
        }
        public ResultEntityResponse<IEnumerable<categoria_listar>> CategoriaListar(categoria entidad)
        {
            var response = new ResultEntityResponse<IEnumerable<categoria_listar>>();
            try
            {
                response = _categoriaRepository.Listar(entidad);
            }
            catch (Exception ex)
            {
                response.SetError();
                ex.WriteLogExeption();
            }
            return response;
        }

        public PaginadoResponse<categoria_listar> CategoriaListarPaginado(PaginadoRequest<categoria> entidad)
        {
            var response = new PaginadoResponse<categoria_listar>();
            try
            {
                response = _categoriaRepository.ListarPaginado(entidad);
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

