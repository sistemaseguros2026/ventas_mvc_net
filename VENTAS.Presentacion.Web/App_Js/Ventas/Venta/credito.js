var _CreditoVM = new CreditoVM();
_CreditoVM.VentaDefault();

$(document).ready(function () {

    ko.applyBindings(_CreditoVM, document.getElementById("divCredito"));

    _CreditoVM.Buscar();
    _CreditoVM.ComprobantesListar();
    _CreditoVM.TipoFormaPagoListar();
    _CreditoVM.BancosListar();

    $(".date").datetimepicker({
        format: 'DD/MM/YYYY',
        locale: 'es'

    });

    $("#txtNroPedidoFiltro,#txtNroSerieFiltro,#txtNroComprobanteFiltro").on("keypress", function (e) {

        var key = event.keyCode || event.which;
        if (key == 13) {
            _CreditoVM.Buscar();
        }
    });


    $("#ddlTipoComprobanteFiltro").on("change", function (e) {
        _CreditoVM.Buscar();
    });

});
//Pagar Credito
$("#divPagarVenta").ModalPopUp({
    title: "Pagar Credito",
    fnOk: _CreditoVM.PagarAceptar,
    fnReady: function () {
        if (_CreditoVM.TipoRegistro == "insert") {
            $("#txtFechaPago").val(moment().format('DD/MM/YYYY'));
        }

        $("#txtImporteRecibido").ImporteRecibidoEvents();
        $("#frmPagarVenta").validate({
            rules: {
                ddlFormaPago: { required: true },
                txtNroRecibo: { required: true },
                txtImporteRecibido: { required: true }
            }
        }).resetForm();
    }
});

//Listar Pagos
$("#divListarPagos").ModalPopUp({
    title: "Pagos de Venta a Credito",
    buttons: function () {
        return '<button name="btnOkPopUp" type="button" class="btn btn-success btn-sm" data-bind="click:_CreditoVM.PagosCerrar"><i class="fa fa-save"></i>&ensp;Salir</button>';


    }
    //fnOk: _CreditoVM.PagarAceptar,
    //fnReady: function () { $("#txtImporteRecibido").ImporteRecibidoEvents(); }
});

function CreditoVM() {
    var self = this;

    self.TipoRegistro = "I";
    self.Grilla = ko.observable(new PaginationGridViewModel());
    self.GrillaPagos = ko.observableArray([]);
    self.Comprobantes = ko.observableArray([]);
    self.TipoFormaPago = ko.observableArray([]);
    self.Bancos = ko.observableArray([]);

    self.TotalVenta = ko.observable(0.0);
    self.TotalPagado = ko.observable(0.0);
    self.TotalPagar = ko.observable(0.0);
    self.ImporteRecibido = ko.observable(0.0);
    self.Devolucion = ko.observable(0.0);


    self.Venta = ko.observable({});
    //self.FormaPago = ko.observable({});
    self.VentaDefault = function () {


        self.Venta({
            ID_VENTA: ko.observable(""),
            ID_SUCURSAL: ko.observable(CONF.PARAMETROS.USUARIO_SUCURSAL_SELECTED.ID_SUCURSAL),
            ID_TIPO_COMPROBANTE_VENTA: ko.observable(),
            ID_TIPO_COMPROBANTE_VENTA_NOMBRE: ko.observable(),
            SERIE_COMPROBANTE: ko.observable(""),
            NUMERO_COMPROBANTE: ko.observable(""),
            IMPUESTO: ko.observable(),
            TOTAL_VENTA: ko.observable(),
            TOTAL_PAGADO: ko.observable(),
            TOTAL_ANTERIOR: ko.observable(),
            DEVOLUCION: ko.observable(),
            DESCUENTO: ko.observable(),
            ID_TIPO_FORMA_PAGO: ko.observable("1"),
            NRO_RECIBO: ko.observable(""),
            NRO_PAGO: ko.observable(""),
            ID_FLUJO_CAJA: ko.observable(""),
            ID_BANCO: ko.observable(null)
        });

        //self.FormaPago({
        //    ID_VENTA: ko.observable(""),
        //    ID_TIPO_FORMA_PAGO: ko.observable(""),
        //    ID_TIPO_TARJETA_PAGO: ko.observable(""),
        //    NRO_TARJETA: ko.observable(""),
        //    FECHA: ko.observable(""),
        //    MONTO: ko.observable(),
        //    NRO_RECIBO: ko.observable(""),
        //    ID_FLUJO_CAJA: ko.observable("")

        //});
    };

    //LISTAR
    /***************************************************/
    self.Grilla().PaginationListar = function () {

        self.Grilla().Data([]);
        AjaxRequest({
            url: '/Ventas/Credito/ListarPaginado',
            progress: true,
            data: {
                Data: {
                    ID_SUCURSAL: CONF.PARAMETROS.USUARIO_SUCURSAL_SELECTED.ID_SUCURSAL,
                    ID_TIPO_VENTA: null,
                    ID_TIPO_COMPROBANTE_VENTA: $("#ddlTipoComprobanteFiltro").val() == "" ? null : $("#ddlTipoComprobanteFiltro").val(),
                    NUMERO_PEDIDO: $("#txtNroPedidoFiltro").val() == "" ? null : $("#txtNroPedidoFiltro").val(),
                    SERIE_COMPROBANTE: $("#txtNroSerieFiltro").val().trim() == "" ? null : $("#txtNroSerieFiltro").val().trim(),
                    NUMERO_COMPROBANTE: $("#txtNroComprobanteFiltro").val().trim() == "" ? null : $("#txtNroComprobanteFiltro").val().trim(),
                    FECHA_VENTA: $("#txtFechaVentaFiltro").val().trim() == "" ? null : $("#txtFechaVentaFiltro").val().trim(),
                    ESTADO_PAGO: $("#chkTodos").prop("checked") ? null : "2"
                },
                pageNumber: self.Grilla().pageNumber(),
                pageSize: self.Grilla().pageSize
            },
            success: function (response) {

                self.Grilla().TotalPages(response.TotalPages);
                self.Grilla().TotalRows(response.TotalRows);
                self.Grilla().Data(response.Data);

            }
        });

    };

    //COMPROBANTES LISTAR
    self.ComprobantesListar = function () {

        self.Comprobantes([]);
        AjaxRequest({
            url: '/Mantenimiento/Enumerado/Listar',
            data: { CODIGO_ENUMERADO: "ID_TIPO_COMPROBANTE_VENTA" },

            success: function (response) {
                $.each(response, function (i, v) {
                    self.Comprobantes.push(v);
                });

            }
        });

    };
    //TIPO FORMA DE PAGO
    self.TipoFormaPagoListar = function () {

        self.TipoFormaPago([]);
        AjaxRequest({
            url: '/Mantenimiento/Enumerado/Listar',
            data: { CODIGO_ENUMERADO: "ID_TIPO_FORMA_PAGO" },

            success: function (response) {
                $.each(response, function (i, v) {
                    self.TipoFormaPago.push(v);
                });

            }
        });

    };
    //BANCOS
    self.BancosListar = function () {

        self.Bancos([]);
        self.Bancos.push({
            VALOR_ENUMERADO: null
          , TEXTO_ENUMERADO: "--seleccione--"
        });
        AjaxRequest({
            url: '/Mantenimiento/Enumerado/BancosListar',
            success: function (response) {
                $.each(response, function (i, v) {
                    self.Bancos.push({
                        VALOR_ENUMERADO: v.ID_BANCO
                        , TEXTO_ENUMERADO: v.SIGLAS + " - " + v.NOMBRE
                    });
                });

            }
        });

    };
    /*********************EVENTOS BOTONES******************************/

    self.Buscar = function () {
        self.Grilla().pageNumber(1);
        self.Grilla().PaginationListar();

    }
    self.BuscarTodos = function () {

        $("#ddlTipoComprobanteFiltro").val("");
        $("#txtNroPedidoFiltro").val("");
        $("#txtNroSerieFiltro").val("");
        $("#txtNroComprobanteFiltro").val("");
        $("#txtFechaVentaFiltro").val("");
        $("#txtFechaVentaFiltro").val("");

        self.Grilla().pageNumber(1);
        self.Grilla().PaginationListar();

        return true;
    }
    self.VerPagos = function (item) {

        self.LimpiarDatos();
        self.Venta().ID_VENTA(item.ID_VENTA);
        self.Venta().ID_SUCURSAL(item.ID_SUCURSAL);

        self.Venta().ID_TIPO_COMPROBANTE_VENTA_NOMBRE(item.ID_TIPO_COMPROBANTE_NOMBRE);
        self.Venta().SERIE_COMPROBANTE(item.SERIE_COMPROBANTE);
        self.Venta().NUMERO_COMPROBANTE(item.NUMERO_COMPROBANTE);
        self.TotalVenta(item.TOTAL_VENTA);
        self.TotalPagado(item.TOTAL_PAGADO);
        self.TotalPagar(item.TOTAL_VENTA - item.TOTAL_PAGADO);

        self.ListarPagos(item.ID_VENTA);
    }
    self.ListarPagos = function (ID_VENTA) {
        self.GrillaPagos([]);
        AjaxRequest({
            url: '/Ventas/Credito/ListarPagos',
            data: { ID_VENTA: ID_VENTA },
            success: function (response) {

                self.GrillaPagos(response);
                $("#divListarPagos").ModalPopUp("show");
            }
        });
    }
    self.PagoEditar = function (item) {

        self.TipoRegistro = "update";
        $("#txtFechaPago").val(item.FECHA);
        self.Venta().NRO_RECIBO(item.NRO_RECIBO);
        self.Venta().NRO_PAGO(item.NRO_PAGO);
        self.Venta().ID_FLUJO_CAJA(item.ID_FLUJO_CAJA);
        self.Venta().TOTAL_ANTERIOR(item.MONTO);
        self.Venta().ID_TIPO_FORMA_PAGO(item.ID_TIPO_FORMA_PAGO);
        self.Venta().ID_BANCO(item.ID_BANCO);

        self.ImporteRecibido(item.MONTO);
        self.TotalPagar(parseFloat(self.TotalVenta()) - parseFloat(self.TotalPagado()) + parseFloat(item.MONTO));
        $("#divPagarVenta").ModalPopUp("show");
    }
    self.PagoEliminar = function (item) {

        //self.Venta().NRO_PAGO(item.NRO_PAGO);
        //self.Venta().ID_FLUJO_CAJA(item.ID_FLUJO_CAJA);
        //self.Venta().TOTAL_ANTERIOR(item.MONTO);

        MessageConfirm({
            message: "Está seguro de eliminar el registro?",
            fnOk: function () {

                //Venta
                var venta = ko.mapping.toJS(self.Venta());
                venta.TOTAL_VENTA = self.TotalVenta();
                venta.TOTAL_PAGADO = parseFloat(self.TotalPagado()) - parseFloat(item.MONTO);
                //venta.DEVOLUCION = self.Devolucion();

                //Forma de Pago
                var formaPago = [];
                //Efectivo
                var pago = {
                    NRO_PAGO: item.NRO_PAGO,
                    FECHA: item.FECHA,
                    ULTIMO_PAGO: item.ULTIMO_PAGO,
                    ID_FLUJO_CAJA: item.ID_FLUJO_CAJA
                }
                formaPago.push(pago);


                venta.FormasPago = formaPago;


                AjaxRequest({
                    url: "/Ventas/Credito/EliminarPago",
                    data: venta,
                    progress: true,
                    success: function (response) {
                        self.ListarPagos(venta.ID_VENTA);
                        self.TotalPagado(parseFloat(self.TotalPagado()) - parseFloat(item.MONTO));
                        $("#divPagarVenta").ModalPopUp("hide");

                    }
                });


            }
        });

    }
    self.PagoActualizar = function () {

        var ImporteRecibido = parseFloat(self.ImporteRecibido());
        var TotalPagar = parseFloat(self.TotalPagar());

        var validar = true;
        validar = $("#frmPagarVenta").valid();

        if (ImporteRecibido <= 0) {
            $("#txtImporteRecibido-error").text("Debe ingresar un importe mayor a 0.").show();
            return false;
        }
        if (ImporteRecibido > 0 && validar) {
            MessageConfirm({
                message: "Está seguro de realizar el registro?",
                fnOk: function () {

                    //Venta
                    var venta = ko.mapping.toJS(self.Venta());
                    venta.FECHA_PAGO = $("#txtFechaPago").val();
                    venta.TOTAL_VENTA = parseFloat(self.TotalPagar().toFixed(2));
                    venta.TOTAL_PAGADO = parseFloat(self.ImporteRecibido()) > parseFloat(self.TotalPagar()) ? parseFloat(self.TotalPagar()) : parseFloat(self.ImporteRecibido());
                    venta.DEVOLUCION = 0;//parseFloat(self.Devolucion());

                    //Forma de Pago
                    var formaPago = [];
                    //Efectivo
                    var pago = {
                        ID_TIPO_FORMA_PAGO: venta.ID_TIPO_FORMA_PAGO,//CONF.CONSTANTE.ID_TIPO_FORMA_PAGO.EFECTIVO,
                        ID_TIPO_TARJETA_PAGO: null,
                        NRO_TARJETA: null,
                        NRO_PAGO: venta.NRO_PAGO,
                        FECHA: $("#txtFechaPago").val(),
                        NRO_RECIBO: venta.NRO_RECIBO,
                        MONTO: parseFloat(self.ImporteRecibido()) > parseFloat(self.TotalPagar()) ? parseFloat(self.TotalPagar()) : parseFloat(self.ImporteRecibido()),
                        ID_FLUJO_CAJA: venta.ID_FLUJO_CAJA,
                        ID_BANCO: venta.ID_TIPO_FORMA_PAGO != CONF.CONSTANTE.ID_TIPO_FORMA_PAGO.EFECTIVO ? venta.ID_BANCO : null
                    }
                    formaPago.push(pago);


                    venta.FormasPago = formaPago;


                    AjaxRequest({
                        url: "/Ventas/Credito/ActualizarPago",
                        data: venta,
                        progress: true,
                        success: function (response) {
                            self.ListarPagos(venta.ID_VENTA);
                            $("#divPagarVenta").ModalPopUp("hide");

                        }
                    });


                }
            });
        }
    }
    self.PagosCerrar = function () {
        $("#divListarPagos").ModalPopUp("hide");
        self.Grilla().PaginationListar();
    }
    //===================PAGAR======================//

    self.Pagar = function (item) {

        self.TipoRegistro = "insert";
        self.LimpiarDatos();

        self.Venta().ID_VENTA(item.ID_VENTA);
        self.Venta().ID_SUCURSAL(item.ID_SUCURSAL);

        self.Venta().ID_TIPO_COMPROBANTE_VENTA_NOMBRE(item.ID_TIPO_COMPROBANTE_NOMBRE);
        self.Venta().SERIE_COMPROBANTE(item.SERIE_COMPROBANTE);
        self.Venta().NUMERO_COMPROBANTE(item.NUMERO_COMPROBANTE);
        //self.Venta().TOTAL_VENTA(item.TOTAL_VENTA);
        //self.Venta().TOTAL_PAGADO(item.TOTAL_PAGADO);
        self.TotalVenta(item.TOTAL_VENTA);
        self.TotalPagado(item.TOTAL_PAGADO);
        self.TotalPagar((item.TOTAL_VENTA - item.TOTAL_PAGADO).toFixed(2));
        $("#divPagarVenta").ModalPopUp("show");

    }

    self.PagarAceptar = function () {
        if (self.TipoRegistro == "insert") {
            self.PagoInsertar();
        } else if (self.TipoRegistro == "update") {
            self.PagoActualizar();
        }

    }
    self.PagoInsertar = function () {
        var ImporteRecibido = parseFloat(self.ImporteRecibido());
        var TotalPagar = parseFloat(self.TotalPagar());

        var validar = true;
        validar = $("#frmPagarVenta").valid();

        if (ImporteRecibido <= 0) {
            $("#txtImporteRecibido-error").text("Debe ingresar un importe mayor a 0.").show();
            return false;
        }
        if (ImporteRecibido > 0 && validar) {
            MessageConfirm({
                message: "Está seguro de realizar el registro?",
                fnOk: function () {

                    //Venta
                    var venta = ko.mapping.toJS(self.Venta());
                    venta.FECHA_PAGO = $("#txtFechaPago").val();
                    venta.TOTAL_VENTA = parseFloat(self.TotalPagar());
                    venta.TOTAL_PAGADO = parseFloat(self.ImporteRecibido()) > parseFloat(self.TotalPagar()) ? parseFloat(self.TotalPagar()) : parseFloat(self.ImporteRecibido());//parseFloat(self.ImporteRecibido());
                    venta.DEVOLUCION = 0;//parseFloat(self.Devolucion());

                    //Forma de Pago
                    var formaPago = [];
                    //Efectivo
                    var pago = {
                        ID_TIPO_FORMA_PAGO: venta.ID_TIPO_FORMA_PAGO,//CONF.CONSTANTE.ID_TIPO_FORMA_PAGO.EFECTIVO,
                        ID_TIPO_TARJETA_PAGO: null,
                        NRO_TARJETA: null,
                        NRO_PAGO: null,
                        FECHA: $("#txtFechaPago").val(),
                        NRO_RECIBO: venta.NRO_RECIBO,
                        MONTO: parseFloat(self.ImporteRecibido()) > parseFloat(self.TotalPagar()) ? parseFloat(self.TotalPagar()) : parseFloat(self.ImporteRecibido()),
                        ID_BANCO: venta.ID_TIPO_FORMA_PAGO != CONF.CONSTANTE.ID_TIPO_FORMA_PAGO.EFECTIVO ? venta.ID_BANCO : null
                    }
                    formaPago.push(pago);


                    venta.FormasPago = formaPago;


                    AjaxRequest({
                        url: "/Ventas/Credito/Pagar",
                        data: venta,
                        progress: true,
                        success: function (response) {
                            self.Grilla().PaginationListar();
                            $("#divPagarVenta").ModalPopUp("hide");

                        }
                    });


                }
            });
        }

    }
    self.LimpiarDatos = function () {

        self.TotalVenta(0.0);
        self.TotalPagar(0.0);
        self.ImporteRecibido(0.0);
        self.Devolucion(0.0);

        self.VentaDefault();

    }

    self.ImprimirItem = function (item) {
        if (item.ID_VENTA != null) {

            var parameters = { ID_VENTA: item.ID_VENTA };
            var url = '';

            var tipoComprobante = item.ID_TIPO_COMPROBANTE_VENTA;

            if ((tipoComprobante == CONF.CONSTANTE.ID_TIPO_COMPROBANTE_VENTA.BOLETA_ELECTRONICA.VALUE ||
                tipoComprobante == CONF.CONSTANTE.ID_TIPO_COMPROBANTE_VENTA.FACTURA_ELECTRONICA.VALUE)) {
                url = "/Ventas/Venta/VentaElectronicaImprimir";
            }

            if ((tipoComprobante == CONF.CONSTANTE.ID_TIPO_COMPROBANTE_VENTA.BOLETA.VALUE ||
                tipoComprobante == CONF.CONSTANTE.ID_TIPO_COMPROBANTE_VENTA.FACTURA.VALUE)) {
                url = "/Ventas/Venta/VentaManualImprimir";
            }


            PrintComprobantes(url, parameters);

        } else {
            var parameters = { ID_PEDIDO: item.ID_PEDIDO };
            PrintComprobantes("PedidoImprimir", parameters);
        }
    }

    self.Excel = function () {

        var parameters = {
            ID_SUCURSAL: CONF.PARAMETROS.USUARIO_SUCURSAL_SELECTED.ID_SUCURSAL,
            ID_TIPO_VENTA: null,
            ID_TIPO_COMPROBANTE_VENTA: $("#ddlTipoComprobanteFiltro").val() == "" ? null : $("#ddlTipoComprobanteFiltro").val(),
            NUMERO_PEDIDO: $("#txtNroPedidoFiltro").val() == "" ? null : $("#txtNroPedidoFiltro").val(),
            SERIE_COMPROBANTE: $("#txtNroSerieFiltro").val().trim() == "" ? null : $("#txtNroSerieFiltro").val().trim(),
            NUMERO_COMPROBANTE: $("#txtNroComprobanteFiltro").val().trim() == "" ? null : $("#txtNroComprobanteFiltro").val().trim(),
            FECHA_VENTA: $("#txtFechaVentaFiltro").val().trim() == "" ? null : $("#txtFechaVentaFiltro").val().trim()
        };
        DownloadFileManagerByUrl("/Ventas/Credito/Excel", parameters);
    };
    //****************************************************************************//


}

$.fn.ImporteRecibidoEvents = function () {

    $(this).on("paste", function (e) {
        var value = "";
        if (e.originalEvent.clipboardData != undefined) {
            value = e.originalEvent.clipboardData.getData('text');
        } else {
            value = window.clipboardData.getData("Text");
        }

        return /^[0-9.]*$/g.test(value);
    });

    var keydownEnable;
    $(this).on("keydown", function (e) {
        keydownEnable = false;
        var key = e.keyCode || e.charCode || e.which;
        if (((key === 8)//Backspace
            || (key === 9)//Tab
            || (key === 13)//Enter
            || (key === 35) || (key === 36)//End/Home
            || (key === 37) || (key === 39)//Arrow Left/	Arrow Up
            || (key === 46)//Delete
        )) {//backspace,tab,fin,ini,izq,der,sup
            keydownEnable = true;
        }

    });

    $(this).on("keypress", function (e) {

        if (keydownEnable)
            return true;

        var key = e.keyCode || e.which;

        var tecla = String.fromCharCode(key).toLowerCase();
        var value = e.target.value + "" + tecla;

        var puntos = value.split('.');
        if (puntos.length > 2) {
            return false;
        }

        return /^[0-9.]*$/g.test(value);
    });

    $(this).on("keyup", function (e) {

        if (e.currentTarget.value != '') {
            var importeRecibido = parseFloat(e.currentTarget.value);
            var totalPagar = parseFloat(_CreditoVM.TotalPagar());
            if (importeRecibido > totalPagar) {
                _CreditoVM.Devolucion(importeRecibido - totalPagar);
            } else {
                _CreditoVM.Devolucion(0.0);
            }

        }

    });

    $(this).on("blur", function (e) {

        if (e.currentTarget.value == '') {
            _CreditoVM.Devolucion(0.0);
        }

    });

};