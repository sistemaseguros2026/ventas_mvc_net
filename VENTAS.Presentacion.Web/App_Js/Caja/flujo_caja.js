var _FlujoCajaVM = new FlujoCajaVM();
_FlujoCajaVM.FlujoCajaDefault();
$(document).ready(function () {

    ko.applyBindings(_FlujoCajaVM, document.getElementById("divFlujoCaja"));

    $(".date").datetimepicker({
        format: 'DD/MM/YYYY',
        locale: 'es'

    })
    $("#txtFechaCajaFiltro").on("blur", function () {
        var valid = ValidarFecha(this.value);
        if (!valid) {
            $(this).val(moment().format('DD/MM/YYYY'));
        }
    });
    $("#txtFechaCajaFiltro").val(moment().format('DD/MM/YYYY'));

    $("#txtDescripcionFiltro,#txtFechaCajaFiltro").on("keypress", function (event) {
        var key = event.keyCode || event.which;
        if (key == 13) {
            _FlujoCajaVM.Buscar();
        }
    });
    $("#ddlTipoOperacionFiltro").on("change", function () {
        _FlujoCajaVM.Buscar();
    });
    $("#ddlTipoFlujoFiltro").on("change", function () {
        _FlujoCajaVM.TipoOperacionFiltro([]);
        if ($(this).val() != "")
            _FlujoCajaVM.TipoOperacionListar(_FlujoCajaVM.TipoOperacionFiltro, $("#ddlTipoFlujoFiltro").val());

        _FlujoCajaVM.Buscar();
    });

    _FlujoCajaVM.Buscar();
});
function VerBotones(tipoOperacion) {

    var noPermitidos = ["10001", "10002", "20001"];
    var puedeVer = ko.utils.arrayFirst(noPermitidos, function (item) {
        return tipoOperacion == item;
    });
    return puedeVer != null ? false : true;
};
$("#divFlujoCajaModal").ModalPopUp({
    title: "Registro de Flujo Caja",
    fnOk: _FlujoCajaVM.Guardar,
    fnReady: function () {

        $("#frmFlujoCaja").validate({
            rules: {
                ddlTipoFlujo: { required: true },
                ddlTipoOperacion: { required: true },
                txtFechaCaja: { required: true },
                txtDescripcion: { required: true },
                txtMontoEntrada: { required: true },
                txtMontoSalida: { required: true }
            }
        }).resetForm();

        $("#txtMontoEntrada,#txtMontoSalida").NumeroDecimal();
        //$("#txtFechaCaja").val(moment().format('DD/MM/YYYY'));
        _FlujoCajaVM.FlujoCaja().FECHA_CAJA(moment().format('DD/MM/YYYY'));

        if (_FlujoCajaVM.ACCION == "N")
            _FlujoCajaVM.TipoOperacionListar(_FlujoCajaVM.TipoOperacion, _FlujoCajaVM.FlujoCaja().ID_TIPO_FLUJO(), ["10001", "10002", "20001"]);
        else {
            _FlujoCajaVM.FlujoCaja(_FlujoCajaVM.FlujoCajaSelected());
        }
        $("#ddlTipoFlujo").on("change", function () {
            _FlujoCajaVM.FlujoCaja().MONTO_ENTRADA(0);
            _FlujoCajaVM.FlujoCaja().MONTO_SALIDA(0);
            _FlujoCajaVM.TipoOperacionListar(_FlujoCajaVM.TipoOperacion, _FlujoCajaVM.FlujoCaja().ID_TIPO_FLUJO(), ["10001", "10002", "20001"]);
        });
    }
});

function FlujoCajaVM() {
    var self = this;
    self.pageSize = 10;

    self.ACCION = "";
    self.Grilla = ko.observable(new PaginationGridViewModel());
    self.TipoFlujo = [{ "VALOR_ENUMERADO": "1", "TEXTO_ENUMERADO": "ENTRADA" }, { "VALOR_ENUMERADO": "2", "TEXTO_ENUMERADO": "SALIDA" }]//ko.observableArray([]);
    self.TipoOperacion = ko.observableArray([]);

    self.TipoOperacionFiltro = ko.observableArray([]);

    self.FlujoCaja = ko.observable({});
    self.FlujoCajaTotales = ko.observable({

        VENTAS_CONTADO: ko.observable(0),
        VENTAS_CREDITO: ko.observable(0),
        VENTAS_TOTAL: ko.observable(0),
        VENTAS_CONTADO_EFECTIVO: ko.observable(0),
        VENTAS_CONTADO_OTROS: ko.observable(0),
        TOTAL_VENTA_CONTADO: ko.observable(0),

        AMORTIZACION_CONTADO_EFECTIVO: ko.observable(0),
        AMORTIZACION_CONTADO_OTROS: ko.observable(0),
        TOTAL_AMORTIZACION: ko.observable(0),
        TOTAL_SALIDA: ko.observable(0),
        TOTAL: ko.observable(0),
        TOTAL_CONTADO: ko.observable(0),
        TOTAL_EFECTIVO: ko.observable(0)
    });
    self.FlujoCajaSelected = ko.observable({});
    self.FlujoCajaDefault = function () {
        self.FlujoCaja({
            ID_TIPO_FLUJO: ko.observable(""),
            ID_FLUJO_CAJA: ko.observable(""),
            ID_SUCURSAL: ko.observable(CONF.PARAMETROS.USUARIO_SUCURSAL_SELECTED.ID_SUCURSAL),
            ID_TIPO_OPERACION: ko.observable(""),
            FECHA_CAJA: ko.observable(""),
            DESCRIPCION: ko.observable(""),
            MONTO_ENTRADA: ko.observable(0),
            MONTO_SALIDA: ko.observable(0)
        });
    };

    //LISTAR
    self.Grilla().PaginationListar = function () {

        self.Grilla().Data([]);
        AjaxRequest({
            url: '/Caja/Flujo/ListarPaginado',
            progress: true,
            data: {
                Data: {
                    ID_SUCURSAL: CONF.PARAMETROS.USUARIO_SUCURSAL_SELECTED.ID_SUCURSAL,
                    DESCRIPCION: $("#txtDescripcionFiltro").val() == '' ? null : $("#txtDescripcionFiltro").val(),
                    ID_TIPO_FLUJO: $("#ddlTipoFlujoFiltro").val() == '' ? null : $("#ddlTipoFlujoFiltro").val(),
                    ID_TIPO_OPERACION: $("#ddlTipoOperacionFiltro").val() == '' ? null : $("#ddlTipoOperacionFiltro").val(),
                    FECHA_CAJA: $("#txtFechaCajaFiltro").val() == '' ? null : $("#txtFechaCajaFiltro").val()
                },
                pageNumber: self.Grilla().pageNumber(),
                pageSize: self.pageSize
            },
            success: function (response) {

                self.Grilla().TotalPages(response.TotalPages);
                self.Grilla().TotalRows(response.TotalRows);
                self.Grilla().Data(response.Data);

            }
        });

    };
    //TIPO OPERACION LISTAR
    self.TipoOperacionListar = function (lista, idTipoFlujo, filtro) {

        lista([]);
        AjaxRequest({
            url: '/Caja/TipoOperacion/Listar',
            data: { ID_TIPO_FLUJO: idTipoFlujo },
            success: function (response) {
                if (filtro) {
                    var listaFiltrado = ko.utils.arrayFilter(response, function (item) {
                        var noPermitido = ko.utils.arrayFirst(filtro, function (filter) {
                            return item.ID_TIPO_OPERACION == filter;
                        });
                        return noPermitido == null;
                    });
                    lista(listaFiltrado);
                } else {
                    lista(response);
                }


            }
        });

    };

    //TOTALES
    self.DarTotales = function () {


        AjaxRequest({
            url: '/Caja/Flujo/DarFlujoDiarioTotal',
            data: {
                ID_SUCURSAL: CONF.PARAMETROS.USUARIO_SUCURSAL_SELECTED.ID_SUCURSAL,
                FECHA_CAJA: $("#txtFechaCajaFiltro").val()
            },
            success: function (response) {
                //self.FlujoCajaTotales().TOTAL("Total: S/ " + formatoMilesDecimal(response.TOTAL));
                //self.FlujoCajaTotales().TOTAL_ENTRADA("ING: S/ " + formatoMilesDecimal(response.TOTAL_ENTRADA));
                //self.FlujoCajaTotales().TOTAL_ENTRADA_EFECTIVO("EFECTIVO: S/ " + formatoMilesDecimal(response.TOTAL_ENTRADA_EFECTIVO));
                //self.FlujoCajaTotales().TOTAL_AMORTIZACION("ING: S/ " + formatoMilesDecimal(response.TOTAL_ENTRADA));
                //self.FlujoCajaTotales().TOTAL_AMORTIZACION_EFECTIVO("EFECTIVO: S/ " + formatoMilesDecimal(response.TOTAL_ENTRADA_EFECTIVO));
                //self.FlujoCajaTotales().TOTAL_SALIDA("SAL: S/ " + formatoMilesDecimal(response.TOTAL_SALIDA));

                self.FlujoCajaTotales().VENTAS_CONTADO(formatoMilesDecimal(response.VENTAS_CONTADO));
                self.FlujoCajaTotales().VENTAS_CREDITO(formatoMilesDecimal(response.VENTAS_CREDITO));
                self.FlujoCajaTotales().VENTAS_TOTAL(formatoMilesDecimal(response.VENTAS_TOTAL));
                self.FlujoCajaTotales().VENTAS_CONTADO_EFECTIVO(formatoMilesDecimal(response.VENTAS_CONTADO_EFECTIVO));
                self.FlujoCajaTotales().VENTAS_CONTADO_OTROS(formatoMilesDecimal(response.VENTAS_CONTADO_OTROS));
                self.FlujoCajaTotales().TOTAL_VENTA_CONTADO(formatoMilesDecimal(response.TOTAL_VENTA_CONTADO));
                self.FlujoCajaTotales().AMORTIZACION_CONTADO_EFECTIVO(formatoMilesDecimal(response.AMORTIZACION_CONTADO_EFECTIVO));

                self.FlujoCajaTotales().AMORTIZACION_CONTADO_OTROS(formatoMilesDecimal(response.AMORTIZACION_CONTADO_OTROS));
                self.FlujoCajaTotales().TOTAL_AMORTIZACION(formatoMilesDecimal(response.TOTAL_AMORTIZACION));
                self.FlujoCajaTotales().TOTAL_SALIDA(formatoMilesDecimal(response.TOTAL_SALIDA));
                self.FlujoCajaTotales().TOTAL(formatoMilesDecimal(response.TOTAL));
                self.FlujoCajaTotales().TOTAL_CONTADO(formatoMilesDecimal(response.TOTAL_CONTADO));
                self.FlujoCajaTotales().TOTAL_EFECTIVO(formatoMilesDecimal(response.TOTAL_EFECTIVO));
            }
        });

    };

    //ACCIONES
    self.Buscar = function () {
        self.Grilla().pageNumber(1);
        self.Grilla().PaginationListar();
        self.DarTotales();
    }
    self.Nuevo = function () {
        self.ACCION = "N";
        self.FlujoCajaDefault();
        $("#divFlujoCajaModal").ModalPopUp("show");
    }
    self.Editar = function (item) {
        self.ACCION = "E";
        _FlujoCajaVM.TipoOperacionListar(_FlujoCajaVM.TipoOperacion, item.ID_TIPO_FLUJO, ["10001", "10002", "20001"]);
        $("#divFlujoCajaModal").ModalPopUp("show");
        self.FlujoCajaSelected(ko.mapping.fromJS(item));

    }
    self.Eliminar = function (item) {
        MessageConfirm({
            message: "Está seguro de elininar el registro?",
            fnOk: function () {

                var request = item;

                AjaxRequest({
                    url: "/Caja/Flujo/Delete",
                    data: request,
                    success: function (response) {

                        MessageAlert({
                            message: "Se ha eliminado con éxito.",
                            fnOk: function () {
                                self.Grilla().PaginationListar();
                            }
                        });

                    }
                });


            }
        });

    }
    self.Guardar = function () {


        if ($("#frmFlujoCaja").valid()) {

            MessageConfirm({
                message: "Está seguro de guardar el registro?",
                fnOk: function () {

                    var request = ko.mapping.toJS(self.FlujoCaja);
                    request.FECHA_CAJA = $("#txtFechaCaja").val();

                    var url = "/Caja/Flujo/Insert";
                    if (request.ID_FLUJO_CAJA != "")
                        url = "/Caja/Flujo/Update";

                    AjaxRequest({
                        url: url,
                        data: request,
                        success: function (response) {

                            MessageAlert({
                                message: "Se ha registrado con éxito.",
                                fnOk: function () {
                                    $("#divFlujoCajaModal").ModalPopUp("hide");
                                    self.Grilla().PaginationListar();
                                    self.DarTotales();
                                }
                            });

                        }
                    });
                }
            });

        }
    }
    self.Excel = function () {

        var parameters = {
            ID_SUCURSAL: CONF.PARAMETROS.USUARIO_SUCURSAL_SELECTED.ID_SUCURSAL,
            DESCRIPCION: $("#txtDescripcionFiltro").val() == '' ? null : $("#txtDescripcionFiltro").val(),
            ID_TIPO_FLUJO: $("#ddlTipoFlujoFiltro").val() == '' ? null : $("#ddlTipoFlujoFiltro").val(),
            ID_TIPO_OPERACION: $("#ddlTipoOperacionFiltro").val() == '' ? null : $("#ddlTipoOperacionFiltro").val(),
            FECHA_CAJA: $("#txtFechaCajaFiltro").val() == '' ? null : $("#txtFechaCajaFiltro").val()
        };
        DownloadFileManagerByUrl("/Caja/Flujo/Excel", parameters);
    };
}

