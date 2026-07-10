using System;
using System.Data;
using System.Data.SqlClient;
using System.Collections.Generic;
using VENTAS.Dominio.Entidades;
using VENTAS.Dominio.EntidadesTransaccionales;
using VENTAS.Infraestructura.Dao;
using VENTAS.Infraestructura.Helper;
using VENTAS.Dominio.Interfaces;

namespace VENTAS.Infraestructura.Repositorio
{

    public class PedidoRepository : IPedidoRepository
    {

        public string Insertar(pedido entidad)
        {
            var response = string.Empty;
            var sqlAdapter = new SqlAdapter();
            try
            {

                response = sqlAdapter.DarScalar<string>("USP_INS_PEDIDO",
                                        entidad.ID_PEDIDO,
                                        entidad.ID_CLIENTE,
                                        entidad.ID_SUCURSAL,
                                        entidad.ID_EMPLEADO_SUCURSAL,
                                        entidad.ID_TIPO_PEDIDO,
                                        //entidad.NUMERO_PEDIDO,//se genera en base de datos
                                        entidad.FECHA_PEDIDO,
                                        entidad.PRECIO_VENTA,
                                        entidad.IMPUESTO,
                                        entidad.ESTADO_PEDIDO,
                                        entidad.UBIGEO,
                                        entidad.ID_TIPO_VENTA,
                                        entidad.ID_TIPO_COMPROBANTE_VENTA,
                                        entidad.USUARIO_CREACION,
                                        entidad.ID_CLIENTE_DOMICILIO,
                                        entidad.DIAS_CREDITO
                                        );




            }
            catch (Exception ex)
            {
                ex.WriteLogExeption();
            }
            return response;
        }
        public bool Actualizar(pedido entidad)
        {
            bool response = false;
            var sqlAdapter = new SqlAdapter();
            try
            {

                var id = sqlAdapter.ExecuteQuery("USP_UPD_PEDIDO",
                                        entidad.ID_PEDIDO,
                                        entidad.ID_CLIENTE,
                                        entidad.ID_EMPLEADO_SUCURSAL,
                                        entidad.FECHA_PEDIDO,
                                        entidad.PRECIO_VENTA,
                                        entidad.IMPUESTO,
                                        entidad.ESTADO_PEDIDO,
                                        entidad.UBIGEO,
                                        entidad.ID_TIPO_VENTA,
                                        entidad.ID_TIPO_COMPROBANTE_VENTA,
                                        entidad.USUARIO_CREACION,
                                        entidad.ID_SUCURSAL,
                                        entidad.ID_CLIENTE_DOMICILIO,
                                        entidad.DIAS_CREDITO
                );

                response = id > 0;


            }
            catch (Exception ex)
            {
                ex.WriteLogExeption();
            }
            return response;
        }
        public bool Eliminar(pedido entidad)
        {
            bool response = false;
            var sqlAdapter = new SqlAdapter();
            try
            {

                var id = sqlAdapter.ExecuteQuery("USP_DEL_PEDIDO",
                                        entidad.ID_PEDIDO,
                                         entidad.ID_SUCURSAL,
                                        entidad.USUARIO_CREACION
                );

                response = id > 0;


            }
            catch (Exception ex)
            {
                ex.WriteLogExeption();
            }
            return response;
        }
        public pedido_imprimir_cabecera PedidoImprimirCabecera(string idPedido)
        {
            var response = new pedido_imprimir_cabecera();
            var sqlAdapter = new SqlAdapter();
            try
            {
                response = sqlAdapter.Dar<pedido_imprimir_cabecera>("USP_SEL_PEDIDO_IMPRIMIR_CABECERA", idPedido);

            }
            catch (Exception ex)
            {
                ex.WriteLogExeption();
            }
            return response;
        }

        public IEnumerable<pedido_imprimir_detalle> PedidoImprimirDetalle(string idPedido)
        {
            IEnumerable<pedido_imprimir_detalle> response = null;
            var sqlAdapter = new SqlAdapter();
            try
            {
                response = sqlAdapter.Listar<pedido_imprimir_detalle>("USP_SEL_PEDIDO_IMPRIMIR_DETALLE", idPedido);

            }
            catch (Exception ex)
            {
                ex.WriteLogExeption();
            }
            return response;
        }
        public venta_listar Dar(pedido entidad)
        {
            var response = new venta_listar();
            try
            {
                var data = new SqlAdapter().Dar<venta_listar>("USP_SEL_PEDIDO", entidad.ID_PEDIDO);

                response = data;
            }
            catch (Exception ex)
            {
                ex.WriteLogExeption();
                throw ex;

            }
            return response;
        }

        public PaginadoResponse<venta_listar> ListarPaginado(PaginadoRequest<pedido_listar> entidad)
        {
            var response = new PaginadoResponse<venta_listar>() { StateResult = true };
            try
            {
                var result = new SqlAdapter().Paginar<venta_listar>("USP_SEL_PEDIDO_PAGINAR",
                                        entidad.Data.ID_SUCURSAL,
                                        entidad.Data.ID_EMPLEADO_SUCURSAL,
                                        entidad.Data.NUMERO_PEDIDO,
                                        entidad.Data.FECHA_PEDIDO,
                                        entidad.PageNumber, entidad.PageSize
                );

                response.Data = result;

            }
            catch (Exception ex)
            {
                response.StateResult = false;
                ex.WriteLogExeption();

            }
            return response;
        }

        public IEnumerable<venta_listar> ListarCreditoPendienteCliente(pedido entidad)
        {
            IEnumerable<venta_listar> response = new List<venta_listar>();
            try
            {
                var data = new SqlAdapter().Listar<venta_listar>("USP_SEL_CREDITO_PENDIENTE_CLIENTE", entidad.ID_CLIENTE);

                response = data;
            }
            catch (Exception ex)
            {
                ex.WriteLogExeption();
                throw ex;

            }
            return response;
        }
    }
}

