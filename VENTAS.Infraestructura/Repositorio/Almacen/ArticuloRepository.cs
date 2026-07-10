using System;
using System.Data;
using System.Data.SqlClient;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using OfficeOpenXml;
using OfficeOpenXml.Drawing.Chart;
using OfficeOpenXml.Style;
using VENTAS.Dominio.Entidades;
using VENTAS.Dominio.EntidadesTransaccionales;
using VENTAS.Infraestructura.Dao;
using VENTAS.Infraestructura.Helper;
using VENTAS.Dominio.Interfaces;

namespace VENTAS.Infraestructura.Repositorio
{

    public class ArticuloRepository : IArticuloRepository
    {

        public TransactionResponse Insertar(TransactionEntityRequest<articulo> entidad)
        {
            var response = new TransactionResponse() { StateResult = false };
            var sqlAdapter = new SqlAdapter();
            try
            {


                var result = sqlAdapter.ExecuteQuery("USP_INS_ARTICULO",
                                        //entidad.Data.ID_ARTICULO,
                                        entidad.Data.ID_CATEGORIA,
                                        entidad.Data.ID_UNIDAD_MEDIDA,
                                        entidad.Data.NOMBRE,
                                        entidad.Data.DESCRIPCION,
                                        entidad.Data.CODIGO,
                                        entidad.Data.IMAGEN,
                                        entidad.UsuarioId
                );

                if (result > 0)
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

        public TransactionResponse Actualizar(TransactionEntityRequest<articulo> entidad)
        {
            var response = new TransactionResponse() { StateResult = false };
            var sqlAdapter = new SqlAdapter();
            try
            {


                var result = sqlAdapter.ExecuteQuery("USP_UPD_ARTICULO",
                                        entidad.Data.ID_ARTICULO,
                                        entidad.Data.ID_CATEGORIA,
                                        entidad.Data.ID_UNIDAD_MEDIDA,
                                        entidad.Data.NOMBRE,
                                        entidad.Data.DESCRIPCION,
                                        entidad.Data.CODIGO,
                                        entidad.Data.IMAGEN,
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

        public TransactionResponse Eliminar(TransactionEntityRequest<articulo> entidad)
        {
            var response = new TransactionResponse() { StateResult = false };
            var sqlAdapter = new SqlAdapter();
            try
            {

                var result = sqlAdapter.ExecuteQuery("USP_DEL_ARTICULO",
                                        entidad.Data.ID_ARTICULO,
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

        public ResultEntityResponse<articulo> Dar(articulo entidad)
        {
            var response = new ResultEntityResponse<articulo>();
            try
            {
                var data = new SqlAdapter().Dar<articulo>("USP_SEL_ARTICULO", entidad.ID_ARTICULO);

                response.Data = data;
            }
            catch (Exception ex)
            {
                response.SetError();
                ex.WriteLogExeption();

            }
            return response;
        }

        public ResultEntityResponse<IEnumerable<articulo_listar>> Listar(articulo entidad)
        {
            var response = new ResultEntityResponse<IEnumerable<articulo_listar>>();
            try
            {
                var data = new SqlAdapter().Listar<articulo_listar>("USP_SEL_ARTICULO_LISTAR",
                                        entidad.ID_CATEGORIA,
                                        entidad.ID_UNIDAD_MEDIDA,
                                        entidad.NOMBRE,
                                        entidad.ESTADO
                                    );

                response.Data = data;
            }
            catch (Exception ex)
            {
                response.SetError();
                ex.WriteLogExeption();

            }
            return response;
        }

        public PaginadoResponse<articulo_listar> ListarPaginado(PaginadoRequest<articulo> entidad)
        {
            var response = new PaginadoResponse<articulo_listar>() { StateResult = true };
            try
            {
                var result = new SqlAdapter().Paginar<articulo_listar>("USP_SEL_ARTICULO_PAGINAR",
                                        entidad.Data.ID_CATEGORIA,
                                        entidad.Data.ID_UNIDAD_MEDIDA,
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
        public string Validar(articulo entidad)
        {
            string response = "";
            try
            {
                var data = new SqlAdapter().DarScalar<string>("USP_SEL_ARTICULO_VALIDAR", entidad.ID_ARTICULO, entidad.CODIGO);

                response = data;
            }
            catch (Exception ex)
            {
                ex.WriteLogExeption();
                throw ex;

            }
            return response;
        }

        public PaginadoResponse<articulo_stock_listar> StockArticuloPaginado(PaginadoRequest<articulo_stock_listar> entidad)
        {
            var response = new PaginadoResponse<articulo_stock_listar>() { StateResult = true };
            try
            {
                var result = new SqlAdapter().Paginar<articulo_stock_listar>("USP_SEL_ARTICULO_STOCK_PAGINAR",
                                        entidad.Data.NOMBRE,
                                        entidad.Data.ID_SUCURSAL,
                                        entidad.Data.CON_STOCK,
                                        entidad.Data.SIN_STOCK,
                                        entidad.Data.CON_STOCK_MINIMO,
                                        entidad.PageNumber,
                                        entidad.PageSize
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

        public TransactionResponse ActualizarStock(TransactionEntityRequest<articulo_stock> entidad)
        {
            var response = new TransactionResponse() { StateResult = false };
            var sqlAdapter = new SqlAdapter();
            try
            {
                var result = sqlAdapter.ExecuteQuery("USP_UPDATE_ARTICULO_STOCK",
                                                    entidad.Data.ID_ARTICULO_STOCK,
                                                    entidad.Data.ID_SUCURSAL,
                                                    entidad.Data.ID_ARTICULO,
                                                    entidad.Data.STOCK_TOTAL,
                                                    entidad.Data.STOCK_MINIMO,
                                                    entidad.Data.PRECIO_VENTA_DISTRIBUIDOR,
                                                    entidad.Data.PRECIO_VENTA_PUBLICO,
                                                    entidad.Data.PRECIO_VENTA_CREDITO,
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
        public TransactionResponse ActualizarStockIngreso(TransactionEntityRequest<articulo_stock> entidad)
        {
            var response = new TransactionResponse() { StateResult = false };
            var sqlAdapter = new SqlAdapter();
            try
            {
                var result = sqlAdapter.DarScalar<string>("USP_UPDATE_ARTICULO_STOCK_INGRESO",
                                                    entidad.Data.ID_ARTICULO_STOCK,
                                                    entidad.Data.ID_SUCURSAL,
                                                    entidad.Data.ID_ARTICULO,
                                                    entidad.Data.STOCK_TOTAL,
                                                    entidad.Data.STOCK_MINIMO,
                                                    entidad.Data.PRECIO_VENTA_DISTRIBUIDOR,
                                                    entidad.Data.PRECIO_VENTA_PUBLICO,
                                                    entidad.Data.PRECIO_VENTA_CREDITO,
                                                    entidad.Data.PRECIO_COMPRA,
                                                    entidad.UsuarioId,
                                                    entidad.Data.CODIGO_TRIBUTO_IGV,
                                                    //entidad.Data.OPERACION,
                                                    //entidad.Data.ID_OPERACION,
                                                    entidad.Data.OPERACION_NOMBRE,
                                                    entidad.Data.OPERACION_ACCION,
                                                    entidad.Data.OPERACION_IDENTIFICADOR
                                                );

                
                if (result == "OK")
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
        public TransactionResponse ActualizarStockSalida(TransactionEntityRequest<articulo_stock> entidad)
        {
            var response = new TransactionResponse() { StateResult = false };
            var sqlAdapter = new SqlAdapter();
            try
            {
                var result = sqlAdapter.ExecuteQuery("USP_UPDATE_ARTICULO_STOCK_SALIDA",
                                                    entidad.Data.ID_SUCURSAL,
                                                    entidad.Data.ID_ARTICULO,
                                                    entidad.Data.STOCK_TOTAL,
                                                    entidad.Data.PRECIO_COMPRA,
                                                    entidad.UsuarioId,
                                                    entidad.Data.OPERACION,
                                                    entidad.Data.ID_OPERACION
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
        public ResultEntityResponse<IEnumerable<articulo_stock_listar>> StockArticuloListar(articulo_stock_listar entidad)
        {
            var response = new ResultEntityResponse<IEnumerable<articulo_stock_listar>>();
            try
            {
                var data = new SqlAdapter().Listar<articulo_stock_listar>("USP_SEL_ARTICULO_STOCK_LISTAR",
                                        entidad.NOMBRE,
                                        entidad.ID_SUCURSAL,
                                        entidad.CON_STOCK,
                                        entidad.SIN_STOCK,
                                        entidad.CON_STOCK_MINIMO
                                    );

                response.Data = data;
            }
            catch (Exception ex)
            {
                response.SetError();
                ex.WriteLogExeption();

            }
            return response;
        }

        public IEnumerable<articulo_kardex> Kardex(articulo_stock entidad)
        {
            IEnumerable<articulo_kardex> response = new List<articulo_kardex>();
            try
            {
                var data = new SqlAdapter().Listar<articulo_kardex>("USP_SEL_KARDEX_POR_ARTICULO",
                                        entidad.ID_SUCURSAL,
                                        entidad.ID_ARTICULO
                                    );

                response = data;
            }
            catch (Exception ex)
            {

                ex.WriteLogExeption();

            }
            return response;
        }
        public byte[] KardexByte(articulo_kardex_filter cabecera, IEnumerable<articulo_kardex> detalle, Stream sfile)
        {
            //FileInfo file = new FileInfo(Configuracion.GetPathPlantillaDistrito);
            using (ExcelPackage excel = new ExcelPackage(sfile))
            {
                ExcelWorksheet sheet;
                //EL try Catch es necesario cuando la plantilla tiene formatos desconocidos
                //esto hace que continue sin importar las fallas dentro del excel
                try
                {
                    sheet = excel.Workbook.Worksheets["kardex"];
                }
                catch (Exception)
                {
                    sheet = excel.Workbook.Worksheets["kardex"];
                }

                //DIRECCION Y TELEFONO
                sheet.Cells["A3"].Value = cabecera.RAZON_SOCIAL;

                //RAZON SOCIAL
                sheet.Cells["A4"].Value = $"{cabecera.DIRECCION} - {cabecera.TELEFONO}";

                //ARTICULO
                sheet.Cells["A5"].Value = cabecera.UBIGEO_DESC;

                //ARTICULO
                sheet.Cells["D8"].Value = $"{cabecera.CODIGO_ARTICULO}-{cabecera.NOMBRE_ARTICULO}";

                //insertan las filas
                int filaInicio = 12;
                var fila = 0;
                if (detalle.Count() > 1)
                    sheet.InsertRow(filaInicio + 1, detalle.Count() - 1, filaInicio);

                foreach (var dato in detalle)
                {
                    var fecha = dato.FECHA.Value.ToString("dd/MM/yy");
                    sheet.Cells[$"A{filaInicio + fila}"].Value = fecha.Substring(0, 2);
                    sheet.Cells[$"B{filaInicio + fila}"].Value = fecha.Substring(3, 2);
                    sheet.Cells[$"C{filaInicio + fila}"].Value = fecha.Substring(6, 2);

                    sheet.Cells[$"D{filaInicio + fila}"].Value = dato.DETALLE;

                    if (dato.TIPO == "INGRESO")
                    {
                        sheet.Cells[$"E{filaInicio + fila}"].Value = dato.CANTIDAD_ENTRADA;
                        sheet.Cells[$"F{filaInicio + fila}"].Value = dato.PRECIO_ENTRADA;
                        sheet.Cells[$"G{filaInicio + fila}"].Value = dato.CANTIDAD_ENTRADA * dato.PRECIO_ENTRADA;
                        //EXISTENCIAS
                        sheet.Cells[$"K{filaInicio + fila}"].Formula = $"E{filaInicio + fila}+K{filaInicio + fila - 1}";
                        sheet.Cells[$"M{filaInicio + fila}"].Formula = $"G{filaInicio + fila}+M{filaInicio + fila - 1}";//EEXISTENCIA
                        sheet.Cells[$"L{filaInicio + fila}"].Formula = $"M{filaInicio + fila}/K{filaInicio + fila}";//VALOR UNITARIO

                    }

                    if (dato.TIPO == "SALIDA")
                    {
                        sheet.Cells[$"H{filaInicio + fila}"].Value = dato.CANTIDAD_SALIDA;
                        sheet.Cells[$"I{filaInicio + fila}"].Value = dato.PRECIO_SALIDA;
                        sheet.Cells[$"J{filaInicio + fila}"].Value = dato.CANTIDAD_SALIDA * dato.PRECIO_SALIDA;

                        //EXISTENCIAS
                        sheet.Cells[$"K{filaInicio + fila}"].Formula = $"K{filaInicio + fila - 1}-H{filaInicio + fila}";//CANTIDAD
                        sheet.Cells[$"M{filaInicio + fila}"].Formula = $"M{filaInicio + fila - 1}-J{filaInicio + fila}";//EXISTENCIA
                        sheet.Cells[$"L{filaInicio + fila}"].Formula = $"M{filaInicio + fila}/K{filaInicio + fila}";//VALOR UNITARIO

                    }

                    if (dato.TIPO == "SALDO")
                    {
                        sheet.Cells[$"K{filaInicio + fila}"].Value = dato.CANTIDAD_SALDO;
                        sheet.Cells[$"L{filaInicio + fila}"].Value = dato.PRECIO_SALDO;
                        sheet.Cells[$"M{filaInicio + fila}"].Value = dato.CANTIDAD_SALDO * dato.PRECIO_SALDO;


                    }

                    fila++;
                }
                return excel.GetAsByteArray();
            }
        }
    }
}

