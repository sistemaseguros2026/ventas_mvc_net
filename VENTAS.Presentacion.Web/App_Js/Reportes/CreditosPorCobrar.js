var _CreditosPorCobrarVM = new CreditosPorCobrarVM();
$(document).ready(function () {

    ko.applyBindings(_CreditosPorCobrarVM, document.getElementById("divCreditosPorCobrar"));
       
    
    $("#txtFiltro").on("keypress", function (event) {
        var key = event.keyCode || event.which;
        if (key == 13) {
            _CreditosPorCobrarVM.Buscar();
        }
    });
    _CreditosPorCobrarVM.Buscar();

});



function CreditosPorCobrarVM() {
    var self = this;
    self.pageSize = 10;

    //self.NroTotalCreditos = ko.observable(0);
    self.MontoTotalPendiente = ko.observable(0.00);
    self.MontoTotalVenta = ko.observable(0.00);

    self.Grilla = ko.observableArray([]);//ko.observable(new PaginationGridViewModel());
   
    self.CreditosPorCobrar = ko.observable({});
    self.CreditosPorCobrarDefault = function () {
        self.CreditosPorCobrar({
            ID_EMPLEADO_SUCURSAL: ko.observable(""),
            VENDEDOR: ko.observable(""),
            MONTO_FACTURADO: ko.observable(""),
            COMISION: ko.observable("")
        });
    };




    //LISTAR
    self.Listar = function () {

        self.Grilla([]);
        self.MontoTotalPendiente(0.00);
        self.MontoTotalVenta(0.00);
        AjaxRequest({
            url: '/Reportes/Reporte/ListarCreditosPorCobrar',
            progress: true,
            data: {
                ID_SUCURSAL: CONF.PARAMETROS.USUARIO_SUCURSAL_SELECTED.ID_SUCURSAL,
                CLIENTE_NOMBRE: $("#txtFiltro").val() == '' ? null : $("#txtFiltro").val()
            },
            success: function (response) {

                response.forEach(function(item) {
                    self.MontoTotalPendiente(self.MontoTotalPendiente() + item.TOTAL_PAGO_PENDIENTE);
                    self.MontoTotalVenta(self.MontoTotalVenta() + item.TOTAL_VENTA);
                });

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
            ID_SUCURSAL: CONF.PARAMETROS.USUARIO_SUCURSAL_SELECTED.ID_SUCURSAL,
            CLIENTE_NOMBRE: null,
            ID_CLIENTE: row.ID_CLIENTE
        };
        DownloadFileManagerByUrl("/Reportes/Reporte/ListarCreditosPorCobrarDetalle", parameters);
    };
    self.ExcelTodo = function () {

        var parameters = {
            ID_SUCURSAL: CONF.PARAMETROS.USUARIO_SUCURSAL_SELECTED.ID_SUCURSAL,
            CLIENTE_NOMBRE: $("#txtFiltro").val() == '' ? null : $("#txtFiltro").val(),
            ID_CLIENTE: null
        };
        DownloadFileManagerByUrl("/Reportes/Reporte/ListarCreditosPorCobrarDetalle", parameters);
    };
}

