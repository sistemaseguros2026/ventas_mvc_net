var _ReporteVM = new ReporteVM();
$(document).ready(function () {

    ko.applyBindings(_ReporteVM, document.getElementById("divReporte"));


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

    
    self.Datos = ko.mapping.fromJS(
        {
            TOTAL_CONTADO: 0.00,
            TOTAL_AMOTIZADO: 0.00,
            TOTAL_CREDITOS: 0.00,
            TOTAL_CREDITO_PAGADO: 0.00,
            MONTO_SALIDA: 0.00,
            EgresosDetalles:[]
        }
    );



    //ACCIONES
    self.Buscar = function () {
        AjaxRequest({
            url: '/Reportes/Reporte/ObtenerFlujosCajaMensual',
            progress: true,
            data: {
                ID_SUCURSAL: CONF.PARAMETROS.USUARIO_SUCURSAL_SELECTED.ID_SUCURSAL,
                FECHA_INICIO: $("#txtFechaInicioFiltro").val() == '' ? null : $("#txtFechaInicioFiltro").val(),
                FECHA_FIN: $("#txtFechaFinFiltro").val() == '' ? null : $("#txtFechaFinFiltro").val()
            },
            success: function (response) {
                debugger; 
                ko.mapping.fromJS(response, self.Datos);

            }
        });

    }


    self.ExcelTodo = function () {

        var parameters = {
            ID_SUCURSAL: CONF.PARAMETROS.USUARIO_SUCURSAL_SELECTED.ID_SUCURSAL,
            ID_SUCURSAL_NOMBRE: CONF.PARAMETROS.USUARIO_SUCURSAL_SELECTED.RAZON_SOCIAL,
            FECHA_INICIO: $("#txtFechaInicioFiltro").val() == '' ? null : $("#txtFechaInicioFiltro").val(),
            FECHA_FIN: $("#txtFechaFinFiltro").val() == '' ? null : $("#txtFechaFinFiltro").val()
        };
        DownloadFileManagerByUrl("/Reportes/Reporte/ObtenerFlujosCajaMensualDescargar", parameters);
    };
}

