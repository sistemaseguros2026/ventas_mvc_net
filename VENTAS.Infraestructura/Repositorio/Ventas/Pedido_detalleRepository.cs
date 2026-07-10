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

    public class Pedido_detalleRepository : IPedido_detalleRepository
    {
        public int Insertar(pedido_detalle_registrar entidad)
        {
            int response = -1;
            var sqlAdapter = new SqlAdapter();
            try
            {

                response = sqlAdapter.DarScalar<int>("USP_INS_PEDIDO_DETALLE",
                                         entidad.ID_PEDIDO_DETALLE,
                                         entidad.ID_PEDIDO,
                                         entidad.ID_ARTICULO,
                                         entidad.ID_SUCURSAL,
                                         entidad.CANTIDAD,
                                         entidad.DETALLE,
                                         entidad.PRECIO_VENTA,
                                         entidad.DESCUENTO,
                                         entidad.IMPUESTO,
                                         entidad.USUARIO_CREACION,
                                         entidad.ESTADO_PEDIDO,
                                         entidad.CODIGO_TRIBUTO_IGV,
                                         entidad.ORDEN

                 );

              


            }
            catch (Exception ex)
            {
                ex.WriteLogExeption();
            }
            return response;
        }
        public bool Eliminar(pedido_detalle entidad)
        {
            bool response = false;
            var sqlAdapter = new SqlAdapter();
            try
            {

                var id = sqlAdapter.ExecuteQuery("USP_DEL_PEDIDO_DETALLE",entidad.ID_PEDIDO_DETALLE, entidad.USUARIO_CREACION);

                response = id > 0;


            }
            catch (Exception ex)
            {
                ex.WriteLogExeption();
            }
            return response;
        }
        public bool DevolverStock(pedido_detalle_registrar entidad)
        {
            bool response = false;
            var sqlAdapter = new SqlAdapter();
            try
            {
                var id = sqlAdapter.ExecuteQuery("USP_UPD_PEDIDO_DETALLE_DEVOLVER_STOCK", entidad.ID_PEDIDO_DETALLE
                                                                                              , entidad.ID_ARTICULO
                                                                                              , entidad.CANTIDAD
                                                                                              , entidad.ID_SUCURSAL
                                                                                              , entidad.USUARIO_CREACION
                                                                                              );

                response = id > 0;

            }
            catch (Exception ex)
            {
                ex.WriteLogExeption();
            }
            return response;
        }
        public IEnumerable<pedido_detalle_registrar> Listar(pedido entidad)
        {
            IEnumerable<pedido_detalle_registrar> response = null;
            try
            {
                var data = new SqlAdapter().Listar<pedido_detalle_registrar>("USP_SEL_PEDIDO_DETALLE_LISTAR",entidad.ID_PEDIDO);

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

