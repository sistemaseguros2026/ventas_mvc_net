(function () {
    fnLoadPartialView();
})();
var _notaCreditoVM = new notaCreditoVM();

$(document).ready(function () {

    ko.applyBindings(_notaCreditoVM, document.getElementById("divNotaCredito"));
    _notaCreditoVM.Buscar();
    _notaCreditoVM.MotivoSustentoListar();

});

function notaCreditoVM() {
    var self = this;
    self.pageSize = 10;


    self.MODO_EDICION = ko.observable(false);
    self.Grilla = ko.observable(new PaginationGridViewModel());
    self.NotaCredito = ko.observable({});
    self.NotaCreditoTemp = {};
    self.NotaCreditoDefault = function () {
        self.MODO_EDICION(false);
        self.NotaCredito(ko.mapping.fromJS({
            ID_NOTA_CREDITO: null,
            ID_SUCURSAL: CONF.PARAMETROS.USUARIO_SUCURSAL_SELECTED.ID_SUCURSAL,
            ID_TIPO_OPERACION_NOTA: CONF.CONSTANTE.ID_TIPO_OPERACION_NOTA.VENTA_INTERNA,
            SERIE_COMPROBANTE: "",
            NUMERO_COMPROBANTE: "",
            FECHA_EMISION: null,
            HORA_EMISION: null,
            ID_TIPO_MOTIVO_SUSTENTO: null,
            MOTIVO_SUSTENTO: null,
            IMPUESTO: null,
            DESCUENTO: null,
            SUB_TOTAL: null,
            TOTAL_VENTA: null,
            ID_VENTA: null,
            ID_PEDIDO: "",
            ID_TIPO_COMPROBANTE_VENTA: "",
            SERIE_COMPROBANTE_VENTA: "",
            NUMERO_COMPROBANTE_VENTA: "",
            FECHA_VENTA: "",
            ID_CLIENTE: "",
            CLIENTE_NOMBRE: "",
            VALIDA_NUMERO_VENTA: false,
            ID_TIPO_VENTA: "",
            TOTAL_VENTA_ACTUAL: 0,
            RUC_SUCURSAL: CONF.PARAMETROS.USUARIO_SUCURSAL_SELECTED.RUC,
            TIPO_MONEDA: ko.observable("PEN"),
            PORCENTAJE_IGV: (CONF.PARAMETROS.USUARIO_SUCURSAL_SELECTED.IMPUESTO > 0 ? (CONF.PARAMETROS.USUARIO_SUCURSAL_SELECTED.IMPUESTO / 100) : 0),
            TIPO_DOCUMENTO_CLIENTE: "",
            NUMERO_DOCUMENTO_CLIENTE: "",
            CLIENTE_NOMBRE_SIMPLE: ""
        }));
    };

    //VENTA
    self.SubTotalVenta = ko.observable(0.0);
    self.ImpuestoVenta = ko.observable(0.0);
    self.TotalVenta = ko.observable(0.0);

    //VENTA - NOTA CREDITO
    self.SubTotal = ko.observable(0.0);
    self.Impuesto = ko.observable(0.0);
    self.Descuento = ko.observable(0.0);
    self.TotalPagar = ko.observable(0.0);
    self.ImporteRecibido = ko.observable(0.0);
    self.Devolucion = ko.observable(0.0);

    //ARRAYS Y MAESTROS
    self.MotivoSustento = ko.observableArray([]);
    //self.NotaCreditoDetalle = ko.observableArray([]);
    self.PedidoDetalle = ko.observableArray([]);

    //LISTAR
    self.Grilla().PaginationListar = function () {

        self.Grilla().Data([]);
        AjaxRequest({
            url: '/Ventas/NotaCredito/ListarPaginado',
            progress: true,
            data: {
                Data: {
                    ID_SUCURSAL: CONF.PARAMETROS.USUARIO_SUCURSAL_SELECTED.ID_SUCURSAL,
                    NUMERO_COMPROBANTE: $("#txtFiltro").val() == "" ? null : $("#txtFiltro").val(),
                    FECHA_EMISION: ($("#txtFechaFiltro").val() == undefined || $("#txtFechaFiltro").val() == "") ? null : $("#txtFechaFiltro").val().trim()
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
    self.MotivoSustentoListar = function () {
        self.MotivoSustento([]);
        AjaxRequest({
            url: '/Mantenimiento/Enumerado/Listar',
            data: { CODIGO_ENUMERADO: "ID_TIPO_MOTIVO_SUSTENTO" },

            success: function (response) {
                self.MotivoSustento(response);

            }
        });
    };

    //ACCIONES
    self.LimpiarDatos = function () {

        self.SubTotal(0.0);
        self.Impuesto(0.0);
        self.Descuento(0.0);
        self.TotalPagar(0.0);
        self.ImporteRecibido(0.0);
        self.Devolucion(0.0);

        self.NotaCreditoDefault();
        self.PedidoDetalle([]);

    }
    self.Cancelar = function () {

        self.Grilla().PaginationListar();
        $("#divBandeja").show();
        $("div.page-header").show();
        $("#divMantenimiento").hide();


    }
    self.Buscar = function () {
        self.Grilla().PaginationListar();

    }
    self.Nuevo = function () {

        self.MODO_EDICION(true);
        self.LimpiarDatos();
        $("#divBandeja").hide();
        $("div.page-header").hide();
        $("#divMantenimiento").show();


    }
    self.EliminarNotaCredito = function (item) {


        MessageConfirm({
            message: "Está seguro de eliminar el registro?",
            fnOk: function () {

                var request = item;

                AjaxRequest({
                    url: "/Almacen/NotaCredito/Delete",
                    data: request,
                    success: function (response) {


                        if (response.StateResult != undefined && !response.StateResult) {
                            if (response.Messages.length > 0) {
                                response.Messages.forEach(function (msg) {
                                    MessageAlertNew({
                                        type: "error",
                                        message: msg

                                    });
                                });
                            }
                        } else {
                            MessageAlertNew({
                                type: "success",
                                message: "Se ha eliminado el registro."

                            });
                            self.Grilla().PaginationListar();
                        }
                    }
                });


            }
        });

    };
    self.Imprimir = function (item) {

        var parameters = { ID_NOTA_CREDITO: item.ID_NOTA_CREDITO };
        PrintComprobantes("/Ventas/NotaCredito/ImprimirComprobante", parameters);
    }
    //Obtener
    self.ObtenerNotaCredito = function (item) {

        self.LimpiarDatos();
        self.GetObtenerNotaCredito(item).then(function () {
            $("#divBandeja").hide();
            $("div.page-header").hide();
            $("#divMantenimiento").show();
        });


    };
    self.GetObtenerNotaCredito = function (ingreso) {
        var dfd = jQuery.Deferred();
        AjaxRequest({
            url: '/Ventas/NotaCredito/Dar',
            progress: true,
            data: {
                ID_TRASLADO: ingreso.ID_TRASLADO
            },
            success: function (response) {

                ko.mapping.fromJS(response, self.NotaCredito());
                self.AgregarArticulosRegistrados(response.Detalle);

                dfd.resolve();

            }
        });
        return dfd.promise();
    }
    self.MotivoSustentoChange = function (item) {
        self.fnValidaNumeroVenta();
    }

    //Registrar
    self.RegistrarNotaCredito = function () {

        var valid = self.ValidaRegistro();

        if (valid) {

            MessageConfirm({
                message: "Está seguro de generar la nota de crédito?",
                fnOk: function () {
                    

                    //Venta
                    var notaCredito = ko.mapping.toJS(self.NotaCredito());
                    notaCredito.TOTAL_VENTA = self.TotalPagar();
                    //notaCredito.TOTAL_PAGADO = parseFloat(self.ImporteRecibido()) > parseFloat(self.TotalPagar()) ? parseFloat(self.TotalPagar()) : parseFloat(self.ImporteRecibido());
                    notaCredito.DEVOLUCION = 0;
                    notaCredito.DESCUENTO = 0;
                    notaCredito.IMPUESTO = self.Impuesto();


                    // Detalle
                    var pedidoDetalle = ko.mapping.toJS(self.PedidoDetalle());
                    notaCredito.Detalle = pedidoDetalle;
                    AjaxRequest({
                        url: "/Ventas/NotaCredito/Insert",
                        data: notaCredito,
                        progress: true,
                        success: function (response) {

                            if (response.StateResult != undefined && !response.StateResult) {
                                if (response.Messages.length > 0) {
                                    response.Messages.forEach(function (msg) {
                                        MessageAlertNew({
                                            type: "error",
                                            message: msg

                                        });
                                    });
                                }
                            } else {
                                MessageAlertNew({
                                    type: "success",
                                    message: "Se ha registrado con éxito la nota de crédito " + response.SERIE_COMPROBANTE + "-" + response.NUMERO_COMPROBANTE + "."

                                });
                                self.NotaCredito().ID_NOTA_CREDITO(response.ID_NOTA_CREDITO);
                                self.NotaCredito().SERIE_COMPROBANTE(response.SERIE_COMPROBANTE);
                                self.NotaCredito().NUMERO_COMPROBANTE(response.NUMERO_COMPROBANTE);
                                //Imprimir
                                self.Imprimir(ko.mapping.toJS(self.NotaCredito()));

                            }

                        }
                    });


                }
            });

        }
    };
    self.ValidaRegistro = function () {
        $(".error").hide();

        var validForm = $("#frmNotaCreditoGeneral").valid();


        var validDetalle = true;
        if (self.PedidoDetalle().length <= 0) {
            MessageAlert({ message: "Debe haber al menos un articulo." });
            validDetalle = false;
        }

        return validDetalle && validForm;
    }
    //Venta
    self.fnValidaNumeroVenta = function () {
        $("#txtNumeroVenta-error").hide();
        self.NotaCredito().VALIDA_NUMERO_VENTA(false);
        self.NotaCredito().ID_VENTA("");
        self.NotaCredito().ID_PEDIDO("");
        self.NotaCredito().ID_TIPO_COMPROBANTE_VENTA("");
        self.NotaCredito().ID_CLIENTE("");
        self.NotaCredito().CLIENTE_NOMBRE("");
        self.NotaCredito().TOTAL_VENTA_ACTUAL(0);

        self.SubTotal(0.0);
        self.Impuesto(0.0);
        self.Descuento(0.0);
        self.TotalPagar(0.0);
        self.ImporteRecibido(0.0);
        self.Devolucion(0.0);

        self.SubTotalVenta(0.0);
        self.ImpuestoVenta(0.0);
        self.TotalVenta(0.0);

        self.PedidoDetalle([]);

        if (self.NotaCredito().SERIE_COMPROBANTE_VENTA() != "" && self.NotaCredito().NUMERO_COMPROBANTE_VENTA() != "") {
            AjaxRequest({
                url: '/Ventas/NotaCredito/ValidaNumeroVenta',
                data: {
                    ID_SUCURSAL: CONF.PARAMETROS.USUARIO_SUCURSAL_SELECTED.ID_SUCURSAL,
                    //ID_NOTA_CREDITO: self.NotaCredito().ID_NOTA_CREDITO(),
                    SERIE_COMPROBANTE_VENTA: self.NotaCredito().SERIE_COMPROBANTE_VENTA(),
                    NUMERO_COMPROBANTE_VENTA: self.NotaCredito().NUMERO_COMPROBANTE_VENTA()
                },
                success: function (response) {

                    if (response != null && response.ID_VENTA != null) {

                        self.NotaCredito().VALIDA_NUMERO_VENTA(true);
                        self.NotaCredito().ID_VENTA(response.ID_VENTA);
                        self.NotaCredito().ID_PEDIDO(response.ID_PEDIDO);
                        self.NotaCredito().ID_TIPO_COMPROBANTE_VENTA(response.ID_TIPO_COMPROBANTE_VENTA);
                        self.NotaCredito().ID_CLIENTE(response.ID_CLIENTE);
                        self.NotaCredito().CLIENTE_NOMBRE(response.CLIENTE_NOMBRE);
                        self.NotaCredito().FECHA_VENTA(response.FECHA_VENTA);
                        //
                        self.NotaCredito().TOTAL_VENTA_ACTUAL(response.TOTAL_VENTA);
                        self.NotaCredito().ID_TIPO_VENTA(response.ID_TIPO_VENTA);
                        //
                        self.NotaCredito().TIPO_DOCUMENTO_CLIENTE(response.ID_TIPO_DOCUMENTO_CLIENTE);
                        self.NotaCredito().NUMERO_DOCUMENTO_CLIENTE(response.NUMERO_DOCUMENTO_CLIENTE);
                        self.NotaCredito().CLIENTE_NOMBRE_SIMPLE(response.CLIENTE_NOMBRE_SIMPLE);

                        self.SubTotalVenta(response.TOTAL_VENTA - response.IMPUESTO);
                        self.ImpuestoVenta(response.IMPUESTO);
                        self.TotalVenta(response.TOTAL_VENTA);

                        if (self.NotaCredito().ID_TIPO_MOTIVO_SUSTENTO() == CONF.CONSTANTE.ID_TIPO_MOTIVO_SUSTENTO.DESCUENTO_GLOBAL) {
                           
                            self.SetDescuentoGlobal();
                        } else {

                            self.ObtenerPedidoVenta();
                        }


                        if (response.NOTA_CREDITO_ACTUAL != null) {
                            MessageAlertNew({
                                type: "warning",
                                message: "La venta ya fue modificada por una nota de crédito"
                            });
                        }
                    } else {
                        MessageAlertNew({
                            type: "warning",
                            message: "El número de venta no se encuentra disponible"
                        });
                        $("#txtNumeroVenta-error").text("El número de venta no se encuentra disponible");
                        $("#txtNumeroVenta-error").show();
                    }

                }
            });
        }
    }
    self.SetDescuentoGlobal = function () {
        var articulo = {
            ID_PEDIDO_DETALLE:null,
            ID_PEDIDO: null,
            ID_ARTICULO: ko.observable(null),
            NOMBRE: ko.observable("DESCUENTO GLOBAL"),//falta
            CODIGO: ko.observable(""),//falta
            CANTIDAD: ko.observable(1),
            DETALLE: ko.observable(""),
            CANTIDAD_LIMITE: ko.observable(1),//ES LA MISMA CANTIDAD DE LA VENTA
            PRECIO_VENTA: ko.observable(0), //ko.observable(item.PRECIO_VENTA_PUBLICO),//falta
            PRECIO_LIMITE: ko.observable(1),//falta
            DESCUENTO: ko.observable(0),
            IMPUESTO: ko.observable(0),
            TOTAL_PRECIO_VENTA: ko.observable(0),
            CODIGO_UNIDAD_MEDIDA: ko.observable("UN"),
            CODIGO_PRODUCTO_SUNAT: null,
            CODIGO_TRIBUTO_IGV: CONF.CONSTANTE.CODIGO_TRIBUTO_IGV.EXONERADO
        }
        self.PedidoDetalle.push(articulo);

        self.CalculoTotalesArticulo(ko.mapping.fromJS(articulo));

        var tr = $("#tblArticulosAgregados tbody tr:last");
        var txtCantidad = tr.find("input[name='CANTIDAD']");
        txtCantidad.CantidadArticuloEvents();

        var txtPrecioVenta = tr.find("input[name='PRECIO_VENTA']");
        txtPrecioVenta.PrecioArticuloEvents();

        var txtDescuento = tr.find("input[name='DESCUENTO']");
        txtDescuento.DescuentoArticuloEvents();

        var txtDetalle = tr.find("input[name='DETALLE']");
        txtDetalle.Alfanumerico();

    }
    self.ObtenerPedidoVenta = function () {
        AjaxRequest({
            url: '/Ventas/NotaCredito/ObtenerVentaDetalle',
            progress: true,
            data: { ID_VENTA: self.NotaCredito().ID_VENTA() },
            success: function (response) {

                //Agregar Articulos al pedido
                response.PedidoDetalle.forEach(function (item) {

                    var articulo = {
                        ID_PEDIDO_DETALLE: item.ID_PEDIDO_DETALLE,
                        ID_PEDIDO: item.ID_PEDIDO,
                        ID_ARTICULO: ko.observable(item.ID_ARTICULO),
                        NOMBRE: ko.observable(item.NOMBRE),//falta
                        CODIGO: ko.observable(item.CODIGO),//falta
                        CANTIDAD: ko.observable(item.CANTIDAD),
                        DETALLE: ko.observable(item.DETALLE),
                        CANTIDAD_LIMITE: ko.observable(item.CANTIDAD),//ES LA MISMA CANTIDAD DE LA VENTA
                        PRECIO_VENTA: ko.observable(item.PRECIO_VENTA), //ko.observable(item.PRECIO_VENTA_PUBLICO),//falta
                        PRECIO_LIMITE: ko.observable(item.PRECIO_VENTA_DISTRIBUIDOR),//falta
                        DESCUENTO: ko.observable(item.DESCUENTO),
                        IMPUESTO: ko.observable(item.IMPUESTO),
                        TOTAL_PRECIO_VENTA: ko.observable(parseFloat(item.PRECIO_VENTA) * parseInt(item.CANTIDAD)),
                        CODIGO_UNIDAD_MEDIDA: ko.observable(item.CODIGO_UNIDAD_MEDIDA),
                        CODIGO_PRODUCTO_SUNAT: ko.observable(item.CODIGO_PRODUCTO_SUNAT),
                        CODIGO_TRIBUTO_IGV: item.CODIGO_TRIBUTO_IGV
                    }
                    self.PedidoDetalle.push(articulo);

                    self.CalculoTotalesArticulo(ko.mapping.fromJS(articulo));

                    var tr = $("#tblArticulosAgregados tbody tr:last");
                    var txtCantidad = tr.find("input[name='CANTIDAD']");
                    txtCantidad.CantidadArticuloEvents();

                    var txtPrecioVenta = tr.find("input[name='PRECIO_VENTA']");
                    txtPrecioVenta.PrecioArticuloEvents();

                    var txtDescuento = tr.find("input[name='DESCUENTO']");
                    txtDescuento.DescuentoArticuloEvents();

                    var txtDetalle = tr.find("input[name='DETALLE']");
                    txtDetalle.Alfanumerico();

                });
            }
        });

    }
    self.PrintComprobanteVenta = function () {
        //TIPO DE VENTA
        var tipoComprobante = self.NotaCredito().ID_TIPO_COMPROBANTE_VENTA();

        //VENTA AL CONTADO/ BOLETA ELECTRONICA
        if ((tipoComprobante == CONF.CONSTANTE.ID_TIPO_COMPROBANTE_VENTA.BOLETA_ELECTRONICA.VALUE ||
             tipoComprobante == CONF.CONSTANTE.ID_TIPO_COMPROBANTE_VENTA.FACTURA_ELECTRONICA.VALUE)) {
            self.VentaElectronicaImprimir();
        }

        if ((tipoComprobante == CONF.CONSTANTE.ID_TIPO_COMPROBANTE_VENTA.BOLETA.VALUE ||
             tipoComprobante == CONF.CONSTANTE.ID_TIPO_COMPROBANTE_VENTA.FACTURA.VALUE)) {
            self.VentaManualImprimir();
        }
    }
    self.VentaElectronicaImprimir = function () {

        var parameters = {
            ID_VENTA: self.NotaCredito().ID_VENTA()
        };

        PrintComprobantes("/Ventas/Venta/VentaElectronicaImprimir", parameters);

    }
    self.VentaManualImprimir = function () {

        var parameters = {
            ID_VENTA: self.NotaCredito().ID_VENTA()
        };

        PrintComprobantes("/Ventas/Venta/VentaManualImprimir", parameters);

    }
    self.CancelarComprobanteVenta = function () {

        self.SubTotal(0.0);
        self.Impuesto(0.0);
        self.Descuento(0.0);
        self.TotalPagar(0.0);
        self.ImporteRecibido(0.0);
        self.Devolucion(0.0);

        self.NotaCredito().VALIDA_NUMERO_VENTA(false);
        self.NotaCredito().ID_VENTA(null);
        self.NotaCredito().ID_PEDIDO("");
        self.NotaCredito().ID_TIPO_COMPROBANTE_VENTA("");
        self.NotaCredito().SERIE_COMPROBANTE_VENTA("");
        self.NotaCredito().NUMERO_COMPROBANTE_VENTA("");
        self.NotaCredito().ID_CLIENTE("");
        self.NotaCredito().CLIENTE_NOMBRE("");
        self.NotaCredito().FECHA_VENTA("");

        self.PedidoDetalle([]);
    }
    //*****ARTICULOS******//
    self.EliminarArticulo = function (item) {
        self.PedidoDetalle.remove(item);
        self.CalculoTotalesArticulo();
    }
    self.AgregarArticulosRegistrados = function (data) {
        self.PedidoDetalle([]);
        data.forEach(function (item) {

            var articulo = {

                ID_NOTA_CREDITO_DETALLE: item.ID_NOTA_CREDITO_DETALLE,
                ID_NOTA_CREDITO: item.ID_NOTA_CREDITO,
                ID_ARTICULO: ko.observable(item.ID_ARTICULO),
                NOMBRE: ko.observable(item.NOMBRE),//falta
                CODIGO: ko.observable(item.CODIGO),//falta
                CANTIDAD: ko.observable(item.CANTIDAD),
                DETALLE: ko.observable(item.DETALLE),
                PRECIO_VENTA: ko.observable(item.PRECIO_VENTA),
                PRECIO_LIMITE: ko.observable(item.PRECIO_VENTA_DISTRIBUIDOR),//falta
                DESCUENTO: ko.observable(item.DESCUENTO),
                IMPUESTO: ko.observable(item.IMPUESTO),
                TOTAL_PRECIO_VENTA: ko.observable(parseFloat(item.PRECIO_VENTA) * parseInt(item.CANTIDAD)),//falta
                CODIGO_UNIDAD_MEDIDA: ko.observable(item.CODIGO_UNIDAD_MEDIDA),//falta
                CODIGO_PRODUCTO_SUNAT: ko.observable(item.CODIGO_PRODUCTO_SUNAT),//falta
                CODIGO_TRIBUTO_IGV: item.CODIGO_TRIBUTO_IGV
            }

            self.PedidoDetalle.push(articulo);

            self.CalculoTotalesArticulo(ko.mapping.fromJS(articulo));

            var tr = $("#tblArticulosAgregados tbody tr:last");
            var txtCantidad = tr.find("input[name='CANTIDAD']");
            txtCantidad.CantidadArticuloEvents();

            var txtPrecioVenta = tr.find("input[name='PRECIO_VENTA']");
            txtPrecioVenta.PrecioArticuloEvents();

            var txtDescuento = tr.find("input[name='DESCUENTO']");
            txtDescuento.DescuentoArticuloEvents();

            var txtDetalle = tr.find("input[name='DETALLE']");
            txtDetalle.Alfanumerico();

        });
    }
    self.CalculoTotalesArticulo = function (item) {

        if (item != null) {
            var cantidad = item.CANTIDAD() == '' ? 0 : parseInt(item.CANTIDAD());
            var precioventa = item.PRECIO_VENTA() == '' ? 0 : parseFloat(item.PRECIO_VENTA());
            var descuento = item.DESCUENTO() == '' ? 0 : parseFloat(item.DESCUENTO());
            item.TOTAL_PRECIO_VENTA((cantidad * precioventa) - descuento);
        }


        var Impuesto = 0.0;
        var Descuento = 0.0;
        var SubTotal = 0.0;


        self.PedidoDetalle().forEach(function (detalle) {
            if (detalle.CODIGO_TRIBUTO_IGV != CONF.CONSTANTE.CODIGO_TRIBUTO_IGV.GRATUITO) {
                Impuesto = Impuesto + parseFloat(detalle.TOTAL_PRECIO_VENTA()) * (CONF.PARAMETROS.USUARIO_SUCURSAL_SELECTED.IMPUESTO / 100);
                Descuento = Descuento + (detalle.DESCUENTO() == '' ? 0 : parseFloat(detalle.DESCUENTO()));
                SubTotal = SubTotal + (parseFloat(detalle.TOTAL_PRECIO_VENTA()) - Impuesto);
            }

        });

        self.Impuesto(parseFloat(Impuesto).toFixed(2));
        self.Descuento(parseFloat(Descuento).toFixed(2));
        self.SubTotal(parseFloat(SubTotal).toFixed(2));
        self.TotalPagar(parseFloat(SubTotal + Impuesto).toFixed(2));
    }
    //******INIT********//

    self.Init = function () {
        self.NotaCreditoDefault();
    }
    self.Init();
}

$.fn.CantidadArticuloEvents = function () {

    $(this).on("paste", function (e) {
        var value = "";
        if (e.originalEvent.clipboardData != undefined) {
            value = e.originalEvent.clipboardData.getData('text');
        } else {
            value = window.clipboardData.getData("Text");
        }

        return /^[0-9]*$/g.test(value);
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

        return /^[0-9]*$/g.test(value);
    });

    $(this).on("keyup", function (e) {

        var item = ko.contextFor(this).$data;

        if (e.currentTarget.value != '') {
            var cantidad = parseInt(e.currentTarget.value);
            var cantidadLimite = parseInt(item.CANTIDAD_LIMITE());
            if (cantidad <= 0) {
                cantidad = 1;
            } else if (cantidad > cantidadLimite) {
                cantidad = cantidadLimite;
            }
            item.CANTIDAD(cantidad);

            _notaCreditoVM.CalculoTotalesArticulo(item);
        }


    });

    $(this).on("blur", function (e) {

        var item = ko.contextFor(this).$data;
        var cantidad = e.currentTarget.value == '' ? 0 : parseInt(item.CANTIDAD());
        if (cantidad <= 0) {
            item.CANTIDAD(1);
            _notaCreditoVM.CalculoTotalesArticulo(item);
        }


    });

};

$.fn.PrecioArticuloEvents = function () {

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

        var item = ko.contextFor(this).$data;

        if (e.currentTarget.value != '') {
            var precioVenta = parseFloat(e.currentTarget.value);
            //var precioVentaLimite = parseFloat(item.PRECIO_LIMITE());
            //if (precioVenta <= 0 || precioVenta < precioVentaLimite) {
            //    precioVenta = precioVentaLimite;
            //}
            item.PRECIO_VENTA(precioVenta);

            _notaCreditoVM.CalculoTotalesArticulo(item);
        }


    });

    $(this).on("blur", function (e) {

        var item = ko.contextFor(this).$data;

        var precioVenta = e.currentTarget.value == '' ? 0 : parseFloat(item.PRECIO_VENTA());
        var precioVentaLimite = parseFloat(item.PRECIO_LIMITE());
        if (precioVenta <= 0 || precioVenta < precioVentaLimite) {
            precioVenta = precioVentaLimite;
            item.PRECIO_VENTA(precioVenta);
            _notaCreditoVM.CalculoTotalesArticulo(item);
        }

    });

};

$.fn.DescuentoArticuloEvents = function () {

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

        var item = ko.contextFor(this).$data;

        if (e.currentTarget.value != '') {
            var descuento = parseFloat(e.currentTarget.value);
            var totalPrecioVenta = parseFloat(item.TOTAL_PRECIO_VENTA());
            if (descuento > totalPrecioVenta) {
                descuento = totalPrecioVenta;
            }
            item.DESCUENTO(descuento);

            _notaCreditoVM.CalculoTotalesArticulo(item);
        }

    });

    $(this).on("blur", function (e) {

        var item = ko.contextFor(this).$data;

        var descuento = e.currentTarget.value == '' ? 0 : parseFloat(e.currentTarget.value);
        var totalPrecioVenta = parseFloat(item.TOTAL_PRECIO_VENTA());
        if (descuento > totalPrecioVenta) {
            descuento = totalPrecioVenta;
            item.DESCUENTO(descuento);
            _notaCreditoVM.CalculoTotalesArticulo(item);
        }

    });

};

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
            var totalPagar = parseFloat(_notaCreditoVM.TotalPagar());
            if (importeRecibido > totalPagar) {
                _notaCreditoVM.Devolucion(importeRecibido - totalPagar);
            } else {
                _notaCreditoVM.Devolucion(0.0);
            }

        }

    });

    $(this).on("blur", function (e) {

        if (e.currentTarget.value == '') {
            _notaCreditoVM.Devolucion(0.0);
        }

    });

};