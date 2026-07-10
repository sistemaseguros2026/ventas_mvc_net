using System;
using System.Collections.Generic;
using System.Linq;
using System.Transactions;
using VENTAS.Servicio.Interfaces;
using VENTAS.Infraestructura.Helper;
using VENTAS.Dominio.Entidades;
using VENTAS.Dominio.EntidadesTransaccionales;
using VENTAS.Dominio.Interfaces;

namespace VENTAS.Servicio.Servicios
{
    public class PedidoService : IPedidoService
    {

        private IPedidoRepository _pedidoRepository;
        private IPedido_detalleRepository _pedidoDetalleRepository;
        private PedidoValidacion _pedidoValidacion;
        public PedidoService(IPedidoRepository pedidoRepository,
            IPedido_detalleRepository pedidoDetalleRepository,
            PedidoValidacion pedidoValidacion
            )
        {
            _pedidoRepository = pedidoRepository;
            _pedidoDetalleRepository = pedidoDetalleRepository;
            _pedidoValidacion = pedidoValidacion;
        }

        public TransactionEntityResponse<pedido> PedidoInsertar(TransactionEntityRequest<pedido_registrar> entidad)
        {
            var response = new TransactionEntityResponse<pedido>();
            var validaMgs = _pedidoValidacion.PedidoValidaInsertar(entidad.Data);

            if (validaMgs.Any())
            {
                response.Messages = validaMgs;
                response.StateResult = false;
                return response;
            }

            try
            {
                using (var transaction = new TransactionScope())
                {

                    //Verifica si tiene un ID_PEDIDO asignado
                    var actualizarPedido = true;
                    if (string.IsNullOrEmpty(entidad.Data.ID_PEDIDO))
                    {
                        //SE VERIFICA SI EL PEDIDO YA FUE INSERTADO
                        entidad.Data.ID_PEDIDO = entidad.Data.ID_INSERT;
                        entidad.Data.USUARIO_CREACION = entidad.UsuarioId;

                        var insert = _pedidoRepository.Dar(new pedido() { ID_PEDIDO = entidad.Data.ID_INSERT });
                        if (insert == null)
                        {
                            actualizarPedido = false;

                            //1. INSERTAR PEDIDO
                            entidad.Data.NUMERO_PEDIDO = _pedidoRepository.Insertar(entidad.Data);
                            response.StateResult = !string.IsNullOrEmpty(entidad.Data.NUMERO_PEDIDO);
                        }
                    }

                    if (actualizarPedido)
                    {

                        //2. ACTUALIZAR PEDIDO
                        //Actualizamos dbo.pedido
                        //QUITAMOS LA CANTIDAD DE LOS ARTICULOS DEL STOCK dbo.articulo_stock
                        //PASAMOS TODOS LOS ARTICULOS A INACTIVOS de dbo.pedido_detalle
                        //INACTIVAMOS LA AUDITORIA INSERTADA articulo_stock_aud
                        var articulosRegistrados = _pedidoDetalleRepository.Listar(new pedido() { ID_PEDIDO = entidad.Data.ID_PEDIDO }).ToList();
                        response.StateResult = _pedidoRepository.Actualizar(entidad.Data);

                        //Retornamos el stock de los registros guardados
                        if (response.StateResult)
                        {
                            if (articulosRegistrados.Any())
                            {
                                foreach (var articulo in articulosRegistrados)
                                {
                                    articulo.ID_SUCURSAL = entidad.Data.ID_SUCURSAL;
                                    articulo.USUARIO_CREACION = entidad.UsuarioId;
                                    response.StateResult = _pedidoDetalleRepository.DevolverStock(articulo);

                                    if (!response.StateResult)
                                    {

                                        if (response.Messages == null)
                                            response.Messages = new List<string>();

                                        response.StateResult = false;
                                        response.Messages.Add("Ocurrió un error al retornar el stock");
                                        break;
                                    }
                                }
                            }


                        }

                    }


                    //2. INSERTAR PEDIDO DETALLE Y ACTUALIZA STOCK ARTICULO
                    //ID_PEDIDO_DETALLE- generar esto en el cliente
                    #region PEDIDO DETALLE Y STOCK ARTICULO
                    if (response.StateResult)
                    {
                        var numItem = 1;
                        foreach (var item in entidad.Data.PedidoDetalle)
                        {
                            item.ID_PEDIDO_DETALLE = $"{numItem}{DateTime.Now:yyyyMMddHHmmssfff}";
                            item.ID_PEDIDO = entidad.Data.ID_PEDIDO;
                            item.ID_SUCURSAL = entidad.Data.ID_SUCURSAL;
                            item.USUARIO_CREACION = entidad.UsuarioId;
                            item.ESTADO_PEDIDO = entidad.Data.ESTADO_PEDIDO;
                            item.ORDEN = numItem;

                            var stockDevuelto = _pedidoDetalleRepository.Insertar(item);

                            if (stockDevuelto < 0)
                            {

                                if (response.Messages == null)
                                    response.Messages = new List<string>();

                                response.StateResult = false;
                                response.Messages.Add($"No existe la cantidad suficiente para el articulo con código {item.CODIGO}. Vuelva a consultar el stock del artículo");
                                break;
                            }
                            numItem++;

                        }
                    }
                    #endregion

                    if (response.StateResult)
                    {
                        transaction.Complete();
                        response.Data = new pedido();
                        response.Data = entidad.Data;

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

        public ResultEntityResponse<pedido_imprimir> PedidoImprimir(string idPedido)
        {
            var response = new ResultEntityResponse<pedido_imprimir>();
            try
            {
                response.Data.Cabecera = _pedidoRepository.PedidoImprimirCabecera(idPedido);
                response.Data.Detalle = _pedidoRepository.PedidoImprimirDetalle(idPedido);

            }
            catch (Exception ex)
            {
                response.SetError();
                ex.WriteLogExeption();
            }
            return response;
        }

        public TransactionResponse PedidoEliminar(pedido entidad)
        {
            var response = new TransactionResponse();
            try
            {
                var validaMgs = _pedidoValidacion.PedidoValidaEliminar(entidad);

                if (validaMgs.Any())
                {
                    response.Messages = validaMgs;
                    response.StateResult = false;
                    return response;
                }

                using (var transaction = new TransactionScope())
                {
                    //01. Obtenemos el detalle a eliminar
                    var articulosRegistrados = _pedidoDetalleRepository.Listar(new pedido() { ID_PEDIDO = entidad.ID_PEDIDO }).ToList();
                    response.StateResult = _pedidoRepository.Eliminar(entidad);

                    //Retornamos el stock de los registros a eliminar
                    if (response.StateResult)
                    {
                        if (articulosRegistrados.Any())
                        {
                            foreach (var articulo in articulosRegistrados)
                            {
                                articulo.ID_SUCURSAL = entidad.ID_SUCURSAL;
                                articulo.USUARIO_CREACION = entidad.USUARIO_CREACION;
                                response.StateResult = _pedidoDetalleRepository.DevolverStock(articulo);

                                if (!response.StateResult)
                                {
                                    if (response.Messages == null)
                                        response.Messages = new List<string>();

                                    response.StateResult = false;
                                    response.Messages.Add("Ocurrió un error al retornar el stock");
                                    break;
                                }
                            }
                        }


                    }

                    if (response.StateResult)
                    {
                        transaction.Complete();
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

        public ResultEntityResponse<venta_listar> PedidoDar(pedido entidad)
        {
            var response = new ResultEntityResponse<venta_listar>();

            try
            {
                response.Data = _pedidoRepository.Dar(entidad);
                response.Data.PedidoDetalle = _pedidoDetalleRepository.Listar(entidad);
            }
            catch (Exception ex)
            {
                response.SetError();
                ex.WriteLogExeption();
            }
            return response;
        }

        public ResultEntityResponse<IEnumerable<pedido>> PedidoListar(pedido entidad)
        {
            throw new NotImplementedException();
        }

        public PaginadoResponse<venta_listar> PedidoListarPaginado(PaginadoRequest<pedido_listar> entidad)
        {
            var response = new PaginadoResponse<venta_listar>();
            try
            {
                response = _pedidoRepository.ListarPaginado(entidad);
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

