using System;
using System.Data;
using System.Data.SqlClient;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using VENTAS.Dominio.Entidades;
using VENTAS.Dominio.EntidadesTransaccionales;
using VENTAS.Infraestructura.Dao;
using VENTAS.Infraestructura.Helper;
using VENTAS.Dominio.Interfaces;
using System.Threading.Tasks;
using OfficeOpenXml;

namespace VENTAS.Infraestructura.Repositorio
{
    public class ReporteRepository : IReporteRepository
    {
        #region COMISION VENDEDOR
        public ResultEntityResponse<IEnumerable<comision_vendedor>> ListarComisionVendedor(comision_vendedor entidad)
        {
            var response = new ResultEntityResponse<IEnumerable<comision_vendedor>>();
            try
            {
                var data = new SqlAdapter().Listar<comision_vendedor>("USP_SEL_COMISION_VENDEDOR_LISTAR",
                    entidad.ID_SUCURSAL,
                    entidad.DESCRIPCION,
                    entidad.FECHA_INICIO == null ? null : entidad.FECHA_INICIO.Value.ToString("yyyyMMdd"),
                    entidad.FECHA_FIN == null ? null : entidad.FECHA_FIN.Value.ToString("yyyyMMdd"),
                    entidad.ID_EMPLEADO_SUCURSAL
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
        public ResultEntityResponse<IEnumerable<comision_vendedor>> ListarComisionVendedorDetalle(comision_vendedor entidad)
        {
            var response = new ResultEntityResponse<IEnumerable<comision_vendedor>>();
            try
            {
                var data = new SqlAdapter().Listar<comision_vendedor>("USP_SEL_COMISION_VENDEDOR_LISTAR_DETALLE",
                    entidad.ID_SUCURSAL,
                    entidad.ID_EMPLEADO_SUCURSAL,
                    entidad.DESCRIPCION,
                    entidad.FECHA_INICIO == null ? null : entidad.FECHA_INICIO.Value.ToString("yyyyMMdd"),
                    entidad.FECHA_FIN == null ? null : entidad.FECHA_FIN.Value.ToString("yyyyMMdd"));

                response.Data = data;
            }
            catch (Exception ex)
            {
                response.SetError();
                ex.WriteLogExeption();

            }
            return response;
        }
        #endregion


        #region VENTAS POR RANGO DE FECHAS
        public async Task<venta_rango_fecha_cabecera> DarVentasPorRangoCabecera(venta_rango_fecha entidad)
        {
            var response = new venta_rango_fecha_cabecera();

            try
            {
                response = new SqlAdapter().Dar<venta_rango_fecha_cabecera>("USP_RPT_VENTAS_POR_RANGO_FECHA_CABECERA",
                                                                            entidad.ID_SUCURSAL,
                                                                            entidad.FECHA_INICIO,
                                                                            entidad.FECHA_FIN,
                                                                            entidad.ID_TIPO_VENTA,
                                                                            entidad.ID_EMPLEADO_SUCURSAL
                );



            }
            catch (Exception ex)
            {
                ex.WriteLogExeption();

            }
            return await Task.FromResult(response);
        }
        public async Task<PaginadoResponse<venta_rango_fecha_detalle>> ListarVentasPorRangoDetalle(PaginadoRequest<venta_rango_fecha> entidad)
        {
            var response = new PaginadoResponse<venta_rango_fecha_detalle>() { StateResult = true };
            try
            {
                var result = new SqlAdapter().Paginar<venta_rango_fecha_detalle>("USP_RPT_VENTAS_POR_RANGO_FECHA_PAGINADO",
                    entidad.Data.ID_SUCURSAL,
                    entidad.Data.FECHA_INICIO,
                    entidad.Data.FECHA_FIN,
                    entidad.Data.ID_TIPO_VENTA,
                    entidad.Data.ID_EMPLEADO_SUCURSAL,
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
            return await Task.FromResult(response);
        }
        public byte[] VentasPorRangoExcelByte(venta_rango_fecha datosGenerales, venta_rango_fecha_cabecera cabecera, IEnumerable<venta_rango_fecha_detalle> detalle, Stream sfile)
        {
            //FileInfo file = new FileInfo(Configuracion.GetPathPlantillaDistrito);
            using (ExcelPackage excel = new ExcelPackage(sfile))
            {
                ExcelWorksheet sheet;
                //EL try Catch es necesario cuando la plantilla tiene formatos desconocidos
                //esto hace que continue sin importar las fallas dentro del excel
                try
                {
                    sheet = excel.Workbook.Worksheets["VENTA"];
                }
                catch (Exception)
                {
                    sheet = excel.Workbook.Worksheets["VENTA"];
                }

                //TITULO
                sheet.Cells["B1"].Value = $"Reporte de Ventas - {datosGenerales.ID_SUCURSAL_NOMBRE}";

                //FECHA INICIO
                sheet.Cells["A4"].Value = datosGenerales.FECHA_INICIO.Value.ToString("dd/MM/yyyy");

                //FECHA FINAL
                sheet.Cells["C4"].Value = datosGenerales.FECHA_FIN.Value.ToString("dd/MM/yyyy");

                //CANTIDAD DE VENTAS
                //TOTAL
                sheet.Cells["A8"].Value = cabecera.CANTIDAD_VENTA;
                //CONTADO
                sheet.Cells["B8"].Value = cabecera.CANTIDAD_CONTADO;
                //CREDITO
                sheet.Cells["C8"].Value = cabecera.CANTIDAD_CREDITO;

                //MONTO TOTAL DE VENTAS
                //TOTAL
                sheet.Cells["E8"].Value = cabecera.TOTAL_VENTA;
                //PAGADO
                sheet.Cells["F8"].Value = cabecera.TOTAL_PAGADO;
                //PENDIENTE
                sheet.Cells["G8"].Value = cabecera.TOTAL_PENDIENTE;

                //CANTIDAD DE VENTAS
                //CONTADO
                sheet.Cells["I8"].Value = cabecera.TOTAL_CONTADO;
                //CREDITO
                sheet.Cells["J8"].Value = cabecera.TOTAL_CREDITO;


                //insertan las filas
                int filaInicio = 11;
                var fila = 0;
                if (detalle.Count() > 1)
                    sheet.InsertRow(filaInicio + 1, detalle.Count() - 1, filaInicio);

                foreach (var dato in detalle)
                {
                    //FECHA VENTA
                    sheet.Cells[$"A{filaInicio + fila}"].Value = dato.FECHA_VENTA;

                    //ESTADO COMPROBANTE
                    sheet.Cells[$"B{filaInicio + fila}"].Value = dato.ESTADO_NOMBRE;

                    //TIPO VENTA
                    sheet.Cells[$"C{filaInicio + fila}"].Value = dato.ID_TIPO_VENTA_NOMBRE;

                    //DNI/RUC
                    sheet.Cells[$"D{filaInicio + fila}"].Value = dato.CLIENTE_NUMERO_DOCUMENTO;

                    //CLIENTE
                    sheet.Cells[$"E{filaInicio + fila}"].Value = dato.CLIENTE_NOMBRE;

                    //N° SERIE
                    sheet.Cells[$"I{filaInicio + fila}"].Value = dato.SERIE_COMPROBANTE;

                    //N° COMPROBANTE
                    sheet.Cells[$"J{filaInicio + fila}"].Value = dato.NUMERO_COMPROBANTE;

                    //TOTAL VENTA
                    sheet.Cells[$"K{filaInicio + fila}"].Value = dato.TOTAL_VENTA;

                    //TOTAL PAGADO
                    sheet.Cells[$"L{filaInicio + fila}"].Value = dato.TOTAL_PAGADO;

                    //PAGO PENDIENTE
                    sheet.Cells[$"M{filaInicio + fila}"].Value = dato.TOTAL_PAGO_PENDIENTE;

                    //SERIE DE COMPROBANTE QUE MODIFICA
                    sheet.Cells[$"N{filaInicio + fila}"].Value = dato.SERIE_COMPROBANTE_MODIFICA;

                    //NUMERO DE COMPROBANTE QUE MODIFICA
                    sheet.Cells[$"O{filaInicio + fila}"].Value = dato.NUMERO_COMPROBANTE_MODIFICA;

                    //FECHA DE COMPROBANTE QUE MODIFICA
                    sheet.Cells[$"P{filaInicio + fila}"].Value = dato.FECHA_COMPROBANTE_MODIFICA;

                    //ESTADO PAGO 
                    sheet.Cells[$"Q{filaInicio + fila}"].Value = dato.ESTADO_PAGO_NOMBRE;

                    //VENDEDOR
                    sheet.Cells[$"R{filaInicio + fila}"].Value = dato.NOMBRES_EMPLEADO;

                    fila++;
                }

                return excel.GetAsByteArray();
            }
        }

        #endregion

        #region FLUJO DE CAJA MENSUAL
        public flujo_caja_mensual ObtenerFlujosCajaMensual(venta_rango_fecha entidad)
        {
            var response = new flujo_caja_mensual();

            try
            {
                response = new SqlAdapter().Dar<flujo_caja_mensual>("USP_RPT_FLUJO_CAJA_MENSUAL",
                    entidad.ID_SUCURSAL, entidad.FECHA_INICIO, entidad.FECHA_FIN
                );

                response.EgresosDetalles = new SqlAdapter().Listar<flujo_caja_mensual_egresos_detalle>("USP_RPT_FLUJO_CAJA_MENSUAL_EGRESOS_DETALLE",
                    entidad.ID_SUCURSAL, entidad.FECHA_INICIO, entidad.FECHA_FIN
                );



            }
            catch (Exception ex)
            {
                ex.WriteLogExeption();

            }
            return response;
        }
        #endregion

        #region ARTICULO MOVIMIENTO MENSUAL
        public IEnumerable<articulo_movimiento_mensual> ObtenerArticuloMovimientoMensual(venta_rango_fecha entidad)
        {
            IEnumerable<articulo_movimiento_mensual> response = new List<articulo_movimiento_mensual>();

            try
            {
                response = new SqlAdapter().Listar<articulo_movimiento_mensual>("USP_RPT_ARTICULOS_MOVIMIENTO_MENSUAL",
                    entidad.ID_SUCURSAL, entidad.FECHA_INICIO, entidad.FECHA_FIN,entidad.CODIGO_ARTICULO,entidad.ID_EMPLEADO_SUCURSAL
                );


            }
            catch (Exception ex)
            {
                ex.WriteLogExeption();

            }
            return response;
        }
        public byte[] ObtenerArticuloMovimientoMensualByte(venta_rango_fecha datosGenerales, IEnumerable<articulo_movimiento_mensual> detalle, Stream sfile)
        {
            //FileInfo file = new FileInfo(Configuracion.GetPathPlantillaDistrito);
            using (ExcelPackage excel = new ExcelPackage(sfile))
            {
                ExcelWorksheet sheet;
                //EL try Catch es necesario cuando la plantilla tiene formatos desconocidos
                //esto hace que continue sin importar las fallas dentro del excel
                try
                {
                    sheet = excel.Workbook.Worksheets[1];
                }
                catch (Exception)
                {
                    sheet = excel.Workbook.Worksheets[1];
                }

                //TITULO
                sheet.Cells["B3"].Value = $"Movimiento de Articulos por Vendedor - {datosGenerales.ID_SUCURSAL_NOMBRE}";

                //FECHA INICIO
                sheet.Cells["A6"].Value = datosGenerales.FECHA_INICIO.Value.ToString("dd/MM/yyyy");

                //FECHA FINAL
                sheet.Cells["C6"].Value = datosGenerales.FECHA_FIN.Value.ToString("dd/MM/yyyy");


                //insertan las filas
                int filaInicio = 10;
                var fila = 0;
                if (detalle.Count() > 1)
                    sheet.InsertRow(filaInicio + 1, detalle.Count() - 1, filaInicio);

                foreach (var dato in detalle)
                {
                    //VENDEDOR
                    sheet.Cells[$"A{filaInicio + fila}"].Value = dato.VENDEDOR;

                    //CODIGO
                    sheet.Cells[$"B{filaInicio + fila}"].Value = dato.CODIGO;

                    //ARTICULO_NOMBRE
                    sheet.Cells[$"C{filaInicio + fila}"].Value = dato.ARTICULO_NOMBRE;

                    //CATEGORIA_NOMBRE
                    sheet.Cells[$"D{filaInicio + fila}"].Value = dato.CATEGORIA_NOMBRE;

                    //CANTIDAD_VENDIDA
                    sheet.Cells[$"E{filaInicio + fila}"].Value = dato.CANTIDAD_VENDIDA;

                    //CANTIDAD_GRATUITA
                    sheet.Cells[$"F{filaInicio + fila}"].Value = dato.CANTIDAD_GRATUITA;

                    //CANTIDAD TOTAL
                    sheet.Cells[$"G{filaInicio + fila}"].Value = (dato.CANTIDAD_VENDIDA+dato.CANTIDAD_GRATUITA);

                    //MONTO_VENDIDO
                    sheet.Cells[$"H{filaInicio + fila}"].Value = dato.MONTO_VENDIDO;

                    //MONTO_GRATUITO
                    sheet.Cells[$"I{filaInicio + fila}"].Value = dato.MONTO_GRATUITO;

                   

                    fila++;
                }

                return excel.GetAsByteArray();
            }
        }
        #endregion

        #region VENTA ARTICULOS TOP
        public IEnumerable<object> ObtenerVentaArticulosTop(venta_articulos_top filter)
        {
            IEnumerable<object> response = new List<object>();

            try
            {
                response = new SqlAdapter().Listar<object>("USP_RPT_VENTA_ARTICULOS_TOP_CONSOLIDADO",
                                        filter.ID_SUCURSAL,
                                        filter.TOP,
                                        filter.ORDENAR,
                                        filter.FECHA_INICIO,
                                        filter.FECHA_FIN
                );


            }
            catch (Exception ex)
            {
                ex.WriteLogExeption();

            }
            return response;
        }
        public IEnumerable<object> ObtenerVentaArticulosTopDetalle(venta_articulos_top filter)
        {
            IEnumerable<object> response = new List<object>();

            try
            {
                response = new SqlAdapter().Listar<object>("USP_RPT_VENTA_ARTICULOS_TOP_DETALLE",
                                        filter.ID_SUCURSAL,
                                        filter.TOP,
                                        filter.ORDENAR,
                                        filter.FECHA_INICIO,
                                        filter.FECHA_FIN
                );


            }
            catch (Exception ex)
            {
                ex.WriteLogExeption();

            }
            return response;
        }
        #endregion

        #region CREDITOS POR VENDEDOR
        public PaginadoResponse<vendedor_creditos> ListarCreditosPorVendedor(PaginadoRequest<venta_rango_fecha> entidad)
        {
            var response = new PaginadoResponse<vendedor_creditos>() { StateResult = true };
            try
            {
                var result = new SqlAdapter().Paginar<vendedor_creditos>("USP_RPT_CREDITOS_POR_VENDEDOR",
                    entidad.Data.ID_SUCURSAL,
                    entidad.Data.ID_EMPLEADO_SUCURSAL,
                    entidad.Data.FECHA_INICIO,
                    entidad.Data.FECHA_FIN,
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

        public byte[] CreditosPorVendedorExcelByte(venta_rango_fecha datosGenerales, IEnumerable<vendedor_creditos> detalle, Stream sfile)
        {
            //FileInfo file = new FileInfo(Configuracion.GetPathPlantillaDistrito);
            using (ExcelPackage excel = new ExcelPackage(sfile))
            {
                ExcelWorksheet sheet;
                //EL try Catch es necesario cuando la plantilla tiene formatos desconocidos
                //esto hace que continue sin importar las fallas dentro del excel
                try
                {
                    sheet = excel.Workbook.Worksheets["VENTA"];
                }
                catch (Exception)
                {
                    sheet = excel.Workbook.Worksheets["VENTA"];
                }

                //TITULO
                sheet.Cells["B1"].Value = $"Reporte de Creditos por Vendedor - {datosGenerales.ID_SUCURSAL_NOMBRE}";

                //FECHA INICIO
                sheet.Cells["A4"].Value = datosGenerales.FECHA_INICIO.Value.ToString("dd/MM/yyyy");

                //FECHA FINAL
                sheet.Cells["C4"].Value = datosGenerales.FECHA_FIN.Value.ToString("dd/MM/yyyy");


                //insertan las filas
                int filaInicio = 8;
                var fila = 0;
                if (detalle.Count() > 1)
                    sheet.InsertRow(filaInicio + 1, detalle.Count() - 1, filaInicio);

                foreach (var dato in detalle)
                {
                    //VENDEDOR
                    sheet.Cells[$"A{filaInicio + fila}"].Value = dato.NOMBRES_EMPLEADO;

                    //CLIENTE
                    sheet.Cells[$"B{filaInicio + fila}"].Value = dato.CLIENTE_NOMBRE;

                    //DIRECCION
                    sheet.Cells[$"C{filaInicio + fila}"].Value = dato.CLIENTE_DIRECCION;

                    //DEPARTAMENTO
                    sheet.Cells[$"D{filaInicio + fila}"].Value = dato.DEPARTAMENTO;

                    //PROVINCIA
                    sheet.Cells[$"E{filaInicio + fila}"].Value = dato.PROVINCIA;

                    //DISTRITO
                    sheet.Cells[$"F{filaInicio + fila}"].Value = dato.DISTRITO;

                    //SERIE COMPROBANTE
                    sheet.Cells[$"G{filaInicio + fila}"].Value = dato.SERIE_COMPROBANTE;

                    //NUMERO COMPROBANTE
                    sheet.Cells[$"H{filaInicio + fila}"].Value = dato.NUMERO_COMPROBANTE;

                    //FECHA VENTA
                    sheet.Cells[$"I{filaInicio + fila}"].Value = dato.FECHA_VENTA;

                    //TOTAL VENTA
                    sheet.Cells[$"J{filaInicio + fila}"].Value = dato.TOTAL_VENTA;

                    //DIAS CREDITO
                    sheet.Cells[$"K{filaInicio + fila}"].Value = dato.DIAS_CREDITO;

                    //FECHA VENCIMIENTO
                    sheet.Cells[$"L{filaInicio + fila}"].Value = dato.FECHA_PLAZO_CREDITO;

                    //DIAS TRANSCURRIDOS
                    sheet.Cells[$"M{filaInicio + fila}"].Value = dato.DIAS_FUERA_CREDITO;

                    //TOTAL AMORTIZADO
                    sheet.Cells[$"N{filaInicio + fila}"].Value = dato.TOTAL_PAGADO;

                    //TOTAL PENDIENTE
                    sheet.Cells[$"O{filaInicio + fila}"].Value = dato.TOTAL_PAGO_PENDIENTE;

                    fila++;
                }

                return excel.GetAsByteArray();
            }
        }
        #endregion
    }
}
