(function () {
    fnLoadPartialView();
})();
var _ingresoVM = new ingresoVM();

$(document).ready(function () {

    ko.applyBindings(_ingresoVM, document.getElementById("divIngreso"));
    _ingresoVM.Buscar();

});

function ingresoVM() {
    var self = this;
    self.pageSize = 10;

    self.MODO_EDICION = ko.observable(false);
    self.Grilla = ko.observable(new PaginationGridViewModel());
    self.Ingreso = ko.observable({});
    self.IngresoTemp = {};
    self.IngresoDetalleTemp = [];
    self.IngresoDefault = function () {
        self.MODO_EDICION(false);
        self.Ingreso(ko.mapping.fromJS({
            ID_TRASLADO: "",
            ID_SUCURSAL: CONF.PARAMETROS.USUARIO_SUCURSAL_SELECTED.ID_SUCURSAL,
            ID_TIPO_TRASLADO: CONF.CONSTANTE.ID_TIPO_TRASLADO.SALIDA,
            ID_MODALIDAD_TRASLADO: CONF.CONSTANTE.ID_MODALIDAD_TRASLADO.TRANSPORTE_PRIVADO,
            ID_TIPO_COMPROBANTE_TRASLADO: CONF.CONSTANTE.ID_TIPO_COMPROBANTE_TRASLADO.GUIA_REMISION_REMITENTE,
            ID_MOTIVO_TRASLADO: "",
            ID_MOTIVO_TRASLADO_DESC:"",
            SERIE_COMPROBANTE: "",
            NUMERO_COMPROBANTE: "",
            VALIDA_NUMERO_GUIA: false,
            FECHA_EMISION: "",
            FECHA_TRASLADO: null,
            FECHA_INGRESO: null,
            PARTIDA_SUCURSAL:"",
            PARTIDA_DIRECCION: "",
            PARTIDA_UBIGEO: "",
            ID_CLIENTE: "",
            CLIENTE_NOMBRE: "",
            LLEGADA_DIRECCION: "",
            LLEGADA_DEPARTAMENTO: "",
            LLEGADA_PROVINCIA: "",
            LLEGADA_UBIGEO: "",
            LLEGADA_UBIGEO_TEMP: "",
            TRANSPORTE_PLACA: null,
            TRANSPORTE_LICENCIA: null,
            TRANSPORTE_CERTIFICADO: null,
            TRANSPORTE_RUC: null,
            TRANSPORTE_NOMBRE: null,
            PESO: null,
            BULTOS: null,
            OBSERVACIONES: null,
            ID_TRASLADO_SALIDA: null,
           
            ID_TRASLADO_ESTADO: "",
            IMAGEN: null,
            IMAGEN_BASE64: "",
            ESTADO: "",
        ELIMINAR_SUSTENTO:""
        }));
    };

    //ARRAYS Y MAESTROS
    self.IngresoDetalle = ko.observableArray([]);

    //LISTAR
    self.Grilla().PaginationListar = function () {
        
        self.Grilla().Data([]);
        AjaxRequest({
            url: '/Almacen/Ingreso/IngresoListarPaginado',
            progress: true,
            data: {
                Data: {
                    ID_SUCURSAL: CONF.PARAMETROS.USUARIO_SUCURSAL_SELECTED.ID_SUCURSAL,
                    FILTRO: $("#txtFiltro").val() == "" ? null : $("#txtFiltro").val(),
                    FECHA_FILTRO: ($("#txtFechaFiltro").val() == undefined || $("#txtFechaFiltro").val() == "") ? null : $("#txtFechaFiltro").val().trim()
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
    
    //ACCIONES
    self.LimpiarDatos = function () {

        self.IngresoDefault();
        self.IngresoDetalle([]);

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
        self.ObtenerIngreso(item).then(function() {
            $("#divBandeja").hide();
            $("div.page-header").hide();
            $("#divMantenimiento").show();
        });


    };
    self.ObtenerIngreso=function(ingreso) {
        var dfd = jQuery.Deferred();
        AjaxRequest({
            url: '/Almacen/Ingreso/IngresoDar',
            progress:true,
            data: {
                ID_TRASLADO: ingreso.ID_TRASLADO
            },
            success: function (response) {
                
                ko.mapping.fromJS(response, self.Ingreso());
                //self.Ingreso().LLEGADA_UBIGEO_TEMP(response.LLEGADA_UBIGEO);
                //self.SetUbigeoIngreso();
                //self.MODO_EDICION(!(self.Ingreso().ID_TRASLADO_ESTADO()==CONF.CONSTANTE.ID_TRASLADO_ESTADO.EN_RUTA));
                self.AgregarArticulosRegistrados(response.Detalle);
                
                dfd.resolve();

            }
        });
        return dfd.promise();
    }
    self.EliminarMotivo = function (item) {
        $("#txtObservacionEliminar").val("");
        self.IngresoDefault();
        ko.mapping.fromJS(item, self.Ingreso());

        $("#divEliminarIngreso").ModalPopUp("show");
    }
    self.EliminarGuia = function (item) {

        self.IngresoDefault();
        ko.mapping.fromJS(item, self.Ingreso());

        $("#txtObservacionEliminar").val("");
        $("#divEliminarIngreso").ModalPopUp("show");

        //MessageConfirm({
        //    message: "Está seguro de elininar el registro?",
        //    fnOk: function () {

        //        var request = item;

        //        AjaxRequest({
        //            url: "/Almacen/Ingreso/Delete",
        //            data: request,
        //            success: function (response) {

                        
        //                if (response.StateResult != undefined && !response.StateResult) {
        //                    if (response.Messages.length > 0) {
        //                        response.Messages.forEach(function (msg) {
        //                            MessageAlertNew({
        //                                type: "error",
        //                                message: msg

        //                            });
        //                        });
        //                    }
        //                } else {
        //                    MessageAlertNew({
        //                        type: "success",
        //                        message: "Se ha eliminado el registro."

        //                    });
        //                    self.Grilla().PaginationListar();
        //                }
        //            }
        //        });


        //    }
        //});

    };
    self.EliminarGuiaAceptar = function () {
        var valid = $("#frmEliminarIngreso").valid();
        if (valid) {

            var msg = "Está seguro de elininar el registro?";
            if (self.Ingreso().ID_TRASLADO_ESTADO() != CONF.CONSTANTE.ID_TRASLADO_ESTADO.EN_RUTA) {
                msg = "<b>Está seguro eliminar la guía?</b>. Esta acción modificará el <b>stock</b> sólo para esta sucursal";
            }

            MessageConfirm({
                message: msg,
                fnOk: function () {

                    var request = ko.mapping.toJS(self.Ingreso());

                    AjaxRequest({
                        url: "/Almacen/Ingreso/Delete",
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

                                $("#divEliminarIngreso").ModalPopUp("hide");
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
    self.ObservarIngreso = function () {
        self.IngresoTemp = ko.mapping.toJS(self.Ingreso);
        self.IngresoDetalleTemp = ko.mapping.toJS(self.IngresoDetalle);
        
        self.MODO_EDICION(true);

    };
    self.CancelarObservar = function () {
        self.Ingreso().PESO(self.IngresoTemp.PESO);
        self.Ingreso().BULTOS(self.IngresoTemp.BULTOS);
        self.Ingreso().OBSERVACIONES(self.IngresoTemp.OBSERVACIONES);
        self.AgregarArticulosRegistrados(self.IngresoDetalleTemp);
        self.MODO_EDICION(false);

    };
    self.RecibirConforme = function () {
        var valid = true;
        if (self.MODO_EDICION()) {
            valid = self.ValidaRegistro();
        }
        if (valid) {
            $("#txtFechaIngreso").val("");
            $("#divRegistrarIngreso").ModalPopUp("show");
        }
        
    };
    self.RecibirAceptar = function () {
        var valid = $("#frmRegistrarIngreso").valid();
        if (valid) {

            MessageConfirm({
                message: "Está seguro de registrar el ingreso?. Posterior usted no podrá modificar los datos",
                fnOk: function () {
                    
                    var request = ko.mapping.toJS(self.Ingreso());
                    request.FECHA_INGRESO = $("#txtFechaIngreso").val();
                    request.ID_TRASLADO_ESTADO = self.MODO_EDICION() ? CONF.CONSTANTE.ID_TRASLADO_ESTADO.RECIBIDO_OBSERVADO : CONF.CONSTANTE.ID_TRASLADO_ESTADO.RECIBIDO_CONFORME;

                    //var url = "/Almacen/Ingreso/Insert";
                    //if (request.ID_TRASLADO !== "")
                    var url = "/Almacen/Ingreso/Update";

                    var detalle = ko.mapping.toJS(self.IngresoDetalle());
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
                                $("#divRegistrarIngreso").ModalPopUp("hide");
                                MessageAlertNew({
                                    type: "success",
                                    message: "Se ha registrado con éxito."

                                });
                                //self.Ingreso().ID_TRASLADO_SALIDA(response.ID_TRASLADO_SALIDA);
                                self.Ingreso().ID_TRASLADO_ESTADO(request.ID_TRASLADO_ESTADO);
                                self.Ingreso().FECHA_INGRESO(request.FECHA_INGRESO);
                                self.MODO_EDICION(false);
                                self.AgregarArticulosRegistrados(response.Detalle);
                                //self.BuscarArticulos();
                            }

                        }
                    });


                }
            });

        }
    }
    self.ValidaRegistro=function() {
        $(".error").hide();

       // var validForm = $("#frmIngresoGeneral").valid();

       
        var validDetalle = true;
        if (self.IngresoDetalle().length <= 0) {
            MessageAlert({ message: "Debe agregar al menos un articulo." });
            validDetalle = false;
        }

        return validDetalle;
    }
    self.Imprimir = function (item) {

        var parameters = {
            ID_TRASLADO: item.ID_TRASLADO_SALIDA
        };

        PrintComprobantes("/Almacen/Ingreso/GuiaRemisionImprimir", parameters);
    };

    //*****ARTICULOS******//
    self.AgregarArticulosRegistrados = function (data) {
        self.IngresoDetalle([]);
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
            
            self.IngresoDetalle.push(articulo);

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
        self.IngresoDefault();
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