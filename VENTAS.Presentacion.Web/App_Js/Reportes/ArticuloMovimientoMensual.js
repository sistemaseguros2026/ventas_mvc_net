var _ReporteVM = new ReporteVM();
$(document).ready(function () {

    ko.applyBindings(_ReporteVM, document.getElementById("divReporte"));
    _ReporteVM.EmpleadosListar();

    $(".date").datetimepicker({
        format: 'DD/MM/YYYY',
        locale: 'es'

    });

    $("#txtFechaInicioFiltro").val(moment().startOf('month').format('DD/MM/YYYY'));
    $("#txtFechaFinFiltro").val(moment().endOf('month').format('DD/MM/YYYY'));

    _ReporteVM.Buscar();

});



function ReporteVM() {
    var self = this;

    
    self.ListaArticulos = ko.mapping.fromJS([]);
    self.Vendedores = ko.observableArray([]);

    //LISTAR
    self.EmpleadosListar = function () {

        self.Vendedores([]);
        AjaxRequest({
            url: '/Ventas/Venta/ListarEmpleadoSucursal',
            data: {
                ID_SUCURSAL: CONF.PARAMETROS.USUARIO_SUCURSAL_SELECTED.ID_SUCURSAL,
                ID_CARGO: '3'
            },

            success: function (response) {
                $.each(response, function (i, v) {
                    self.Vendedores.push(v);
                });

            }
        });

    };

    //ACCIONES
    self.Buscar = function () {
        AjaxRequest({
            url: '/Reportes/Reporte/ObtenerArticuloMovimientoMensual',
            progress: true,
            data: {
                ID_SUCURSAL: CONF.PARAMETROS.USUARIO_SUCURSAL_SELECTED.ID_SUCURSAL,
                ID_SUCURSAL_NOMBRE: CONF.PARAMETROS.USUARIO_SUCURSAL_SELECTED.RAZON_SOCIAL,
                FECHA_INICIO: $("#txtFechaInicioFiltro").val() == '' ? null : $("#txtFechaInicioFiltro").val(),
                FECHA_FIN: $("#txtFechaFinFiltro").val() == '' ? null : $("#txtFechaFinFiltro").val(),
                CODIGO_ARTICULO: $("#txtCodigoArticuloFiltro").val() == '' ? null : $("#txtCodigoArticuloFiltro").val(),
                ID_EMPLEADO_SUCURSAL: $("#ddlVendedorFiltro").val() == '' ? null : $("#ddlVendedorFiltro").val()
            },
            success: function (response) {
                
                ko.mapping.fromJS(response, self.ListaArticulos);

            }
        });

    }


    self.ExcelTodo = function () {

        var parameters = {
            ID_SUCURSAL: CONF.PARAMETROS.USUARIO_SUCURSAL_SELECTED.ID_SUCURSAL,
            ID_SUCURSAL_NOMBRE: CONF.PARAMETROS.USUARIO_SUCURSAL_SELECTED.RAZON_SOCIAL,
            FECHA_INICIO: $("#txtFechaInicioFiltro").val() == '' ? null : $("#txtFechaInicioFiltro").val(),
            FECHA_FIN: $("#txtFechaFinFiltro").val() == '' ? null : $("#txtFechaFinFiltro").val(),
            CODIGO_ARTICULO: $("#txtCodigoArticuloFiltro").val() == '' ? null : $("#txtCodigoArticuloFiltro").val(),
            ID_EMPLEADO_SUCURSAL: $("#ddlVendedorFiltro").val() == '' ? null : $("#ddlVendedorFiltro").val()
        };
        DownloadFileManagerByUrl("/Reportes/Reporte/ObtenerArticuloMovimientoMensualDescargar", parameters);
    };
}

