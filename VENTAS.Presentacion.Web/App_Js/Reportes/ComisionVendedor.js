var _ComisionVendedorVM = new ComisionVendedorVM();
$(document).ready(function () {

    ko.applyBindings(_ComisionVendedorVM, document.getElementById("divComisionVendedor"));


    $(".date").datetimepicker({
        format: 'DD/MM/YYYY',
        locale: 'es'

    });

    $("#txtFechaInicioFiltro").val(moment().startOf('month').format('DD/MM/YYYY'));
    $("#txtFechaFinFiltro").val(moment().endOf('month').format('DD/MM/YYYY'));
    $("#txtFiltro").on("keypress", function (event) {
        var key = event.keyCode || event.which;
        if (key == 13) {
            _ComisionVendedorVM.Buscar();
        }
    });
    _ComisionVendedorVM.Buscar();

});



function ComisionVendedorVM() {
    var self = this;
    self.pageSize = 10;


    self.Grilla = ko.observableArray([]);//ko.observable(new PaginationGridViewModel());
   
    self.ComisionVendedor = ko.observable({});
    self.ComisionVendedorDefault = function () {
        self.ComisionVendedor({
            ID_EMPLEADO_SUCURSAL: ko.observable(""),
            VENDEDOR: ko.observable(""),
            MONTO_FACTURADO: ko.observable(""),
            COMISION: ko.observable("")
        });
    };




    //LISTAR
    self.Listar = function () {

        self.Grilla([]);
        AjaxRequest({
            url: '/Reportes/Reporte/ListarComisionVendedor',
            progress: true,
            data: {
                ID_SUCURSAL: CONF.PARAMETROS.USUARIO_SUCURSAL_SELECTED.ID_SUCURSAL,
                DESCRIPCION: $("#txtFiltro").val() == '' ? null : $("#txtFiltro").val(),
                FECHA_INICIO: $("#txtFechaInicioFiltro").val() == '' ? null : $("#txtFechaInicioFiltro").val(),
                FECHA_FIN: $("#txtFechaFinFiltro").val() == '' ? null : $("#txtFechaFinFiltro").val()

            },
            success: function (response) {
               
                self.Grilla(response);
               

            }
        });

    };


    //ACCIONES
    self.Buscar = function () {
        self.Listar();

    }

    self.Excel = function (row) {

        var parameters = {
            ID_SUCURSAL: null,
            ID_EMPLEADO_SUCURSAL:row.ID_EMPLEADO_SUCURSAL,
            DESCRIPCION: null,
            FECHA_INICIO: $("#txtFechaInicioFiltro").val() == '' ? null : $("#txtFechaInicioFiltro").val(),
            FECHA_FIN: $("#txtFechaFinFiltro").val() == '' ? null : $("#txtFechaFinFiltro").val()
        };
        DownloadFileManagerByUrl("/Reportes/Reporte/ListarComisionVendedorDetalle", parameters);
    };
    self.ExcelTodo = function () {

        var parameters = {
            ID_SUCURSAL: CONF.PARAMETROS.USUARIO_SUCURSAL_SELECTED.ID_SUCURSAL,
            ID_EMPLEADO_SUCURSAL: null,
            DESCRIPCION: $("#txtFiltro").val() == '' ? null : $("#txtFiltro").val(),
            FECHA_INICIO: $("#txtFechaInicioFiltro").val() == '' ? null : $("#txtFechaInicioFiltro").val(),
            FECHA_FIN: $("#txtFechaFinFiltro").val() == '' ? null : $("#txtFechaFinFiltro").val()
        };
        DownloadFileManagerByUrl("/Reportes/Reporte/ListarComisionVendedorDetalle", parameters);
    };
}

