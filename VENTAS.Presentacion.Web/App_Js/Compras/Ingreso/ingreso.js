(function () {
    $(".partial-view").each(function (index, item) {
        var url = CONF.PARAMETROS.APPLICATION_PATH + $(item).data("url");
        if (url && url.length > 0) {
            $(item).load(url);
        }
    });
})();

var _IngresoVM = new IngresoVM();
_IngresoVM.IngresoDefault();
$(document).ready(function () {

    ko.applyBindings(_IngresoVM, document.getElementById("divIngreso"));

    //_IngresoVM.Buscar();
    _IngresoVM.BuscarArticulos();
    _IngresoVM.ComprobantesListar();
    //_IngresoVM.ProveedoresListar();
    //_IngresoVM.ProveedorAutoCompleteVenta();

});

function IngresoVM() {
    var self = this;
    
    self.MODO_EDICION = ko.observable(true);
    self.Grilla = ko.observable(new PaginationGridViewModel());
    self.Comprobantes = ko.observableArray([]);
    self.Proveedores = ko.observableArray([]);
    self.ProveedorListar = ko.observableArray([]);

    self.ArticulosIngreso = ko.observableArray([]);
    self.ArticulosSeleccionados = ko.observableArray([]);
    self.ArticulosBusqueda = ko.observable(new PaginationGridViewModel({ pageSize: 5 }));
    self.CantidadTotal = ko.observable(0);
    self.SubTotal = ko.observable("S/.0.0");
    self.PreciCompraTotal = ko.observable("S/.0.0");

    self.Ingreso = ko.observable({});
    self.IngresoDefault = function () {
        self.CantidadTotal(0);
        self.SubTotal("S/.0.0");
        self.PreciCompraTotal("S/.0.0");

        self.Ingreso({
            ID_INSERT: GetRandonId(CONF.PARAMETROS.USUARIO_SUCURSAL_SELECTED.ID_SUCURSAL),
            ID_INGRESO: ko.observable(""),
            ID_SUCURSAL: ko.observable(CONF.PARAMETROS.USUARIO_SUCURSAL_SELECTED.ID_SUCURSAL),
            ID_PROVEEDOR: ko.observable(""),
            ID_PROVEEDOR_NOMBRE: ko.observable(""),
            ID_TIPO_COMPROBANTE: ko.observable(""),
            ID_TIPO_COMPROBANTE_NOMBRE: ko.observable(""),
            SERIE_COMPROBANTE: ko.observable(""),
            NUMERO_COMPROBANTE: ko.observable(""),
            FECHA_INGRESO: ko.observable(""),
            IMPUESTO: ko.observable(CONF.PARAMETROS.USUARIO_SUCURSAL_SELECTED.IMPUESTO),
            TOTAL: ko.observable(),
            SUB_TOTAL: ko.observable(),
            ESTADO: ko.observable(1),
            ESTADO_NOMBRE: ko.observable(""),
            ID_FLUJO_CAJA: ko.observable(""),
            DESCUENTO: ko.observable(),
            FECHA_COMPRA: ko.observable(moment().format('DD/MM/YYYY')),
            ESTADO_INGRESO: ko.observable(1),
            ID_TIPO_MONEDA: ko.observable("PEN"),
            ID_FORMA_PAGO_COMPRA: ko.observable("1"),
            TIPO_CAMBIO: ko.observable(),
            TOTAL_SOLES: ko.observable(),
            TOTAL_GASTO: ko.observable(),
            AFECTA_STOCK: ko.observable(false)

        });
    };

    //LISTAR
    self.Grilla().PaginationListar = function () {

        self.Grilla().Data([]);
        AjaxRequest({
            url: '/Compras/Ingreso/ListarPaginado',
            progress: true,
            data: {
                Data: {
                    ID_SUCURSAL: CONF.PARAMETROS.USUARIO_SUCURSAL_SELECTED.ID_SUCURSAL,
                    ID_PROVEEDOR_NOMBRE: $("#txtProveedorFiltro").val().trim() == "" ? null : $("#txtProveedorFiltro").val().trim(),
                    ID_TIPO_COMPROBANTE: $("#ddlTipoComprobanteFiltro").val() == "" ? null : $("#ddlTipoComprobanteFiltro").val(),
                    SERIE_COMPROBANTE: $("#txtNroSerieFiltro").val().trim() == "" ? null : $("#txtNroSerieFiltro").val().trim(),
                    NUMERO_COMPROBANTE: $("#txtNroComprobanteFiltro").val().trim() == "" ? null : $("#txtNroComprobanteFiltro").val().trim(),
                    FECHA_INGRESO: $("#txtFechaIngresoFiltro").val().trim() == "" ? null : $("#txtFechaIngresoFiltro").val().trim()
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
    //LISTAR ARTICULOS INGRESO
    self.ArticulosIngresoListar = function () {

        self.ArticulosSeleccionados([]);
        self.ArticulosIngreso([]);
        self.CantidadTotal(0);
        self.SubTotal("S/.0.0");
        self.PreciCompraTotal("S/.0.0");

        AjaxRequest({
            url: '/Compras/Ingreso/IngresoDetalleListar',
            data: {
                ID_SUCURSAL: CONF.PARAMETROS.USUARIO_SUCURSAL_SELECTED.ID_SUCURSAL,
                ID_INGRESO: self.Ingreso().ID_INGRESO()

            },
            success: function (response) {

                var cantidadTotal = 0;
                var precioSubTotal = 0.0;
                var precioTotal = 0.0;

                response.forEach(function (item) {

                    //1.
                    var articuloSelect = {
                        ID_ARTICULO: item.ID_ARTICULO,
                        SELECTED: ko.observable("S")
                    }
                    self.ArticulosSeleccionados.push(articuloSelect);

                    //2.
                    var articulo = {
                        ID_INGRESO_DETALLE: ko.observable(item.ID_INGRESO_DETALLE),
                        ID_INGRESO: ko.observable(item.ID_INGRESO),
                        ID_ARTICULO: ko.observable(item.ID_ARTICULO),
                        NOMBRE: ko.observable(item.ARTICULO_NOMBRE), //ARTICULO_NOMBRE
                        CODIGO: ko.observable(item.ARTICULO_CODIGO), //ARTICULO_CODIGO
                        DESCRIPCION: ko.observable(item.ARTICULO_DESCRIPCION), //ARTICULO_DESCRIPCION
                        ID_ARTICULO_STOCK: ko.observable(item.ID_ARTICULO_STOCK),
                        STOCK_INGRESO: ko.observable(item.STOCK_INGRESO),
                        STOCK_ACTUAL: ko.observable(item.STOCK_ACTUAL),
                        STOCK_MINIMO: ko.observable(item.STOCK_MINIMO),
                        PRECIO_COMPRA: ko.observable(item.PRECIO_COMPRA),
                        PRECIO_VENTA_PUBLICO: ko.observable(item.PRECIO_VENTA_PUBLICO),
                        PRECIO_VENTA_DISTRIBUIDOR: ko.observable(item.PRECIO_VENTA_DISTRIBUIDOR),
                        PRECIO_VENTA_CREDITO: ko.observable(item.PRECIO_VENTA_CREDITO),
                        TOTAL_PRECIO_COMPRA: ko.observable(item.TOTAL_PRECIO_COMPRA)
                    };

                    self.ArticulosIngreso.push(articulo);

                    //3.
                    cantidadTotal = cantidadTotal + item.STOCK_INGRESO;
                    precioSubTotal = precioSubTotal + item.TOTAL_PRECIO_COMPRA;
                    precioTotal = precioSubTotal + parseFloat(self.Ingreso().IMPUESTO());

                });
                self.BuscarArticulos();
                self.CantidadTotal(cantidadTotal);
                self.SubTotal("S/." + formatoMilesDecimal(precioSubTotal));
                self.PreciCompraTotal("S/." + formatoMilesDecimal(precioTotal));
                //self.Ingreso().TOTAL(precioTotal);

            }
        });

    };
    //COMPROBANTES LISTAR
    self.ComprobantesListar = function () {

        self.Comprobantes([]);
        AjaxRequest({
            url: '/Mantenimiento/Enumerado/Listar',
            data: { CODIGO_ENUMERADO: "ID_TIPO_COMPROBANTE" },

            success: function (response) {
                $.each(response, function (i, v) {
                    self.Comprobantes.push(v);
                });

            }
        });

    };

    //UNIDADES DE MEDIDA LISTAR
    self.ProveedoresListar = function () {

        self.Proveedores([]);
        AjaxRequest({
            url: '/Compras/Proveedor/Listar',
            data: { NOMBRE: null },
            success: function (response) {
                $.each(response, function (i, v) {
                    self.Proveedores.push(v);
                });

            }
        });

    };


    self.Buscar = function () {
        self.Grilla().PaginationListar();

    }
    self.Nuevo = function () {
        self.MODO_EDICION(true);
        self.IngresoDefault();
        self.ArticulosSeleccionados([]);
        self.ArticulosIngreso([]);
        self.CantidadTotal(0);
        self.SubTotal("S/.0.0");
        self.PreciCompraTotal("S/.0.0");
        self.BuscarArticulos();

        $("#divIngresoBusqueda").hide();
        $("#divIngresoMantenimiento").show();

    }
    self.Cancelar = function () {

        if (self.MODO_EDICION()) {
            MessageConfirm({
                message: "Está seguro que desea salir?. Si ud. acepta se cancelarán los cambios que no haya guardado",
                fnOk: function () {
                    $("#divIngresoBusqueda").show();
                    $("#divIngresoMantenimiento").hide();
                    _IngresoVM.Buscar();
                }
            });
        } else {
            $("#divIngresoBusqueda").show();
            $("#divIngresoMantenimiento").hide();
            _IngresoVM.Buscar();
        }



    }
    self.Editar = function (item) {

        self.MODO_EDICION(true);
        if (item.SUB_TOTAL == undefined || item.SUB_TOTAL == null) {
            item.SUB_TOTAL = parseFloat(item.TOTAL) - parseFloat(item.IMPUESTO);
        }

        item.AFECTA_STOCK = true;
        self.Ingreso(ko.mapping.fromJS(item));
        self.ArticulosIngresoListar();
        $("#divIngresoBusqueda").hide();
        $("#divIngresoMantenimiento").show();

    }
    self.Ver = function (item) {
        self.MODO_EDICION(false);
        self.Ingreso(ko.mapping.fromJS(item));
        self.ArticulosIngresoListar();
        $("#divIngresoBusqueda").hide();
        $("#divIngresoMantenimiento").show();

    }
    self.Eliminar = function (item) {


        MessageConfirm({
            message: "Está seguro de elininar el registro?",
            fnOk: function () {

                var request = item;

                AjaxRequest({
                    url: "/Compras/Ingreso/Delete",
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


        if (self.ArticulosIngreso().length <= 0) {
            MessageAlert({ message: "Debe agregar al menos un articulo." });
            return false;
        }

        var datosValidos = $("#frmIngreso").valid();
        //has-error
        $.each(self.ArticulosIngreso(), function (index, item) {
            var tr = $("#tblArticulosAgregados tbody").children()[index];
            var cellStockIngreso = $(tr).find("input[name='STOCK_INGRESO']").parent();
            cellStockIngreso.removeClass("has-error");
            if (item.STOCK_INGRESO() == undefined || item.STOCK_INGRESO() == null || item.STOCK_INGRESO() == "") {
                datosValidos = false;
                cellStockIngreso.addClass("has-error");
            }

            var cellPrecioCompra = $(tr).find("input[name='PRECIO_COMPRA']").parent();
            cellPrecioCompra.removeClass("has-error");
            if (item.PRECIO_COMPRA() == undefined || item.PRECIO_COMPRA() == null || item.PRECIO_COMPRA() == "") {
                datosValidos = false;
                cellPrecioCompra.addClass("has-error");
            }

            //PRECIO VENTA X MAYOR
            var cellPrecioVentaMayor = $(tr).find("input[name='PRECIO_VENTA_DISTRIBUIDOR']").parent();
            cellPrecioVentaMayor.removeClass("has-error");
            if (item.PRECIO_VENTA_DISTRIBUIDOR() == undefined || item.PRECIO_VENTA_DISTRIBUIDOR() == null || item.PRECIO_VENTA_DISTRIBUIDOR() == "") {
                datosValidos = false;
                cellPrecioVentaMayor.addClass("has-error");
                MessageAlertNew({
                    //type: "alert",
                    title: "Aviso",
                    message: "Falta agregar el <b>PRECIO DE VENTA POR MAYOR</b> del articulo N° " + (index + 1)
                });
            }

            //PRECIO VENTA X MENOR
            var cellPrecioVentaMenor = $(tr).find("input[name='PRECIO_VENTA_PUBLICO']").parent();
            cellPrecioVentaMenor.removeClass("has-error");
            if (item.PRECIO_VENTA_PUBLICO() == undefined || item.PRECIO_VENTA_PUBLICO() == null || item.PRECIO_VENTA_PUBLICO() == "") {
                datosValidos = false;
                cellPrecioVentaMenor.addClass("has-error");
                MessageAlertNew({
                    //type: "alert",
                    title: "Aviso",
                    message: "Falta agregar el <b>PRECIO DE VENTA POR MENOR</b> del articulo N° " + (index + 1)
                });
            }

            //PRECIO VENTA X CREDITO
            var cellPrecioVentaCredito = $(tr).find("input[name='PRECIO_VENTA_CREDITO']").parent();
            cellPrecioVentaCredito.removeClass("has-error");
            if (item.PRECIO_VENTA_CREDITO() == undefined || item.PRECIO_VENTA_CREDITO() == null || item.PRECIO_VENTA_CREDITO() == "") {
                datosValidos = false;
                cellPrecioVentaCredito.addClass("has-error");
                MessageAlertNew({
                    //type: "alert",
                    title: "Aviso",
                    message: "Falta agregar el <b>PRECIO DE VENTA POR CRÉDITO</b> del articulo N° " + (index + 1)
                });
            }
        });

        if (!datosValidos) {
            MessageAlert({ message: "Debe ingresar los datos requeridos de los artículos." });
            return false;
        }

        if ($("#frmIngreso").valid()) {

            MessageConfirm({
                message: "Está seguro de guardar la compra de articulos?",
                fnOk: function () {

                    var ingreso = ko.mapping.toJS(self.Ingreso());
                    ingreso.FECHA_COMPRA = $("input[name='txtFechaCompra']").val();
                    var url = "/Compras/Ingreso/Insert";
                    if (ingreso.ID_INGRESO != "")
                        url = "/Compras/Ingreso/Update";


                    ingreso.Articulos = ko.mapping.toJS(self.ArticulosIngreso());

                    AjaxRequest({
                        url: url,
                        data: ingreso,
                        success: function (response) {
                            MessageAlertNew({
                                type: "success",
                                message: "Se ha registrado con éxito."

                            });
                            self.BuscarArticulos();
                            self.Ingreso().ID_INGRESO(response.ID_INGRESO);
                            self.Ingreso().ESTADO_INGRESO(response.ESTADO_INGRESO);
                            //self.Ingreso().ESTADO(response.ESTADO_INGRESO);
                            self.Ingreso().ID_FLUJO_CAJA(response.ID_FLUJO_CAJA);

                            self.ArticulosIngreso().forEach(function (item) {

                                var articuloFind = response.Articulos.find(function (element) { return element.ID_ARTICULO == item.ID_ARTICULO(); });
                                if (articuloFind != undefined) {
                                    item.ID_INGRESO_DETALLE(articuloFind.ID_INGRESO_DETALLE);
                                    item.ID_INGRESO(articuloFind.ID_INGRESO);
                                }

                            });

                        },
                        fail: function (response) {

                            if (response.Messages.length > 0) {
                                response.Messages.forEach(function (msg) {
                                    MessageAlertNew({
                                        type: "warning",
                                        title: "Aviso",
                                        message: msg
                                    });
                                });
                            } else {
                                MessageAlertNew({
                                    type: "warning",
                                    title: "Aviso",
                                    message: response.Message
                                });
                            }
                        }
                    });


                }
            });

        }
    }
    self.CerrarCompra = function () {


        if (self.ArticulosIngreso().length <= 0) {
            MessageAlert({ message: "Debe agregar al menos un articulo." });
            return false;
        }

        var datosValidos = $("#frmIngreso").valid();
        //has-error
        $.each(self.ArticulosIngreso(), function (index, item) {
            var tr = $("#tblArticulosAgregados tbody").children()[index];
            var cellStockIngreso = $(tr).find("input[name='STOCK_INGRESO']").parent();
            cellStockIngreso.removeClass("has-error");
            if (item.STOCK_INGRESO() == undefined || item.STOCK_INGRESO() == null || item.STOCK_INGRESO() == "") {
                datosValidos = false;
                cellStockIngreso.addClass("has-error");
            }

            var cellPrecioCompra = $(tr).find("input[name='PRECIO_COMPRA']").parent();
            cellPrecioCompra.removeClass("has-error");
            if (item.PRECIO_COMPRA() == undefined || item.PRECIO_COMPRA() == null || item.PRECIO_COMPRA() == "") {
                datosValidos = false;
                cellPrecioCompra.addClass("has-error");
            }


            //PRECIO VENTA X MAYOR
            var cellPrecioVentaMayor = $(tr).find("input[name='PRECIO_VENTA_DISTRIBUIDOR']").parent();
            cellPrecioVentaMayor.removeClass("has-error");
            if (item.PRECIO_VENTA_DISTRIBUIDOR() == undefined || item.PRECIO_VENTA_DISTRIBUIDOR() == null || item.PRECIO_VENTA_DISTRIBUIDOR() == "") {
                datosValidos = false;
                cellPrecioVentaMayor.addClass("has-error");
                MessageAlertNew({
                    //type: "alert",
                    title: "Aviso",
                    message: "Falta agregar el <b>PRECIO DE VENTA POR MAYOR</b> del articulo N° " + (index + 1)
                });
            }

            //PRECIO VENTA X MENOR
            var cellPrecioVentaMenor = $(tr).find("input[name='PRECIO_VENTA_PUBLICO']").parent();
            cellPrecioVentaMenor.removeClass("has-error");
            if (item.PRECIO_VENTA_PUBLICO() == undefined || item.PRECIO_VENTA_PUBLICO() == null || item.PRECIO_VENTA_PUBLICO() == "") {
                datosValidos = false;
                cellPrecioVentaMenor.addClass("has-error");
                MessageAlertNew({
                    //type: "alert",
                    title: "Aviso",
                    message: "Falta agregar el <b>PRECIO DE VENTA POR MENOR</b> del articulo N° " + (index + 1)
                });
            }

            //PRECIO VENTA X CREDITO
            var cellPrecioVentaCredito = $(tr).find("input[name='PRECIO_VENTA_CREDITO']").parent();
            cellPrecioVentaCredito.removeClass("has-error");
            if (item.PRECIO_VENTA_CREDITO() == undefined || item.PRECIO_VENTA_CREDITO() == null || item.PRECIO_VENTA_CREDITO() == "") {
                datosValidos = false;
                cellPrecioVentaCredito.addClass("has-error");
                MessageAlertNew({
                    //type: "alert",
                    title: "Aviso",
                    message: "Falta agregar el <b>PRECIO DE VENTA POR CRÉDITO</b> del articulo N° " + (index + 1)
                });
            }
        });

        if (!datosValidos) {
            MessageAlert({ message: "Debe ingresar los datos requeridos de los artículos." });
            return false;
        }

        if ($("#frmIngreso").valid()) {
            $("#divCompraCerrar").ModalPopUp("show");

        }
    }
    self.CerrarCompraConfirmar = function () {
        if ($("#frmCompraCerrar").valid()) {
            MessageConfirm({
                message: "Está seguro de Cerrar la Compra de articulos?. Posterior no se podrá modificar",
                fnOk: function () {

                    var ingreso = ko.mapping.toJS(self.Ingreso());
                    ingreso.FECHA_INGRESO = $("#txtFechaIngreso").val();
                    ingreso.AFECTA_STOCK = $("#chkAfectaStock").prop("checked");

                    var url = "/Compras/Ingreso/Cerrar";

                    ingreso.Articulos = ko.mapping.toJS(self.ArticulosIngreso());

                    AjaxRequest({
                        url: url,
                        data: ingreso,
                        success: function (response) {

                            $("#divCompraCerrar").ModalPopUp("hide");
                            self.MODO_EDICION(false);
                            self.BuscarArticulos();
                            self.Ingreso().ID_INGRESO(response.ID_INGRESO);
                            self.Ingreso().ESTADO_INGRESO(CONF.CONSTANTE.ESTADO_INGRESO.INGRESADO);
                            self.Ingreso().ID_FLUJO_CAJA(response.ID_FLUJO_CAJA);

                            self.ArticulosIngreso().forEach(function (item) {

                                var articuloFind = response.Articulos.find(function (element) { return element.ID_ARTICULO == item.ID_ARTICULO(); });
                                if (articuloFind != undefined) {
                                    item.ID_INGRESO_DETALLE(articuloFind.ID_INGRESO_DETALLE);
                                    item.ID_INGRESO(articuloFind.ID_INGRESO);
                                }

                            });
                            MessageAlert({ icon: "information", message: "Se ha cerrado la compra satisfactoriamente" });

                        },
                        fail: function (response) {

                            if (response.Messages.length > 0) {
                                response.Messages.forEach(function (msg) {
                                    MessageAlertNew({
                                        type: "warning",
                                        title: "Aviso",
                                        message: msg
                                    });
                                });
                            } else {
                                MessageAlertNew({
                                    type: "warning",
                                    title: "Aviso",
                                    message: response.Message
                                });
                            }
                        }
                    });


                }
            });

        }

    };
    //ARTICULOS
    //ARTICULOS BUSCAR
    self.ArticulosBusqueda().PaginationListar = function () {

        self.ArticulosBusqueda().Data([]);
        AjaxRequest({
            url: '/Compras/Ingreso/ArticuloListarPaginado',
            data: {
                Data: {
                    NOMBRE: $("#txtArticuloNombre").val(),
                    ID_SUCURSAL: CONF.PARAMETROS.USUARIO_SUCURSAL_SELECTED.ID_SUCURSAL
                },
                pageNumber: self.ArticulosBusqueda().pageNumber(),
                pageSize: self.ArticulosBusqueda().pageSize
            },
            success: function (response) {

                self.ArticulosBusqueda().TotalPages(response.TotalPages);
                self.ArticulosBusqueda().TotalRows(response.TotalRows);

                $.each(response.Data, function (i, v) {

                    var artSeleccionado = ko.utils.arrayFirst(self.ArticulosSeleccionados(), function (item) {
                        return item.ID_ARTICULO == v.ID_ARTICULO;
                    });

                    if (artSeleccionado != null) {
                        v.SELECTED = ko.observable(artSeleccionado.SELECTED());
                    } else {
                        v.SELECTED = ko.observable("");
                    }

                    self.ArticulosBusqueda().Data.push(v);
                });

            }
        });

    };
    self.BuscarArticulos = function () {
        self.ArticulosBusqueda().pageNumber(1);
        self.ArticulosBusqueda().PaginationListar();
    };
    self.SeleccionarArticulo = function (item, event) {

        if (item.SELECTED() == "S") {
            item.SELECTED("");
            self.ArticulosSeleccionados.remove(item);

            var itemRemove = ko.utils.arrayFirst(self.ArticulosIngreso(), function (itemAgregado) {
                return itemAgregado.ID_ARTICULO() == item.ID_ARTICULO;
            });

            if (itemRemove != null) {
                self.ArticulosIngreso.remove(itemRemove);
            }
        } else {
            item.SELECTED("S");//S:SELECCIONADO, A:AGREGADO
            self.ArticulosSeleccionados.push(item);


            var articulo = {
                ID_INGRESO_DETALLE: ko.observable(""),
                ID_INGRESO: ko.observable(""),
                ID_ARTICULO: ko.observable(item.ID_ARTICULO),
                NOMBRE: ko.observable(item.NOMBRE),
                CODIGO: ko.observable(item.CODIGO),
                DESCRIPCION: ko.observable(item.DESCRIPCION),
                ID_ARTICULO_STOCK: ko.observable(""),
                STOCK_INGRESO: ko.observable(),
                STOCK_ACTUAL: ko.observable(),
                STOCK_MINIMO: ko.observable(item.STOCK_MINIMO),
                PRECIO_COMPRA: ko.observable(),
                PRECIO_VENTA_PUBLICO: ko.observable(item.PRECIO_VENTA_PUBLICO),
                PRECIO_VENTA_DISTRIBUIDOR: ko.observable(item.PRECIO_VENTA_DISTRIBUIDOR),
                PRECIO_VENTA_CREDITO: ko.observable(item.PRECIO_VENTA_CREDITO),
                TOTAL_PRECIO_COMPRA: ko.observable(0)
                //ACCION:ko.observable("N")//Nuevo
            }
            self.ArticulosIngreso.push(articulo);
        }

        //self.AgregarArticulos();
        return true;
    };
    self.ArticuloEliminar = function (item) {

        var itemRemoveSelect = ko.utils.arrayFirst(self.ArticulosSeleccionados(), function (itemAgregado) {
            return itemAgregado.ID_ARTICULO == item.ID_ARTICULO();
        });
        if (itemRemoveSelect != null) {
            self.ArticulosSeleccionados.remove(itemRemoveSelect);
        }


        var itemDataRemoveSelect = ko.utils.arrayFirst(self.ArticulosBusqueda().Data(), function (itemAgregado) {
            return itemAgregado.ID_ARTICULO == item.ID_ARTICULO();
        });
        if (itemDataRemoveSelect != null) {
            itemDataRemoveSelect.SELECTED("");
        }

        self.ArticulosIngreso.remove(item);
        self.CalcularPrecioTotalArticulo();
        //self.CalcularPrecioTotalArticuloConImpuesto();

    }
    self.CalcularPrecioTotalArticulo = function (item) {

        var cantidad = 0;
        if (item != null) {
            if (item.STOCK_INGRESO() != undefined && item.STOCK_INGRESO() != null)
                cantidad = parseInt(item.STOCK_INGRESO());

            var precio = 0.0;
            if (item.PRECIO_COMPRA() != undefined && item.PRECIO_COMPRA() != null)
                precio = parseFloat(item.PRECIO_COMPRA());

            item.TOTAL_PRECIO_COMPRA(cantidad * precio);
        }


        var cantidadTotal = 0;
        var subTotal = 0.0;
        var precioTotal = 0.0;
        //SE CALCULA EL TOTAL DE LA COMPRA
        $.each(self.ArticulosIngreso(), function (index, articulo) {

            var cantidadArticulo = 0.0;
            if (articulo.STOCK_INGRESO() != undefined && articulo.STOCK_INGRESO() != null)
                cantidadArticulo = parseInt(articulo.STOCK_INGRESO());

            var precioTotalArticulo = 0.0;
            if (articulo.PRECIO_COMPRA() != undefined && articulo.PRECIO_COMPRA() != null)
                precioTotalArticulo = parseFloat(articulo.PRECIO_COMPRA());


            cantidadTotal = cantidadTotal + cantidadArticulo;
            subTotal = subTotal + (cantidadArticulo * precioTotalArticulo);
            //precioTotal = subTotal + parseFloat(self.Ingreso().IMPUESTO());

        });
        self.Ingreso().IMPUESTO(self.Ingreso().IMPUESTO() == null ? 0 : self.Ingreso().IMPUESTO());
        self.Ingreso().DESCUENTO(self.Ingreso().DESCUENTO() == null ? 0 : self.Ingreso().DESCUENTO());
        precioTotal = subTotal + parseFloat(self.Ingreso().IMPUESTO()) - parseFloat(self.Ingreso().DESCUENTO());

        self.CantidadTotal(formatoMilesEntero(cantidadTotal));
        self.SubTotal((self.Ingreso().ID_TIPO_MONEDA() == 'PEN' ? 'S/.' : 'USD $ ') + formatoMilesDecimal(subTotal));
        self.PreciCompraTotal((self.Ingreso().ID_TIPO_MONEDA() == 'PEN' ? 'S/.' : 'USD $ ') + formatoMilesDecimal(precioTotal));
        self.Ingreso().SUB_TOTAL(subTotal);
        self.Ingreso().TOTAL(precioTotal);

        if (self.Ingreso().ID_TIPO_MONEDA() == "USD") {
            self.ConvertirDolaresASoles();
        }

    };
    self.CalcularPrecioTotalArticuloConImpuesto = function () {

        self.Ingreso().IMPUESTO(self.Ingreso().IMPUESTO() == null ? 0 : self.Ingreso().IMPUESTO());
        self.Ingreso().DESCUENTO(self.Ingreso().DESCUENTO() == null ? 0 : self.Ingreso().DESCUENTO());

        var subTotal = parseFloat(self.Ingreso().SUB_TOTAL());
        var precioTotal = subTotal + parseFloat(self.Ingreso().IMPUESTO()) - parseFloat(self.Ingreso().DESCUENTO());
        self.Ingreso().TOTAL(precioTotal);
        self.PreciCompraTotal("S/." + formatoMilesDecimal(precioTotal));

        if (self.Ingreso().ID_TIPO_MONEDA() == "USD") {
            self.ConvertirDolaresASoles();
        }
    };
    self.ConvertirDolaresASoles = function () {
        self.Ingreso().TIPO_CAMBIO(self.Ingreso().TIPO_CAMBIO() == null ? 0 : self.Ingreso().TIPO_CAMBIO());
        self.Ingreso().TOTAL_SOLES(self.Ingreso().TOTAL() * self.Ingreso().TIPO_CAMBIO());
    };
    //PRINT
    self.PrintItemPdf = function (item) {
        var parameters = {
            ID_INGRESO: item.ID_INGRESO,
            ID_SUCURSAL: CONF.PARAMETROS.USUARIO_SUCURSAL_SELECTED.ID_SUCURSAL
        };
        DownloadFileManagerByUrl("/Compras/Ingreso/PrintItemPdf", parameters);
    }
    self.PrintItemExcel = function (item) {
        var parameters = {
            ID_INGRESO: item.ID_INGRESO,
            ID_SUCURSAL: CONF.PARAMETROS.USUARIO_SUCURSAL_SELECTED.ID_SUCURSAL
        };
        DownloadFileManagerByUrl("/Compras/Ingreso/PrintItemExcel", parameters);
    }
    self.PrintAllExcel = function () {
        var parameters = {
            ID_SUCURSAL: CONF.PARAMETROS.USUARIO_SUCURSAL_SELECTED.ID_SUCURSAL,
            ID_PROVEEDOR_NOMBRE: $("#txtProveedorFiltro").val().trim() == "" ? null : $("#txtProveedorFiltro").val().trim(),
            ID_TIPO_COMPROBANTE: $("#ddlTipoComprobanteFiltro").val() == "" ? null : $("#ddlTipoComprobanteFiltro").val(),
            SERIE_COMPROBANTE: $("#txtNroSerieFiltro").val().trim() == "" ? null : $("#txtNroSerieFiltro").val().trim(),
            NUMERO_COMPROBANTE: $("#txtNroComprobanteFiltro").val().trim() == "" ? null : $("#txtNroComprobanteFiltro").val().trim(),
            FECHA_INGRESO: $("#txtFechaIngresoFiltro").val().trim() == "" ? null : $("#txtFechaIngresoFiltro").val().trim()
        };
        DownloadFileManagerByUrl("/Compras/Ingreso/PrintAllExcel", parameters);
    }
    self.PrintDetallePdf = function () {
        var parameters = {
            ID_INGRESO: self.Ingreso().ID_INGRESO(),
            ID_SUCURSAL: CONF.PARAMETROS.USUARIO_SUCURSAL_SELECTED.ID_SUCURSAL
        };
        DownloadFileManagerByUrl("/Compras/Ingreso/PrintItemPdf", parameters);
    }
    self.PrintDetalleExcel = function () {
        var parameters = {
            ID_INGRESO: self.Ingreso().ID_INGRESO(),
            ID_SUCURSAL: CONF.PARAMETROS.USUARIO_SUCURSAL_SELECTED.ID_SUCURSAL
        };
        DownloadFileManagerByUrl("/Compras/Ingreso/PrintItemExcel", parameters);
    }

    //EVENTOS
    self.TipoMonedaChange = function (vm, event) {

        if (self.Ingreso().ID_TIPO_MONEDA() == "PEN") {
            self.Ingreso().TIPO_CAMBIO(null);

        } else {
            self.Ingreso().TIPO_CAMBIO(0);
            $("#frmIngreso").validate({
                rules: {
                    //ddlProveedorIngreso: { required: true },
                    txtProveedorIngresoAutocomplete: { required: true },
                    txtFechaCompra: { required: true },
                    txtTipoCambio: { required: true, min: 0 },
                    ddlComprobanteIngreso: { required: true },
                    start: { required: true },
                    end: { required: true },
                    txtImpuesto: { required: true }
                }
            }).resetForm();
        }
        self.CalcularPrecioTotalArticulo();
    }
    self.ProveedorAutoCompleteVenta = function () {
        var $txtAutoComplete = $("#txtProveedorIngresoAutocomplete");

        $txtAutoComplete.off("blur");
        $txtAutoComplete.blur(function (e) {

            if (this.value.trim() === "") {
                self.Ingreso().ID_PROVEEDOR(null);
            }
        });
        $txtAutoComplete.autocomplete({
            source: function (request, response) {


                AjaxRequest({
                    url: '/Compras/Proveedor/ListarAutoComplete',
                    async: false,
                    data: { NOMBRE: $txtAutoComplete.val() },
                    success: function (response) {

                        if (response.length > 0) {
                            self.ProveedorListar(response);
                        } else {
                            self.ProveedorListar([]);
                        }
                    }
                });

                if (self.ProveedorListar().length > 0) {
                    response($.map(self.ProveedorListar(), function (item) {

                        return {
                            data: item,
                            label: item.NUMERO_DOCUMENTO + " - " + item.NOMBRE,
                            value: item.ID_PROVEEDOR
                        };

                    }));
                } else {
                    response($.map([{ Text: "No se encontraron coincidencias", Value: '' }], function (item) {
                        return {
                            label: item.Text,
                            value: item.Value
                        };
                    }));
                }

            },
            minLength: 3,
            select: function (event, ui) { //se ejecuta al seleccionar el item


                if (ui.item.value != '') {


                    $(this).val(ui.item.label);
                    self.Ingreso().ID_PROVEEDOR(ui.item.value);


                } else {
                    $(this).val("");

                    self.Ingreso().ID_PROVEEDOR_NOMBRE("");
                    self.Ingreso().ID_PROVEEDOR(null);
                }

                //Desbloquear();
                return false;
            },
            response: function (event, ui) {

                $txtAutoComplete.removeClass("ui-autocomplete-loading");
            },
            focus: function (event, ui) { //se ejecuta al mover el cursor sobre el item
                //$(this).val("[" + ui.item.value + "]-" + ui.item.label);
                $(this).val(ui.item.label);
                return false;
            },
            close: function (event, ui) {
                if (self.Ingreso().ID_PROVEEDOR() === "" || self.Ingreso().ID_PROVEEDOR() === null) {
                    $(this).val("");
                }

            },
            //appendTo: "#divGenerarVenta"//creo q esto es cuando esta en un popup
        });

    }
}

