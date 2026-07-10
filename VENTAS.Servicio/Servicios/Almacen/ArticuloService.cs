using System;
using System.Collections.Generic;
using System.IO;
using System.Transactions;
using VENTAS.Servicio.Interfaces;
using VENTAS.Infraestructura.Helper;
using VENTAS.Dominio.Entidades;
using VENTAS.Dominio.EntidadesTransaccionales;
using VENTAS.Dominio.Interfaces;

namespace VENTAS.Servicio.Servicios
{
    public class ArticuloService : IArticuloService
    {

        private readonly IArticuloRepository _articuloRepository;
        public ArticuloService(IArticuloRepository articuloRepository)
        {
            _articuloRepository = articuloRepository;
        }

        public TransactionResponse ArticuloInsertar(TransactionEntityRequest<articulo> entidad)
        {
            var response = new TransactionResponse();
            try
            {
                using (var transaction = new TransactionScope())
                {
                    var validar = _articuloRepository.Validar(new articulo() { CODIGO = entidad.Data.CODIGO });
                    if (string.IsNullOrEmpty(validar))
                    {
                        entidad.Data.ID_ARTICULO =$"{DateTime.Now.ToString("yyyyMMddHHmmss")}{Guid.NewGuid().ToString("N").ToUpper().Substring(0, 10)}";
                        response = _articuloRepository.Insertar(entidad);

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

        public TransactionResponse ArticuloActualizar(TransactionEntityRequest<articulo> entidad)
        {
            var response = new TransactionResponse();
            try
            {
                using (var transaction = new TransactionScope())
                {
                    var validar = _articuloRepository.Validar(entidad.Data);
                    if (string.IsNullOrEmpty(validar))
                    {
                        response = _articuloRepository.Actualizar(entidad);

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
        public TransactionResponse ArticuloEliminar(TransactionEntityRequest<articulo> entidad)
        {
            var response = new TransactionResponse();
            try
            {
                using (var transaction = new TransactionScope())
                {
                    response = _articuloRepository.Eliminar(entidad);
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
        public ResultEntityResponse<articulo> ArticuloDar(articulo entidad)
        {
            var response = new ResultEntityResponse<articulo>();
            try
            {
                response = _articuloRepository.Dar(entidad);
            }
            catch (Exception ex)
            {
                response.SetError();
                ex.WriteLogExeption();
            }
            return response;
        }
        public ResultEntityResponse<IEnumerable<articulo_listar>> ArticuloListar(articulo entidad)
        {
            var response = new ResultEntityResponse<IEnumerable<articulo_listar>>();
            try
            {
                response = _articuloRepository.Listar(entidad);
            }
            catch (Exception ex)
            {
                response.SetError();
                ex.WriteLogExeption();
            }
            return response;
        }

        public PaginadoResponse<articulo_listar> ArticuloListarPaginado(PaginadoRequest<articulo> entidad)
        {
            var response = new PaginadoResponse<articulo_listar>();
            try
            {
                response = _articuloRepository.ListarPaginado(entidad);

            }
            catch (Exception ex)
            {
                response.SetError();
                ex.WriteLogExeption();
            }
            return response;
        }

        #region STOCK
        public PaginadoResponse<articulo_stock_listar> StockArticuloPaginado(PaginadoRequest<articulo_stock_listar> entidad)
        {
            var response = new PaginadoResponse<articulo_stock_listar>();
            try
            {
                response = _articuloRepository.StockArticuloPaginado(entidad);
            }
            catch (Exception ex)
            {
                response.SetError();
                ex.WriteLogExeption();
            }
            return response;
        }

        public TransactionResponse ActualizarStock(TransactionEntityRequest<articulo_stock> entidad)
        {
            var response = new TransactionResponse();
            try
            {
                using (var transaction = new TransactionScope())
                {
                    entidad.Data.ID_ARTICULO_STOCK = DateTime.Now.ToString("yyMMddHHmmssfff");// string.Format("{0}{1}", DateTime.Now.ToString("yyyyMMddHHmmss"), Guid.NewGuid().ToString("N").ToUpper().Substring(0, 10));
                    response = _articuloRepository.ActualizarStock(entidad);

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

        public ResultEntityResponse<IEnumerable<articulo_stock_listar>> StockArticuloListar(articulo_stock_listar entidad)
        {
            var response = new ResultEntityResponse<IEnumerable<articulo_stock_listar>>();
            try
            {
                response = _articuloRepository.StockArticuloListar(entidad);
            }
            catch (Exception ex)
            {
                response.SetError();
                ex.WriteLogExeption();
            }
            return response;
        }
        #endregion

        #region KARDEX
        public ResultEntityResponse<byte[]> kardex(articulo_kardex_filter entidad)
        {
            var response = new ResultEntityResponse<byte[]>();
            try
            {
                var pathFileKardex = Configuracion.GetKardexTemplatePath;
                var detalle = _articuloRepository.Kardex(entidad);
                using (StreamReader file = new StreamReader(pathFileKardex))
                {
                    var result = _articuloRepository.KardexByte(entidad, detalle, file.BaseStream);
                    response.Data = result;
                }
            }
            catch (Exception ex)
            {
                response.SetError();
                ex.WriteLogExeption();
            }
            return response;
        }
        #endregion
    }
}

