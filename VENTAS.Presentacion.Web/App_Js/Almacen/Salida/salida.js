(function () {
    fnLoadPartialView();
})();
var _salidaVM = new salidaVM();

$(document).ready(function () {

    ko.applyBindings(_salidaVM, document.getElementById("divSalida"));
    _salidaVM.Buscar();

});


function salidaVM() {
    var self = this;
    //self.pageSize = 10;

    self.MODO_EDICION = ko.observable(true);
    self.Grilla = ko.observable(new PaginationGridViewModel());
    self.Salida = ko.observable({});
    self.SalidaDefault = function () {
        self.MODO_EDICION(true);
        self.Salida(ko.mapping.fromJS({
            ID_INSERT: GetRandonId(CONF.PARAMETROS.USUARIO_SUCURSAL_SELECTED.ID_SUCURSAL),
            ID_TRASLADO: null,
            ID_SUCURSAL: CONF.PARAMETROS.USUARIO_SUCURSAL_SELECTED.ID_SUCURSAL,
            ID_TIPO_TRASLADO: CONF.CONSTANTE.ID_TIPO_TRASLADO.SALIDA,
            ID_MODALIDAD_TRASLADO: CONF.CONSTANTE.ID_MODALIDAD_TRASLADO.TRANSPORTE_PRIVADO,
            ID_TIPO_COMPROBANTE_TRASLADO: CONF.CONSTANTE.ID_TIPO_COMPROBANTE_TRASLADO.GUIA_REMISION_REMITENTE,
            ID_MOTIVO_TRASLADO: "",
            SERIE_COMPROBANTE: CONF.CONSTANTE.SERIE_GUIA.find(function (item) { return item.ID_SUCURSAL === CONF.PARAMETROS.USUARIO_SUCURSAL_SELECTED.ID_SUCURSAL }).SERIE,
            NUMERO_COMPROBANTE: "",
            VALIDA_NUMERO_GUIA: false,
            FECHA_EMISION: "",
            FECHA_TRASLADO: null,
            FECHA_INGRESO: null,
            ID_CLIENTE: "",
            CLIENTE_NOMBRE: "",
            PARTIDA_DIRECCION: CONF.PARAMETROS.USUARIO_SUCURSAL_SELECTED.DIRECCION,
            PARTIDA_UBIGEO: CONF.PARAMETROS.USUARIO_SUCURSAL_SELECTED.UBIGEO,
            LLEGADA_DIRECCION: "",
            LLEGADA_DEPARTAMENTO: "",
            LLEGADA_PROVINCIA: "",
            LLEGADA_UBIGEO: "",
            LLEGADA_UBIGEO_TEMP: "",
            TRANSPORTE_PLACA: null,
            TRANSPORTE_LICENCIA: null,
            TRANSPORTE_CERTIFICADO: null,
            TRANSPORTE_RUC: null,
            TRANSPORTE_NOMBRE:null,
            PESO: null,
            BULTOS: null,
            OBSERVACIONES: null,
            ID_TRASLADO_SALIDA: null,
            ID_VENTA: null,
            ID_PEDIDO: "",
            ID_TIPO_COMPROBANTE_VENTA: "",
            SERIE_COMPROBANTE_VENTA: "",
            NUMERO_COMPROBANTE_VENTA: "",
            //TOTAL_VENTA: 0,
            //ID_UNIDAD_MEDIDA_PREF: "",
            VALIDA_NUMERO_VENTA: false,
            ID_TRASLADO_ESTADO: "",
            IMAGEN: null,
            IMAGEN_BASE64: "",
            ESTADO: "",
            ELIMINAR_SUSTENTO:""
        }));
    };

    //ARRAYS Y MAESTROS
    self.MotivoTraslado = ko.observableArray([]);
    self.SucursalTraslado = ko.observableArray([]);
    self.ClienteListar = ko.observableArray([]);
    self.TipoDocumento = ko.observableArray([]);
    self.PedidoDetalle = ko.observableArray([]);

    //ubigeo salida
    self.Departamentos = ko.observableArray([]);
    self.DepartamentosSalida = ko.observableArray([]);
    self.ProvinciasSalida = ko.observableArray([]);
    self.DistritosSalida = ko.observableArray([]);

    //LISTAR
    self.Grilla().PaginationListar = function () {
        
        self.Grilla().Data([]);
        AjaxRequest({
            url: '/Almacen/Salida/SalidaListarPaginado',
            progress: true,
            data: {
                Data: {
                    ID_SUCURSAL: CONF.PARAMETROS.USUARIO_SUCURSAL_SELECTED.ID_SUCURSAL,
                    FILTRO: $("#txtFiltro").val() == "" ? null : $("#txtFiltro").val(),
                    FECHA_FILTRO: ($("#txtFechaFiltro").val() == undefined || $("#txtFechaFiltro").val() == "") ? null : $("#txtFechaFiltro").val().trim()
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
    self.MotivoTrasladoListar = function () {
        var motivo = [{
            VALOR_ENUMERADO: CONF.CONSTANTE.ID_MOTIVO_TRASLADO.VENTA,
            TEXTO_ENUMERADO: "VENTA"

        }, {
            VALOR_ENUMERADO: CONF.CONSTANTE.ID_MOTIVO_TRASLADO.TRASLADO_MISMA_EMPRESA,
            TEXTO_ENUMERADO: "TRASLADO MISMA EMPRESA"

        }];
        self.MotivoTraslado(motivo);
    };
    self.SucursalListar = function () {
        self.SucursalTraslado([]);
        AjaxRequest({
            url: '/Mantenimiento/Sucursal/ListarPaginado',
            progress: true,
            data: {
                Data: {
                    RAZON_SOCIAL: ""
                },
                pageNumber: 1,
                pageSize: 1000
            },
            success: function (response) {
                var data = response.Data.filter(function (item) { return item.ID_SUCURSAL != CONF.PARAMETROS.USUARIO_SUCURSAL_SELECTED.ID_SUCURSAL });
                self.SucursalTraslado(data);

            }
        });
    }
    self.DepartamentoListar = function () {

        self.Departamentos([]);
        AjaxRequest({
            url: '/Ventas/Venta/ListarDepartamentos',
            success: function (response) {
                self.Departamentos(response);
            }
        });

    };
    self.ProvinciaListar = function (lista, ubigeo) {

        var dfd = jQuery.Deferred();

        lista([]);
        AjaxRequest({
            url: '/Ventas/Venta/ListarProvincias',
            data: {
                UBIGEO: ubigeo
            },
            success: function (response) {
                $.each(response, function (i, v) {
                    lista.push(v);
                });

                dfd.resolve();

            }
        });

        return dfd.promise();

    };
    self.DistritoListar = function (lista, ubigeo) {

        var dfd = jQuery.Deferred();

        lista([]);
        AjaxRequest({
            url: '/Ventas/Venta/ListarDistritos',
            data: {
                UBIGEO: ubigeo
            },
            success: function (response) {
                $.each(response, function (i, v) {
                    lista.push(v);
                });
                dfd.resolve();

            }
        });
        return dfd.promise();
    };
    self.TipoDocumentoListar = function () {

        self.TipoDocumento([]);
        AjaxRequest({
            url: '/Mantenimiento/Enumerado/Listar',
            data: { CODIGO_ENUMERADO: "ID_TIPO_DOCUMENTO" },

            success: function (response) {
                self.TipoDocumento(response);
                //$.each(response, function (i, v) {
                //    if (v.VALOR_ENUMERADO !== "0")
                //        self.TipoDocumento.push(v);
                //});

            }
        });

    };
    //EVENTOS
    self.SucursalTrasladoChange = function (data, event) {
        
        var sucursalSelected = self.SucursalTraslado().find(function (item) {
            return item.ID_SUCURSAL == event.currentTarget.value;
        });

        if (sucursalSelected != undefined) {
            self.Salida().LLEGADA_DIRECCION(sucursalSelected.DIRECCION);
            self.Salida().LLEGADA_UBIGEO_TEMP(sucursalSelected.UBIGEO);
        }
        self.SetUbigeoSalida();
    }
    self.DepartamentosChange = function (vm, event) {

        self.ProvinciaListar(self.ProvinciasSalida, self.Salida().LLEGADA_DEPARTAMENTO());
    }
    self.ProvinciasChange = function (vm, event) {

        self.DistritoListar(self.DistritosSalida, self.Salida().LLEGADA_PROVINCIA());
    }
    self.SetUbigeoSalida = function () {

        if (self.Salida().LLEGADA_UBIGEO_TEMP() != null && self.Salida().LLEGADA_UBIGEO_TEMP() != "") {
            self.UbigeoDeaful = {
                DEPARTAMENTO: self.Salida().LLEGADA_UBIGEO_TEMP().substring(0, 2) + "0000",
                PROVINCIA: self.Salida().LLEGADA_UBIGEO_TEMP().substring(0, 4) + "00",
                DISTRITO: self.Salida().LLEGADA_UBIGEO_TEMP()
            }
        } else {
            self.UbigeoDeaful = {
                DEPARTAMENTO: "160000",
                PROVINCIA: "160100",
                DISTRITO: "160101"
            }
        }

        self.Salida().LLEGADA_DEPARTAMENTO(self.UbigeoDeaful.DEPARTAMENTO);
        $.when(self.ProvinciaListar(self.ProvinciasSalida, self.Salida().LLEGADA_DEPARTAMENTO()))
        .then(function (response) {

            self.Salida().LLEGADA_PROVINCIA(self.UbigeoDeaful.PROVINCIA);

            $.when(self.DistritoListar(self.DistritosSalida, self.Salida().LLEGADA_PROVINCIA()))
            .then(function (response) {

                self.Salida().LLEGADA_UBIGEO(self.UbigeoDeaful.DISTRITO);
            });
        });


    }
    self.fnClienteAutoComplete = function () {
        var $txtClienteAutoComplete = $("#txtClienteAutoComplete");
        $txtClienteAutoComplete.autocomplete({
            source: function (request, response) {

                AjaxRequest({
                    url: '/Ventas/Cliente/ListarAutoComplete',
                    async: false,
                    data: { NOMBRES: $txtClienteAutoComplete.val() },
                    success: function (response) {

                        if (response.length > 0) {
                            self.ClienteListar(response);
                        } else {
                            self.ClienteListar([]);
                        }
                    }
                });

                if (self.ClienteListar().length > 0) {
                    response($.map(self.ClienteListar(), function (item) {
                        if (item.ID_TIPO_DOCUMENTO != CONF.CONSTANTE.TIPO_DOCUMENTO.RUC) {
                            return {
                                label: item.ID_TIPO_DOCUMENTO_NOMBRE + ":" + item.NUMERO_DOCUMENTO + " - " + item.NOMBRES + ", " + item.APELLIDO_PATERNO + " " + item.APELLIDO_MATERNO,
                                value: item.ID_PERSONA + "|" + item.ID_TIPO_DOCUMENTO + "|" + item.NUMERO_DOCUMENTO + "|" + item.NOMBRES + ", " + item.APELLIDO_PATERNO + " " + item.APELLIDO_MATERNO
                            };
                        } else {
                            return {
                                label: "RUC:" + item.NUMERO_DOCUMENTO + " - " + item.NOMBRES,
                                value: item.ID_PERSONA + "|" + item.ID_TIPO_DOCUMENTO + "|" + item.NUMERO_DOCUMENTO + "|" + item.NOMBRES
                            };
                        }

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
            select: function (event, ui) {//se ejecuta al seleccionar el item


                //$("label.error").hide();
                if (ui.item.value != '') {


                    $(this).val(ui.item.label);

                    var arrCliente = ui.item.value.split('|');
                    if (arrCliente.length > 1) {
                        self.Salida().ID_CLIENTE(arrCliente[0]);
                        //self.Venta().TIPO_DOCUMENTO_CLIENTE(arrCliente[1]);
                        //self.Venta().NUMERO_DOCUMENTO_CLIENTE(arrCliente[2]);
                        self.Salida().CLIENTE_NOMBRE(arrCliente[3]);
                    } else {
                        self.Salida().ID_CLIENTE("");
                        //self.Venta().TIPO_DOCUMENTO_CLIENTE("");
                        //self.Venta().NUMERO_DOCUMENTO_CLIENTE("");
                        self.Salida().CLIENTE_NOMBRE("");
                    }


                } else {
                    $(this).val("");

                    self.Salida().ID_CLIENTE("");
                    //self.Venta().TIPO_DOCUMENTO_CLIENTE("");
                    //self.Venta().NUMERO_DOCUMENTO_CLIENTE("");
                    self.Salida().CLIENTE_NOMBRE("");
                }

                //Desbloquear();
                return false;
            },
            response: function (event, ui) {

                $txtClienteAutoComplete.removeClass("ui-autocomplete-loading");
            },
            focus: function (event, ui) {//se ejecuta al mover el cursor sobre el item
                //$(this).val("[" + ui.item.value + "]-" + ui.item.label);
                $(this).val(ui.item.label);
                return false;
            },
            close: function (event, ui) {
                if (self.Salida().ID_CLIENTE() == "") {
                    $(this).val("");
                }

            },
            appendTo: "#divMantenimiento"//creo q esto es cuando esta en un popup
        });
    }
    self.fnValidaNumeroGuia = function () {
        $("#txtSerieNumero-error").hide();
        self.Salida().VALIDA_NUMERO_GUIA(false);
        
        if (self.Salida().SERIE_COMPROBANTE() != "" && self.Salida().NUMERO_COMPROBANTE() != "") {
            self.Salida().NUMERO_COMPROBANTE(("000000" + self.Salida().NUMERO_COMPROBANTE()).substr(-6, 6));
            AjaxRequest({
                url: '/Almacen/Salida/ValidaNumeroGuia',
                data: {
                    ID_SUCURSAL: CONF.PARAMETROS.USUARIO_SUCURSAL_SELECTED.ID_SUCURSAL,
                    ID_TRASLADO: self.Salida().ID_TRASLADO(),
                    SERIE_COMPROBANTE: self.Salida().SERIE_COMPROBANTE(),
                    NUMERO_COMPROBANTE: self.Salida().NUMERO_COMPROBANTE()
                },
                success: function (response) {

                    if (response) {
                        self.Salida().VALIDA_NUMERO_GUIA(true);
                    } else {
                        $("#txtSerieNumero-error").text("El número de guía ya se ha registrado");
                        $("#txtSerieNumero-error").show();
                    }

                }
            });
        }


    }
    self.fnValidaNumeroVenta = function () {
        $("#txtNumeroVenta-error").hide();
        self.Salida().VALIDA_NUMERO_VENTA(false);
        self.Salida().ID_VENTA("");
        self.Salida().ID_PEDIDO("");
        self.Salida().ID_TIPO_COMPROBANTE_VENTA("");
        self.Salida().ID_CLIENTE("");
        self.Salida().CLIENTE_NOMBRE("");
        self.Salida().LLEGADA_DIRECCION("");
        self.PedidoDetalle([]);

        if (self.Salida().SERIE_COMPROBANTE_VENTA() != "" && self.Salida().NUMERO_COMPROBANTE_VENTA() != "") {
            self.Salida().NUMERO_COMPROBANTE_VENTA(("00000000" + self.Salida().NUMERO_COMPROBANTE_VENTA()).substr(-8,8));
            AjaxRequest({
                url: '/Almacen/Salida/ValidaNumeroVenta',
                data: {
                    ID_SUCURSAL: CONF.PARAMETROS.USUARIO_SUCURSAL_SELECTED.ID_SUCURSAL,
                    ID_TRASLADO: self.Salida().ID_TRASLADO(),
                    SERIE_COMPROBANTE: self.Salida().SERIE_COMPROBANTE_VENTA(),
                    NUMERO_COMPROBANTE: self.Salida().NUMERO_COMPROBANTE_VENTA()
                },
                success: function (response) {

                    if (response != null && response.ID_VENTA!=null) {
                        self.Salida().VALIDA_NUMERO_VENTA(true);
                        self.Salida().ID_VENTA(response.ID_VENTA);
                        self.Salida().ID_PEDIDO(response.ID_PEDIDO);
                        self.Salida().ID_TIPO_COMPROBANTE_VENTA(response.ID_TIPO_COMPROBANTE_VENTA);
                        self.Salida().ID_CLIENTE(response.ID_CLIENTE);
                        self.Salida().CLIENTE_NOMBRE(response.CLIENTE_NOMBRE);
                        self.Salida().LLEGADA_DIRECCION(response.DIRECCION_CLIENTE);
                        self.Salida().LLEGADA_UBIGEO_TEMP(response.UBIGEO);
                        self.ObtenerPedidoVenta();
                        self.SetUbigeoSalida();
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
    self.fnNumeroVentaBlur = function () {
        self.Salida().VALIDA_NUMERO_VENTA(false);
        self.Salida().ID_VENTA("");
        self.Salida().ID_PEDIDO("");
        self.Salida().ID_TIPO_COMPROBANTE_VENTA("");
        self.Salida().ID_CLIENTE("");
        self.Salida().CLIENTE_NOMBRE("");
        self.Salida().LLEGADA_DIRECCION("");
        self.PedidoDetalle([]);

        self.Salida().NUMERO_COMPROBANTE_VENTA(("00000000" + self.Salida().NUMERO_COMPROBANTE_VENTA()).substr(-8, 8));
    }
    self.ObtenerPedidoVenta = function () {
        AjaxRequest({
            url: '/Ventas/Pedido/Dar',
            progress: true,
            data: { ID_PEDIDO: self.Salida().ID_PEDIDO() },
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
                        CANTIDAD_LIMITE: ko.observable(item.STOCK_TOTAL),//falta
                        //PRECIO_VENTA: ko.observable(item.PRECIO_VENTA), //ko.observable(item.PRECIO_VENTA_PUBLICO),//falta
                        //PRECIO_LIMITE: ko.observable(item.PRECIO_VENTA_DISTRIBUIDOR),//falta
                        //DESCUENTO: ko.observable(item.DESCUENTO),
                        //IMPUESTO: ko.observable(item.IMPUESTO),
                        //TOTAL_PRECIO_VENTA: ko.observable(parseFloat(item.PRECIO_VENTA) * parseInt(item.CANTIDAD)),
                        //CODIGO_UNIDAD_MEDIDA: ko.observable(item.CODIGO_UNIDAD_MEDIDA),
                        ID_UNIDAD_MEDIDA_PREF: ko.observable(item.ID_UNIDAD_MEDIDA_PREF),
                        //CODIGO_PRODUCTO_SUNAT: ko.observable(item.CODIGO_PRODUCTO_SUNAT),
                        //CODIGO_TRIBUTO_IGV: item.CODIGO_TRIBUTO_IGV
                    }
                    self.PedidoDetalle.push(articulo);

                    var tr = $("#tblArticulosAgregados tbody tr:last");
                    var txtCantidad = tr.find("input[name='CANTIDAD']");
                    txtCantidad.CantidadArticuloEvents();

                    var txtDetalle = tr.find("input[name='DETALLE']");
                    txtDetalle.Alfanumerico();

                });
            }
        });

    }
    self.CancelarComprobanteVenta = function () {
        self.Salida().VALIDA_NUMERO_VENTA(false);
        self.Salida().ID_VENTA(null);
        self.Salida().ID_PEDIDO("");
        self.Salida().ID_TIPO_COMPROBANTE_VENTA("");
        self.Salida().SERIE_COMPROBANTE_VENTA("");
        self.Salida().NUMERO_COMPROBANTE_VENTA("");
        self.Salida().ID_CLIENTE("");
        self.Salida().CLIENTE_NOMBRE("");
        self.Salida().LLEGADA_DIRECCION("");
        self.Salida().LLEGADA_UBIGEO_TEMP("");
        self.SetUbigeoSalida();
        self.PedidoDetalle([]);
    }
    self.PrintComprobanteVenta = function () {
        //TIPO DE VENTA
        var tipoComprobante = self.Salida().ID_TIPO_COMPROBANTE_VENTA();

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
            ID_VENTA: self.Salida().ID_VENTA()
        };

        PrintComprobantes("/Ventas/Venta/VentaElectronicaImprimir", parameters);

    }
    self.VentaManualImprimir = function () {

        var parameters = {
            ID_VENTA: self.Salida().ID_VENTA()
        };

        PrintComprobantes("/Ventas/Venta/VentaManualImprimir", parameters);

    }
    self.MotivoTrasladoChange = function () {
        self.CancelarComprobanteVenta();
    }
    //ACCIONES
    self.LimpiarDatos = function () {
        $("label.error").hide();

        self.SalidaDefault();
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

        self.LimpiarDatos();
        $("#divBandeja").hide();
        $("div.page-header").hide();
        $("#divMantenimiento").show();


    }
    self.ObtenerGuia = function (item) {
        
        self.LimpiarDatos();
        self.ObtenerSalida(item).then(function() {
            $("#divBandeja").hide();
            $("div.page-header").hide();
            $("#divMantenimiento").show();
        });


    };
    self.ObtenerSalida=function(salida) {
        var dfd = jQuery.Deferred();
        AjaxRequest({
            url: '/Almacen/Salida/SalidaDar',
            progress:true,
            data: {
                ID_TRASLADO: salida.ID_TRASLADO
            },
            success: function (response) {
                
                ko.mapping.fromJS(response, self.Salida());
                self.Salida().LLEGADA_UBIGEO_TEMP(response.LLEGADA_UBIGEO);
                self.SetUbigeoSalida();
                self.MODO_EDICION(self.Salida().ESTADO()==1 && !(self.Salida().ID_TRASLADO_ESTADO() == CONF.CONSTANTE.ID_TRASLADO_ESTADO.EN_RUTA));
                self.AgregarArticulosRegistrados(response.Detalle);
                
                dfd.resolve();

            }
        });
        return dfd.promise();
    }
    self.EliminarMotivo=function(item) {
        $("#txtObservacionEliminar").val("");
        self.SalidaDefault();
        ko.mapping.fromJS(item, self.Salida());
        
        $("#divEliminarSalida").ModalPopUp("show");
    }
    self.EliminarGuia = function (item) {
        
        if (item.ID_TRASLADO_ESTADO != CONF.CONSTANTE.ID_TRASLADO_ESTADO.EMITIDO) {
            
            self.SalidaDefault();
            ko.mapping.fromJS(item, self.Salida());

            $("#txtObservacionEliminar").val("");
            $("#divEliminarSalida").ModalPopUp("show");
        } else {
            MessageConfirm({
                message: "Está seguro de eliminar el registro?",
                fnOk: function () {

                    var request = item;

                    AjaxRequest({
                        url: "/Almacen/Salida/Delete",
                        progress:true,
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
        }
        
   

    };
    self.EliminarGuiaAceptar = function () {
        var valid = $("#frmEliminarSalida").valid();
        if (valid) {

            MessageConfirm({
                message: "<b>Está seguro eliminar la guía?</b>. Esta acción modificará el <b>stock</b> sólo para esta sucursal",
                fnOk: function () {
                    
                    var request = ko.mapping.toJS(self.Salida());
                    //request.ID_TRASLADO_ESTADO = CONF.CONSTANTE.ID_TRASLADO_ESTADO.EN_RUTA;

                   
                    AjaxRequest({
                        url: "/Almacen/Salida/Delete",
                        data: request,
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

                                $("#divEliminarSalida").ModalPopUp("hide");
                                MessageAlertNew({
                                    type: "success",
                                    message: "Se ha eliminado la guía con éxito."

                                });
                                self.Grilla().PaginationListar();

                               
                            }

                        }
                    });


                }
            });

        }
    }
    self.GuardarGuia = function () {
        
        var valid = self.ValidaRegistro();
        
        if (valid) {

            MessageConfirm({
                message: "Está seguro de guardar el registro?",
                fnOk: function () {
                    
                    var request = ko.mapping.toJS(self.Salida());
                    request.FECHA_EMISION = $("#txtFechaEmision").val();
                    request.ID_TRASLADO_ESTADO = CONF.CONSTANTE.ID_TRASLADO_ESTADO.EMITIDO;
                    var url = "/Almacen/Salida/Insert";
                    if (request.ID_TRASLADO !== null && request.ID_TRASLADO !== "")
                        url = "/Almacen/Salida/Update";

                    var detalle = ko.mapping.toJS(self.PedidoDetalle());
                    request.Detalle = detalle;

                    //var image = $("#fuImagen").fileUpload("getFile");
                    //if (image.file != null && image.base64) {
                    //    request.IMAGEN = image.base64; //request.IMAGEN_BASE64 = image.base64;
                    //}

                    AjaxRequest({
                        url: url,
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
                            }else {
                                MessageAlertNew({
                                    type: "success",
                                    message: "Se ha registrado con éxito."

                                });
                                self.Salida().ID_TRASLADO(response.ID_TRASLADO);
                                self.Salida().ID_TRASLADO_ESTADO(CONF.CONSTANTE.ID_TRASLADO_ESTADO.EMITIDO);
                                self.AgregarArticulosRegistrados(response.Detalle);
                            }
                            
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
    self.RegistrarSalida = function () {

        var valid = self.ValidaRegistro();

        if (valid) {
            $("#txtFechaSalida").val("");
            $("#txtObservacion").val("");
            $("#divRegistrarSalida").ModalPopUp("show");
        }
    };
    self.RegistrarSalidaAceptar=function() {
        var valid = $("#frmRegistrarSalida").valid();
        if (valid) {

            MessageConfirm({
                message: "Está seguro de registrar la salida?. Posterior usted no podrá modificar los datos",
                fnOk: function () {
                    
                    var request = ko.mapping.toJS(self.Salida());
                    request.FECHA_EMISION = $("#txtFechaEmision").val();
                    request.FECHA_TRASLADO = $("#txtFechaSalida").val();
                    request.ID_TRASLADO_ESTADO = CONF.CONSTANTE.ID_TRASLADO_ESTADO.EN_RUTA;

                    var url = "/Almacen/Salida/Insert";
                    if (request.ID_TRASLADO !== null && request.ID_TRASLADO !== "")
                        url = "/Almacen/Salida/Update";

                    var detalle = ko.mapping.toJS(self.PedidoDetalle());
                    request.Detalle = detalle;


                    AjaxRequest({
                        url: url,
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
                                
                                $("#divRegistrarSalida").ModalPopUp("hide");
                                MessageAlertNew({
                                    type: "success",
                                    message: "Se ha registrado con éxito."

                                });
                                self.Salida().ID_TRASLADO(response.ID_TRASLADO);
                                
                                self.Salida().ID_TRASLADO_SALIDA(response.ID_TRASLADO_SALIDA);
                                self.Salida().ID_TRASLADO_ESTADO(CONF.CONSTANTE.ID_TRASLADO_ESTADO.EN_RUTA);
                                self.Salida().FECHA_TRASLADO($("#txtFechaSalida").val());
                                self.MODO_EDICION(false);
                                self.AgregarArticulosRegistrados(response.Detalle);
                                self.Imprimir(response);
                                self.BuscarArticulos();
                            }

                        }
                    });


                }
            });

        }
    }
    self.RegistrarEntrega = function () {

        MessageConfirm({
            message: "Está seguro de registrar la entrega?",
            fnOk: function () {

                var request = ko.mapping.toJS(self.Salida());

                AjaxRequest({
                    url: "/Almacen/Salida/Entrega",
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
                                message: "Se ha registrado la entrega con éxito."

                            });
                            self.Grilla().PaginationListar();
                        }
                    }
                });


            }
        });
    };
    self.ValidaRegistro=function() {
        $(".error").hide();

        var validForm = $("#frmSalidaGeneral").valid();

        var validGuia = true;
        if ($("#txtSerieGuia").val().trim() === "" || $("#txtNumeroGuia").val().trim() === "") {
            validGuia = false;
            $("#txtSerieNumero-error").text("Ingrese el número de guía");
            $("#txtSerieNumero-error").show();
        } else {
            if ($("#txtSerieGuia").val().trim().length !== 3) {
                validGuia = false;
                $("#txtSerieNumero-error").text("La serie debe tener 3 dígitos");
                $("#txtSerieNumero-error").show();
            }
            if ($("#txtNumeroGuia").val().trim().length !== 6) {
                validGuia = false;
                $("#txtSerieNumero-error").text("El número debe tener 6 dígitos");
                $("#txtSerieNumero-error").show();
            }
        }

        var validVenta = true;
        if (self.Salida().ID_MOTIVO_TRASLADO() == CONF.CONSTANTE.ID_MOTIVO_TRASLADO.VENTA && self.Salida().ID_VENTA() === "") {
            validVenta = false;
            $("#txtNumeroVenta-error").text("Ingrese el comprobante de venta");
            $("#txtNumeroVenta-error").show();
        }

        var validTraslado = true;
        if (self.Salida().ID_MOTIVO_TRASLADO() == CONF.CONSTANTE.ID_MOTIVO_TRASLADO.TRASLADO_MISMA_EMPRESA) {
            var pedidoDetalle = ko.mapping.toJS(self.PedidoDetalle);
            var articuloInvalida = pedidoDetalle.filter(function(item) {
                return (item.CANTIDAD == null || item.CANTIDAD == ""); //|| (item.PRECIO_UNITARIO == null ||item.PRECIO_UNITARIO=="")
            });
            if (articuloInvalida.length > 0) {
                MessageAlertNew({ type: "warning", message: "Debe ingresar los datos de cantidad y costo unitario de los artículos." });
                validTraslado = false;
            }
            
        }

        var validDetalle = true;
        if (self.PedidoDetalle().length <= 0) {
            MessageAlert({ message: "Debe agregar al menos un articulo." });
            validDetalle = false;
        }

        return validGuia && validForm && validVenta && validDetalle && validTraslado;
    }
    self.Imprimir = function (item) {

        var parameters = {
            ID_TRASLADO: item.ID_TRASLADO
        };

        PrintComprobantes("/Almacen/Salida/GuiaRemisionImprimir", parameters);
    };
    self.ImprimirGuia = function () {

        var parameters = {
            ID_TRASLADO: self.Salida().ID_TRASLADO()
    };

        PrintComprobantes("/Almacen/Salida/GuiaRemisionImprimir", parameters);
    };

    //*****ARTICULOS******//
    self.ArticulosBusqueda = ko.observable(new PaginationGridViewModel({ pageSize: 5 }));
    self.ArticulosBusqueda().PaginationListar = function () {

        self.ArticulosBusqueda().Data([]);
        AjaxRequest({
            url: '/Ventas/Venta/ArticuloListarPaginado',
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
                self.ArticulosBusqueda().Data(response.Data);
            }
        });

    };
    self.BuscarArticulos = function () {
        self.ArticulosBusqueda().pageNumber(1);
        self.ArticulosBusqueda().PaginationListar();
    };
    self.AgregarArticulo = function (item, event) {

        var itemExiste = ko.utils.arrayFirst(self.PedidoDetalle(), function (itemAgregado) {
            return itemAgregado.ID_ARTICULO() == item.ID_ARTICULO && itemAgregado.CODIGO_TRIBUTO_IGV != CONF.CONSTANTE.CODIGO_TRIBUTO_IGV.GRATUITO;
        });

        if (itemExiste == null) {
            var articulo = {
               
                ID_TRASLADO: ko.observable(""),
                ID_ARTICULO: ko.observable(item.ID_ARTICULO),
                NOMBRE: ko.observable(item.NOMBRE),
                CODIGO: ko.observable(item.CODIGO),
                CANTIDAD: ko.observable(1),
                DETALLE: ko.observable(item.DESCRIPCION),
                CANTIDAD_LIMITE: ko.observable(item.STOCK_TOTAL),
                PRECIO_UNITARIO: ko.observable(item.PRECIO_COMPRA),
                ID_UNIDAD_MEDIDA_PREF: ko.observable(item.ID_UNIDAD_MEDIDA_PREF)
            }
            self.PedidoDetalle.push(articulo);


            var tr = $("#tblArticulosAgregados tbody tr:last");
            var txtCantidad = tr.find("input[name='CANTIDAD']");
            txtCantidad.CantidadArticuloEvents();

            var txtDetalle = tr.find("input[name='DETALLE']");
            txtDetalle.Alfanumerico();
        } else {
            MessageAlertNew({
                type: "warning",
                title: "Agregar artículo",
                message:"Ya se ha agregado el artículo a la lista"
            });
        }

    };
    self.EliminarArticulo = function (item) {
        self.PedidoDetalle.remove(item);

    }
    self.AgregarArticulosRegistrados = function (data) {
        
        self.PedidoDetalle([]);
        data.forEach(function (item) {

            var articulo = {
                ID_TRASLADO_DETALLE: item.ID_TRASLADO_DETALLE,
                ID_TRASLADO: item.ID_TRASLADO,
                ID_ARTICULO: ko.observable(item.ID_ARTICULO),
                NOMBRE: ko.observable(item.NOMBRE),
                CODIGO: ko.observable(item.CODIGO),
                CANTIDAD: ko.observable(item.CANTIDAD),
                DETALLE: ko.observable(item.DETALLE),
                CANTIDAD_LIMITE: ko.observable(item.STOCK_TOTAL),
                ID_UNIDAD_MEDIDA_PREF: ko.observable(item.ID_UNIDAD_MEDIDA_PREF),
                PRECIO_UNITARIO: ko.observable(item.PRECIO_UNITARIO)
            }
            
            self.PedidoDetalle.push(articulo);

            //self.CalculoTotalesArticulo(ko.mapping.fromJS(articulo));

            var tr = $("#tblArticulosAgregados tbody tr:last");
            var txtCantidad = tr.find("input[name='CANTIDAD']");
            txtCantidad.CantidadArticuloEvents();

            var txtPrecio = tr.find("input[name='PRECIO_UNITARIO']");
            txtPrecio.NumeroDecimal();

            var txtDetalle = tr.find("input[name='DETALLE']");
            txtDetalle.Alfanumerico();

        });
    }

    //******INIT********//

    self.Init = function () {
        self.SalidaDefault();
        self.MotivoTrasladoListar();
        self.SucursalListar();
        self.DepartamentoListar();
        self.TipoDocumentoListar();
        self.BuscarArticulos();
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

        }


    });

    $(this).on("blur", function (e) {

        var item = ko.contextFor(this).$data;
        var cantidad = e.currentTarget.value == '' ? 0 : parseInt(item.CANTIDAD());
        if (cantidad <= 0) {
            item.CANTIDAD(1);
        }


    });

};