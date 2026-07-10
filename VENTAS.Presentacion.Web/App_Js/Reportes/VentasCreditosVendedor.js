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
    self.pageSize = 20;

    self.Vendedores = ko.observableArray([]);
    self.Grilla = ko.observable(new PaginationGridViewModel());

    

    //LISTAR
    self.Grilla().PaginationListar = function () {

        self.Grilla().Data([]);
        AjaxRequest({
            url: '/Reportes/Reporte/ListarCreditosPorVendedor',
            progress: true,
            data: {
                Data: {
                    ID_SUCURSAL: CONF.PARAMETROS.USUARIO_SUCURSAL_SELECTED.ID_SUCURSAL,
                    FECHA_INICIO: $("#txtFechaInicioFiltro").val() === '' ? null : $("#txtFechaInicioFiltro").val(),
                    FECHA_FIN: $("#txtFechaFinFiltro").val() === '' ? null : $("#txtFechaFinFiltro").val(),
                    ID_EMPLEADO_SUCURSAL: $("#ddlVendedor").val() === '' ? null : $("#ddlVendedor").val()
                },
                pageNumber: self.Grilla().pageNumber(),
                pageSize: 25//self.Grilla().pageSize
            },
            success: function (response) {
                
                self.Grilla().TotalPages(response.TotalPages);
                self.Grilla().TotalRows(response.TotalRows);
                self.Grilla().Data(response.Data);

            }
        });

    };

    //VENDEDORES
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
        self.Grilla().pageNumber(1);
        self.Grilla().PaginationListar();

    }


    self.ExcelTodo = function () {

        var parameters = {
            ID_SUCURSAL: CONF.PARAMETROS.USUARIO_SUCURSAL_SELECTED.ID_SUCURSAL,
            ID_SUCURSAL_NOMBRE: CONF.PARAMETROS.USUARIO_SUCURSAL_SELECTED.RAZON_SOCIAL,
            FECHA_INICIO: $("#txtFechaInicioFiltro").val() == '' ? null : $("#txtFechaInicioFiltro").val(),
            FECHA_FIN: $("#txtFechaFinFiltro").val() == '' ? null : $("#txtFechaFinFiltro").val(),
            ID_EMPLEADO_SUCURSAL: $("#ddlVendedor").val() === '' ? null : $("#ddlVendedor").val()
        };
        DownloadFileManagerByUrl("/Reportes/Reporte/ListarCreditosPorVendedorDescargar", parameters);
    };
}

