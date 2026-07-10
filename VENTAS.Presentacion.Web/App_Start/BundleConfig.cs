using System.Web;
using System.Web.Optimization;

namespace VENTAS.Presentacion.Web
{
    public class BundleConfig
    {
        public static void RegisterBundles(BundleCollection bundles)
        {
            //*****************HOJAS DE ESTILO********************//

            bundles.Add(new StyleBundle("~/Content/css-login").Include(
                                   "~/Content/bootstrap.css",
                                   "~/Content/bootstrap-theme.css",
                                   "~/Content/font-awesome.css",
                                   "~/Content/site.css"
                                    ));

            bundles.Add(new StyleBundle("~/Content/css-layout").Include(
                                  "~/Content/bootstrap.css",
                                  "~/Content/bootstrap-theme.css",
                                  "~/Content/bootstrap-datetimepicker.css",
                                  "~/Content/toastr.min.css",
                                  "~/Content/font-awesome.css",
                                  "~/Content/DataTables/css/dataTables.bootstrap.css",
                                  "~/Content/site.css",
                                  "~/Content/custom-modern-ui.css"
                                   ));

            bundles.Add(new StyleBundle("~/Content/css-jquery-ui").Include(
                                 "~/Content/jquery.ui/jquery-ui.min.css"                                 
                                  ));
            //*****************JAVASCRIPT********************//
            bundles.Add(new ScriptBundle("~/bundles/js-login").Include(
                         "~/Scripts/jquery-3.1.1.js"
                        , "~/Scripts/bootstrap.js"
                        , "~/Scripts/jquery.validate.js"
                        , "~/App_Js/Configuracion.js"
                        , "~/App_Js/Helper.js"
                        , "~/App_Js/Login.js"

                      ));

            bundles.Add(new ScriptBundle("~/bundles/js-jquery").Include(
                         "~/Scripts/modernizr-2.6.2.js"
                        , "~/Scripts/jquery-3.1.1.js"
                        , "~/Scripts/jquery.validate.js"
                        , "~/Scripts/jquery-ui-widget-factory.min.js"
                        ,"~/Scripts/jquery-ui.min.js"//agregado
                        , "~/Scripts/moment.js"
                        , "~/Scripts/moment-with-locales.js"
                        , "~/Scripts/bootstrap.js"
                        ,"~/Scripts/DataTables/jquery.dataTables.js"
                        ,"~/Scripts/DataTables/dataTables.bootstrap.js"
                        , "~/Scripts/bootstrap-datetimepicker-4.17.js"
                        , "~/Scripts/aes.js"
                        , "~/Scripts/toastr.min.js"

                      ));

            bundles.Add(new ScriptBundle("~/bundles/js-knockout").Include(
                       "~/Scripts/knockout-3.4.2.js",
                       "~/Scripts/knockout.mapping-latest.js"

                     ));
            
         bundles.Add(new ScriptBundle("~/bundles/js-layout-helper").Include(
                        "~/App_Js/HelperModal.js",
                        "~/App_Js/FileManager.js",
                        "~/App_Js/HelperKnockout.js"
                     ));

            bundles.Add(new ScriptBundle("~/bundles/js-layout").Include(
                        "~/App_Js/Configuracion.js"
                        , "~/App_Js/Helper.js"
                     ));

            /***********************************************/
            //ALMACEN
            bundles.Add(new ScriptBundle("~/bundles/almacen/js-stock").Include(
                 "~/App_Js/Almacen/Articulo/stock.js"
              ));

            bundles.Add(new ScriptBundle("~/bundles/almacen/js-articulo").Include(
                       "~/App_Js/Almacen/Articulo/articulo.js"
                    ));

            bundles.Add(new ScriptBundle("~/bundles/almacen/js-categoria").Include(
                       "~/App_Js/Almacen/Categoria/categoria.js"
                    ));

            bundles.Add(new ScriptBundle("~/bundles/almacen/js-unidad_medida").Include(
                      "~/App_Js/Almacen/UnidadMedida/unidad_medida.js"
                   ));

            bundles.Add(new ScriptBundle("~/bundles/almacen/js-salida").Include(
                      "~/App_Js/Almacen/Salida/salida.js"
                   ));

            bundles.Add(new ScriptBundle("~/bundles/almacen/js-ingreso").Include(
                      "~/App_Js/Almacen/Ingreso/ingreso.js"
                   ));
            //COMPRAS - INGRESO
            bundles.Add(new ScriptBundle("~/bundles/compras/js-ingreso").Include(
                       "~/App_Js/Compras/Ingreso/ingreso.js"
                    ));

            bundles.Add(new ScriptBundle("~/bundles/compras/js-proveedor").Include(
                       "~/App_Js/Compras/Proveedor/proveedor.js"
                    ));


            //MANTENIMIENTO
            bundles.Add(new ScriptBundle("~/bundles/mantenimiento/js-sucursal").Include(
                       "~/App_Js/Mantenimiento/Sucursal/sucursal.js"
                    ));

            bundles.Add(new ScriptBundle("~/bundles/mantenimiento/js-usuario").Include(
                      "~/Scripts/tree.min.js",
                      "~/App_Js/Mantenimiento/Usuario/usuario.js"
                   ));

           

            //VENTAS
            bundles.Add(new ScriptBundle("~/bundles/venta/js-venta").Include(
                        //"~/Scripts/jquery-ui.min.js",
                        "~/App_Js/Ventas/Venta/venta.js"
                     ));
            bundles.Add(new ScriptBundle("~/bundles/venta/js-credito").Include(
                      "~/Scripts/jquery-ui.min.js",
                      "~/App_Js/Ventas/Venta/credito.js"
                   ));

            bundles.Add(new ScriptBundle("~/bundles/venta/js-nota-credito").Include(
                      "~/App_Js/Ventas/Venta/nota-credito.js"
                   ));

            bundles.Add(new ScriptBundle("~/bundles/venta/js-nota-credito-temp").Include(
                     "~/App_Js/Ventas/Venta/nota-credito-temp.js"
                  ));

            //FLUJO CAJA
            bundles.Add(new ScriptBundle("~/bundles/caja/js-flujoCaja").Include(
                        "~/App_Js/Caja/flujo_caja.js"
                     ));

            //REPORTES
            bundles.Add(new ScriptBundle("~/bundles/reporte/js-comision-vendedor").Include(
                       "~/App_Js/Reportes/ComisionVendedor.js"
                    ));

            bundles.Add(new ScriptBundle("~/bundles/reporte/js-creditos-por-cobrar").Include(
                       "~/App_Js/Reportes/CreditosPorCobrar.js"
                    ));

        }
    }
}
