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
    public class Flujo_cajaService : IFlujo_cajaService
    {

        private IFlujo_cajaRepository _flujo_cajaRepository;
        public Flujo_cajaService(IFlujo_cajaRepository flujo_cajaRepository)
        {
            _flujo_cajaRepository = flujo_cajaRepository;
        }

        public TransactionResponse Flujo_cajaInsertar(TransactionEntityRequest<flujo_caja> entidad)
        {
            var response = new TransactionResponse();
            try
            {
                using (var transaction = new TransactionScope())
                {

                    entidad.Data.ID_FLUJO_CAJA = DateTime.Now.ToString("yyMMddHHmmssfff");
                    entidad.Data.USUARIO_REGISTRO = entidad.UsuarioId;
                    response.StateResult = _flujo_cajaRepository.Insertar(entidad.Data);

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

        public TransactionResponse Flujo_cajaActualizar(TransactionEntityRequest<flujo_caja> entidad)
        {
            var response = new TransactionResponse();
            try
            {
                using (var transaction = new TransactionScope())
                {
                    entidad.Data.USUARIO_REGISTRO = entidad.UsuarioId;
                    response.StateResult = _flujo_cajaRepository.Actualizar(entidad.Data);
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
        public TransactionResponse Flujo_cajaEliminar(TransactionEntityRequest<flujo_caja> entidad)
        {
            var response = new TransactionResponse();
            try
            {
                using (var transaction = new TransactionScope())
                {
                    entidad.Data.USUARIO_REGISTRO = entidad.UsuarioId;
                    response.StateResult = _flujo_cajaRepository.Eliminar(entidad.Data);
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
        public ResultEntityResponse<flujo_caja> Flujo_cajaDar(flujo_caja entidad)
        {
            var response = new ResultEntityResponse<flujo_caja>();
            try
            {
                response = _flujo_cajaRepository.Dar(entidad);
            }
            catch (Exception ex)
            {
                response.SetError();
                ex.WriteLogExeption();
            }
            return response;
        }
        public ResultEntityResponse<IEnumerable<flujo_caja_listar>> Flujo_cajaListar(flujo_caja_listar entidad)
        {
            var response = new ResultEntityResponse<IEnumerable<flujo_caja_listar>>();
            try
            {
                response = _flujo_cajaRepository.Listar(entidad);
            }
            catch (Exception ex)
            {
                response.SetError();
                ex.WriteLogExeption();
            }
            return response;
        }
        public PaginadoResponse<flujo_caja_listar> Flujo_cajaListarPaginado(PaginadoRequest<flujo_caja_listar> entidad)
        {
            var response = new PaginadoResponse<flujo_caja_listar>();
            try
            {
                response = _flujo_cajaRepository.ListarPaginado(entidad);
            }
            catch (Exception ex)
            {
                response.SetError();
                ex.WriteLogExeption();
            }
            return response;
        }

        public ResultEntityResponse<flujo_caja_dar> DarFlujoDiarioTotal(flujo_caja entidad)
        {
            var response = new ResultEntityResponse<flujo_caja_dar>();
            try
            {
                response = _flujo_cajaRepository.DarFlujoDiarioTotal(entidad);
            }
            catch (Exception ex)
            {
                response.SetError();
                ex.WriteLogExeption();
            }
            return response;
        }

        public ResultEntityResponse<IEnumerable<flujo_caja_ventas_contado>> VentasContado(flujo_caja_listar entidad)
        {
            var response = new ResultEntityResponse<IEnumerable<flujo_caja_ventas_contado>>();
            try
            {
                response = _flujo_cajaRepository.VentasContado(entidad);
            }
            catch (Exception ex)
            {
                response.SetError();
                ex.WriteLogExeption();
            }
            return response;
        }
        public ResultEntityResponse<IEnumerable<flujo_caja_ventas_contado>> VentasContadoEfectivo(flujo_caja_listar entidad)
        {
            var response = new ResultEntityResponse<IEnumerable<flujo_caja_ventas_contado>>();
            try
            {
                response = _flujo_cajaRepository.VentasContadoEfectivo(entidad);
            }
            catch (Exception ex)
            {
                response.SetError();
                ex.WriteLogExeption();
            }
            return response;
        }
        public ResultEntityResponse<IEnumerable<flujo_caja_ventas_contado>> VentasContadoOtros(flujo_caja_listar entidad)
        {
            var response = new ResultEntityResponse<IEnumerable<flujo_caja_ventas_contado>>();
            try
            {
                response = _flujo_cajaRepository.VentasContadoOtros(entidad);
            }
            catch (Exception ex)
            {
                response.SetError();
                ex.WriteLogExeption();
            }
            return response;
        }
        public ResultEntityResponse<IEnumerable<flujo_caja_amortizaciones>> Amortizaciones(flujo_caja_listar entidad)
        {
            var response = new ResultEntityResponse<IEnumerable<flujo_caja_amortizaciones>>();
            try
            {
                response = _flujo_cajaRepository.Amortizaciones(entidad);
            }
            catch (Exception ex)
            {
                response.SetError();
                ex.WriteLogExeption();
            }
            return response;
        }
        public ResultEntityResponse<IEnumerable<flujo_caja_amortizaciones>> AmortizacionesDepositos(flujo_caja_listar entidad)
        {
            var response = new ResultEntityResponse<IEnumerable<flujo_caja_amortizaciones>>();
            try
            {
                response = _flujo_cajaRepository.AmortizacionesDepositos(entidad);
            }
            catch (Exception ex)
            {
                response.SetError();
                ex.WriteLogExeption();
            }
            return response;
        }
        public ResultEntityResponse<IEnumerable<flujo_caja_ventas_credito>> VentasCredito(flujo_caja_listar entidad)
        {
            var response = new ResultEntityResponse<IEnumerable<flujo_caja_ventas_credito>>();
            try
            {
                response = _flujo_cajaRepository.VentasCredito(entidad);
            }
            catch (Exception ex)
            {
                response.SetError();
                ex.WriteLogExeption();
            }
            return response;
        }
        public ResultEntityResponse<IEnumerable<flujo_caja_listar>> OtrasOperaciones(flujo_caja_listar entidad)
        {
            var response = new ResultEntityResponse<IEnumerable<flujo_caja_listar>>();
            try
            {
                response = _flujo_cajaRepository.OtrasOperaciones(entidad);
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

