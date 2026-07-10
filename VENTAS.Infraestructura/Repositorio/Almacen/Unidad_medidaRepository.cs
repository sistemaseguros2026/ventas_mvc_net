using System;
using System.Collections.Generic;
using VENTAS.Dominio.Entidades;
using VENTAS.Dominio.EntidadesTransaccionales;
using VENTAS.Infraestructura.Dao;
using VENTAS.Infraestructura.Helper;
using VENTAS.Dominio.Interfaces;

namespace VENTAS.Infraestructura.Repositorio
{

    public class Unidad_medidaRepository : IUnidad_medidaRepository
    {

        public TransactionResponse Insertar(TransactionEntityRequest<unidad_medida> entidad)
        {
            var response = new TransactionResponse() { StateResult = false };
            var sqlAdapter = new SqlAdapter();
            try
            {


                var result = sqlAdapter.ExecuteQuery("USP_INS_UNIDAD_MEDIDA",
                                        //entidad.Data.ID_UNIDAD_MEDIDA,
                                        entidad.Data.NOMBRE,
                                        entidad.Data.PREFIJO,
                                        entidad.UsuarioId
                );

                if (result>0)
                {
                    response.StateResult = true;
                    response.Data = result.ToString();

                }


            }
            catch (Exception ex)
            {
                response.SetError();
                ex.WriteLogExeption();
            }
            return response;
        }

        public TransactionResponse Actualizar(TransactionEntityRequest<unidad_medida> entidad)
        {
            var response = new TransactionResponse() { StateResult = false };
            var sqlAdapter = new SqlAdapter();
            try
            {


                var result = sqlAdapter.ExecuteQuery("USP_UPD_UNIDAD_MEDIDA",
                                        entidad.Data.ID_UNIDAD_MEDIDA,
                                        entidad.Data.NOMBRE,
                                        entidad.Data.PREFIJO,
                                    entidad.UsuarioId
            );

                if (result > 0)
                {
                    response.StateResult = true;

                }



            }
            catch (Exception ex)
            {
                response.SetError();
                ex.WriteLogExeption();
            }
            return response;
        }

        public TransactionResponse Eliminar(TransactionEntityRequest<unidad_medida> entidad)
        {
            var response = new TransactionResponse() { StateResult = false };
            var sqlAdapter = new SqlAdapter();
            try
            {

                var result = sqlAdapter.ExecuteQuery("USP_DEL_UNIDAD_MEDIDA",entidad.Data.ID_UNIDAD_MEDIDA,entidad.UsuarioId);

                if (result > 0)
                {
                    response.StateResult = true;
                    
                }


            }
            catch (Exception ex)
            {
                response.SetError();
                ex.WriteLogExeption();
            }
            return response;
        }

        public ResultEntityResponse<unidad_medida> Dar(unidad_medida entidad)
        {
            var response = new ResultEntityResponse<unidad_medida>();
            try
            {
                var data = new SqlAdapter().Dar<unidad_medida>("USP_SEL_UNIDAD_MEDIDA",entidad.ID_UNIDAD_MEDIDA);

                response.Data = data;
            }
            catch (Exception ex)
            {
                response.SetError();
                ex.WriteLogExeption();

            }
            return response;
        }

        public ResultEntityResponse<IEnumerable<unidad_medida_listar>> Listar(unidad_medida entidad)
        {
            var response = new ResultEntityResponse<IEnumerable<unidad_medida_listar>>();
            try
            {
                var data = new SqlAdapter().Listar<unidad_medida_listar>("USP_SEL_UNIDAD_MEDIDA_LISTAR", entidad.NOMBRE, entidad.ESTADO);

                response.Data = data;
            }
            catch (Exception ex)
            {
                response.SetError();
                ex.WriteLogExeption();

            }
            return response;
        }

        public PaginadoResponse<unidad_medida_listar> ListarPaginado(PaginadoRequest<unidad_medida> entidad)
        {
            var response = new PaginadoResponse<unidad_medida_listar>() { StateResult = true };
            try
            {
                var result = new SqlAdapter().Paginar<unidad_medida_listar>("USP_SEL_UNIDAD_MEDIDA_PAGINAR",
                                        entidad.Data.NOMBRE,
                                        entidad.Data.ESTADO,
                                    entidad.PageNumber, entidad.PageSize
                );

                response.Data = result;

            }
            catch (Exception ex)
            {
                response.SetError();
                ex.WriteLogExeption();

            }
            return response;
        }

        public string Validar(unidad_medida entidad)
        {
            string response = "";
            try
            {
                var data = new SqlAdapter().DarScalar<string>("USP_SEL_UNIDAD_MEDIDA_VALIDAR", entidad.ID_UNIDAD_MEDIDA, entidad.NOMBRE);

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

