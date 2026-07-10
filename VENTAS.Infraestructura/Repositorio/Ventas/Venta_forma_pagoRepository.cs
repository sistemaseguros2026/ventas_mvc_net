using System;
using System.Collections.Generic;
using VENTAS.Dominio.Entidades;
using VENTAS.Dominio.EntidadesTransaccionales;
using VENTAS.Infraestructura.Dao;
using VENTAS.Infraestructura.Helper;
using VENTAS.Dominio.Interfaces;

namespace VENTAS.Infraestructura.Repositorio
{

    public class Venta_forma_pagoRepository : IVenta_forma_pagoRepository
    {
        public int Insertar(venta_forma_pago entidad)
        {
            int response = 0;
            var sqlAdapter = new SqlAdapter();
            try
            {
                response = sqlAdapter.DarScalar<int>("USP_INS_VENTA_FORMA_PAGO",
                                           entidad.ID_VENTA,
                                           entidad.ID_TIPO_FORMA_PAGO,
                                           entidad.ID_TIPO_TARJETA_PAGO,
                                           entidad.NRO_TARJETA,
                                           //entidad.NRO_PAGO,
                                           entidad.FECHA,
                                           entidad.MONTO,
                                           entidad.NRO_RECIBO,
                                           entidad.USUARIO_CREACION,
                                           entidad.ID_BANCO
                   );

                


            }
            catch (Exception ex)
            {
                ex.WriteLogExeption();
            }
            return response;
        }
        public bool Actualizar(venta_forma_pago entidad)
        {
            bool response = false;
            var sqlAdapter = new SqlAdapter();
            try
            {
                var id = sqlAdapter.ExecuteQuery("USP_UPD_VENTA_FORMA_PAGO",
                    entidad.ID_VENTA,
                    entidad.ID_TIPO_FORMA_PAGO,
                    entidad.ID_TIPO_TARJETA_PAGO,
                    entidad.NRO_TARJETA,
                    entidad.NRO_PAGO,
                    entidad.FECHA,
                    entidad.MONTO,
                    entidad.NRO_RECIBO,
                    entidad.USUARIO_CREACION,
                    entidad.ID_BANCO
                );

                response = id > 0;


            }
            catch (Exception ex)
            {
                ex.WriteLogExeption();
            }
            return response;
        }
        public bool Eliminar(venta_forma_pago entidad)
        {
            bool response = false;
            var sqlAdapter = new SqlAdapter();
            try
            {
                var id = sqlAdapter.ExecuteQuery("USP_DEL_VENTA_FORMA_PAGO",
                    entidad.ID_VENTA,
                    entidad.NRO_PAGO,
                    entidad.ULTIMO_PAGO,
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
    }
}

