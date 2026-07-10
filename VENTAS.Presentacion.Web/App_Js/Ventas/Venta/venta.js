(function () {
    fnLoadPartialView();
})();

var _VentaVM = new VentaVM();
_VentaVM.VentaDefault();
_VentaVM.ClienteDefault();

$(document).ready(function () {

    _VentaVM.BuscarArticulos();
    _VentaVM.ComprobantesListar();
    _VentaVM.TipoVentaListar();
    _VentaVM.TipoDocumentoListar();

    _VentaVM.EmpleadosListar();
    _VentaVM.DepartamentoListar();
    _VentaVM.TipoFormaPagoListar();
    _VentaVM.BancosListar();



});
//Generar Venta

function VentaVM() {
    var self = this;
    self.UbigeoDeaful = {
        DEPARTAMENTO: "160000",
        PROVINCIA: "160100",
        DISTRITO: "160101"
    }
    self.MODO_EDICION = ko.observable(true);
    self.TipoRegistro = "";
    self.VentaGenerada = ko.observable(false);
    self.Grilla = ko.observable(new PaginationGridViewModel());

    self.Comprobantes = ko.observableArray([]);
    self.TipoVenta = ko.observableArray([]);
    self.TipoDocumento = ko.observableArray([]);
    self.Sexo = ko.observableArray([]);
    self.Vendedores = ko.observableArray([]);
    self.TipoFormaPago = ko.observableArray([]);
    self.GrillaFormaPago = ko.observableArray();
    self.Bancos = ko.observableArray([]);
    self.GrillaFormaPagoDefault = function () {
        self.GrillaFormaPago([ko.mapping.fromJS({
            ID_TIPO_FORMA_PAGO: CONF.CONSTANTE.ID_TIPO_FORMA_PAGO.EFECTIVO,
            ID_TIPO_TARJETA_PAGO: null,
            ID_BANCO: null,
            NRO_TARJETA: null,
            NRO_PAGO: null,
            FECHA: moment().format('DD/MM/YYYY'),
            MONTO: 0//parseFloat(self.ImporteRecibido()) > parseFloat(self.TotalPagar()) ? parseFloat(self.TotalPagar()) : parseFloat(self.ImporteRecibido())
        })]);

        var tr = $("#tblFormaPago tbody tr:last");
        var txtMontoPago = tr.find("input[name='txtMontoPago']");
        txtMontoPago.ImporteRecibidoEvents();

    };
    //Ubigeo Venta
    self.Departamentos = ko.observableArray([]);
    self.DepartamentosVenta = ko.observableArray([]);
    self.ProvinciasVenta = ko.observableArray([]);
    self.DistritosVenta = ko.observableArray([]);

    //Ubigeo Pedido
    self.DepartamentosPedido = ko.observableArray([]);
    self.ProvinciasPedido = ko.observableArray([]);
    self.DistritosPedido = ko.observableArray([]);

    self.SubTotal = ko.observable(0.0);
    self.Impuesto = ko.observable(0.0);
    self.Descuento = ko.observable(0.0);
    self.TotalPagar = ko.observable(0.0);
    self.ImporteRecibido = ko.observable(0.0);
    self.Devolucion = ko.observable(0.0);

    self.ArticulosBusqueda = ko.observable(new PaginationGridViewModel({ pageSize: 5 }));


    self.Venta = ko.observable({});
    self.Pedido = ko.observable({});
    self.PedidoDetalle = ko.observableArray([]);
    self.VentaDefault = function () {

        self.Venta({
            ID_INSERT: GetRandonId(CONF.PARAMETROS.USUARIO_SUCURSAL_SELECTED.ID_SUCURSAL),
            ID_VENTA: ko.observable(""),
            ID_PEDIDO: ko.observable(""),
            ID_SUCURSAL: ko.observable(CONF.PARAMETROS.USUARIO_SUCURSAL_SELECTED.ID_SUCURSAL),
            ID_TIPO_VENTA: ko.observable(CONF.CONSTANTE.ID_TIPO_VENTA.CONTADO),
            ID_TIPO_COMPROBANTE_VENTA: ko.observable(CONF.CONSTANTE.ID_TIPO_COMPROBANTE_VENTA.BOLETA_ELECTRONICA),
            SERIE_COMPROBANTE: ko.observable(""),
            NUMERO_COMPROBANTE: ko.observable(""),
            FECHA_VENTA: ko.observable(moment().format('DD/MM/YYYY')),
            IMPUESTO: ko.observable(),
            TOTAL_VENTA: ko.observable(),
            TOTAL_PAGADO: ko.observable(),
            DEVOLUCION: ko.observable(),
            DESCUENTO: ko.observable(),
            ESTADO: ko.observable(),
            ESTADO_NOMBRE: ko.observable(""),
            ID_FLUJO_CAJA: ko.observable(""),
            TIPO_DOCUMENTO_CLIENTE: ko.observable(""),
            NUMERO_DOCUMENTO_CLIENTE: ko.observable(""),
            ID_EMPLEADO_SUCURSAL: ko.observable(""),
            EMPLEADO_SUCURSAL_NOMBRE: ko.observable(""),
            DEPARTAMENTO: ko.observable(""),
            PROVINCIA: ko.observable(""),
            UBIGEO: ko.observable(""),
            UBIGEO_NOMBRE: ko.observable(""),
            RUC_SUCURSAL: CONF.PARAMETROS.USUARIO_SUCURSAL_SELECTED.RUC,
            TIPO_MONEDA: ko.observable("PEN"),
            PORCENTAJE_IGV: (CONF.PARAMETROS.USUARIO_SUCURSAL_SELECTED.IMPUESTO > 0 ? (CONF.PARAMETROS.USUARIO_SUCURSAL_SELECTED.IMPUESTO / 100) : 0),
            ID_TIPO_FORMA_PAGO: ko.observable("1"),
            ID_BANCO: ko.observable(null),
            COD_LOCAL_EMISOR: CONF.CONSTANTE.SERIE_GUIA.find(function (item) { return item.ID_SUCURSAL === CONF.PARAMETROS.USUARIO_SUCURSAL_SELECTED.ID_SUCURSAL }).COD_LOCAL_EMISOR
        });

        self.Pedido({
            ID_INSERT: GetRandonId(CONF.PARAMETROS.USUARIO_SUCURSAL_SELECTED.ID_SUCURSAL),
            ID_PEDIDO: ko.observable(""),
            ID_VENTA: ko.observable(""),
            ID_CLIENTE: ko.observable(""),
            CLIENTE_NOMBRE: ko.observable(""),
            CLIENTE_NOMBRE_SIMPLE: ko.observable(""),
            ID_EMPLEADO_SUCURSAL: ko.observable(""),
            EMPLEADO_SUCURSAL_NOMBRE: ko.observable(""),
            ID_SUCURSAL: ko.observable(CONF.PARAMETROS.USUARIO_SUCURSAL_SELECTED.ID_SUCURSAL),
            NUMERO_PEDIDO: ko.observable(""),
            ID_TIPO_PEDIDO: ko.observable(""),
            FECHA_PEDIDO: ko.observable(moment().format('DD/MM/YYYY')),
            PRECIO_VENTA: ko.observable(),
            IMPUESTO: ko.observable(),
            ESTADO_PEDIDO: ko.observable(),
            DEPARTAMENTO: ko.observable(""),
            PROVINCIA: ko.observable(""),
            UBIGEO: ko.observable(""),
            UBIGEO_TEMP: ko.observable(""),
            UBIGEO_NOMBRE: ko.observable(""),
            ESTADO: ko.observable(),
            ESTADO_NOMBRE: ko.observable(""),
            TIPO_DOCUMENTO_CLIENTE: ko.observable(""),
            NUMERO_DOCUMENTO_CLIENTE: ko.observable(""),
            ID_TIPO_VENTA: ko.observable(CONF.CONSTANTE.ID_TIPO_VENTA.CONTADO),
            ID_TIPO_COMPROBANTE_VENTA: ko.observable(""),
            ID_CLIENTE_DOMICILIO: ko.observable(null),
            DIRECCION_CLIENTE: ko.observable(""),
            DIAS_CREDITO: ko.observable(null)

        });
    };

    //LISTAR
    /***************************************************/
    self.Grilla().PaginationListar = function () {

        self.Grilla().Data([]);
        AjaxRequest({
            url: '/Ventas/Venta/ListarPaginado',
            progress: true,
            data: {
                Data: {
                    ID_SUCURSAL: CONF.PARAMETROS.USUARIO_SUCURSAL_SELECTED.ID_SUCURSAL,
                    NUMERO_PEDIDO: $("#txtNroPedidoFiltro").val() == "" ? null : $("#txtNroPedidoFiltro").val(),
                    FECHA_VENTA: ($("#txtFechaVentaFiltro").val() == undefined || $("#txtFechaVentaFiltro").val() == "") ? null : $("#txtFechaVentaFiltro").val().trim(),
                    PEDIDOS_PENDIENTES: $("#chkPedidoPendiente").prop("checked")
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
    self.ListaDiasCredito = ko.observableArray(CONF.CONSTANTE.DIAS_CREDITO);
    //LISTAR ARTICULOS Venta
    self.ArticulosVentaListar = function () {

        self.ArticulosSeleccionados([]);
        self.ArticulosVenta([]);
        //self.CantidadTotal(0);
        //self.PreciCompraTotal("S/.0.0");

        AjaxRequest({
            url: '/Compras/Venta/VentaDetalleListar',
            data: {
                ID_SUCURSAL: CONF.PARAMETROS.USUARIO_SUCURSAL_SELECTED.ID_SUCURSAL,
                ID_VENTA: self.Venta().ID_VENTA()

            },
            success: function (response) {

                var cantidadTotal = 0;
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
                        ID_VENTA_DETALLE: ko.observable(item.ID_VENTA_DETALLE),
                        ID_VENTA: ko.observable(item.ID_VENTA),
                        ID_ARTICULO: ko.observable(item.ID_ARTICULO),
                        NOMBRE: ko.observable(item.ARTICULO_NOMBRE), //ARTICULO_NOMBRE
                        CODIGO: ko.observable(item.ARTICULO_CODIGO), //ARTICULO_CODIGO
                        DESCRIPCION: ko.observable(item.ARTICULO_DESCRIPCION), //ARTICULO_DESCRIPCION
                        ID_ARTICULO_STOCK: ko.observable(item.ID_ARTICULO_STOCK),
                        STOCK_Venta: ko.observable(item.STOCK_Venta),
                        STOCK_ACTUAL: ko.observable(item.STOCK_ACTUAL),
                        STOCK_MINIMO: ko.observable(item.STOCK_MINIMO),
                        PRECIO_COMPRA: ko.observable(item.PRECIO_COMPRA),
                        PRECIO_VENTA_PUBLICO: ko.observable(item.PRECIO_VENTA_PUBLICO),
                        PRECIO_VENTA_DISTRIBUIDOR: ko.observable(item.PRECIO_VENTA_DISTRIBUIDOR),
                        TOTAL_PRECIO_COMPRA: ko.observable(item.TOTAL_PRECIO_COMPRA),
                        CODIGO_UNIDAD_MEDIDA: ko.observable("NIU"),
                        CODIGO_PRODUCTO_SUNAT: ko.observable(""),
                    };

                    self.ArticulosVenta.push(articulo);

                    //3.
                    cantidadTotal = cantidadTotal + item.STOCK_Venta;
                    precioTotal = precioTotal + item.TOTAL_PRECIO_COMPRA;

                });
                self.BuscarArticulos();
                //self.CantidadTotal(cantidadTotal);
                //self.PreciCompraTotal("S/." + formatoMilesDecimal(precioTotal));
                //self.Venta().TOTAL(precioTotal);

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

                var lista = response.filter(function (c) {
                    return c.VALOR_ENUMERADO == '2' || c.VALOR_ENUMERADO == '3' || c.VALOR_ENUMERADO == '4' || c.VALOR_ENUMERADO == '5';
                });
                $.each(lista, function (i, v) {
                    self.Comprobantes.push(v);
                });

            }
        });

    };
    //COMPROBANTES LISTAR
    self.TipoVentaListar = function () {

        self.TipoVenta([]);
        AjaxRequest({
            url: '/Mantenimiento/Enumerado/Listar',
            data: { CODIGO_ENUMERADO: "ID_TIPO_VENTA" },

            success: function (response) {
                $.each(response, function (i, v) {
                    self.TipoVenta.push(v);
                });

            }
        });

    };
    //TIPO DOCUMENTO
    self.TipoDocumentoListar = function () {

        self.TipoDocumento([]);
        AjaxRequest({
            url: '/Mantenimiento/Enumerado/Listar',
            data: { CODIGO_ENUMERADO: "ID_TIPO_DOCUMENTO" },

            success: function (response) {
                $.each(response, function (i, v) {
                    if (v.VALOR_ENUMERADO !== "0")
                        self.TipoDocumento.push(v);
                });

            }
        });

    };
    //SEXO
    self.SexoListar = function () {

        self.Sexo([]);
        AjaxRequest({
            url: '/Mantenimiento/Enumerado/Listar',
            data: { CODIGO_ENUMERADO: "SEXO" },

            success: function (response) {
                $.each(response, function (i, v) {
                    self.Sexo.push(v);
                });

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
    //DEPARTAMENTO
    self.DepartamentoListar = function () {

        self.Departamentos([]);
        //AjaxRequest({
        //    url: '/Ventas/Venta/ListarDepartamentos',
        //    success: function (response) {
        //        $.each(response, function (i, v) {
        //            self.Departamentos().push(v);
        //        });

        //    }
        //});
        $.each(CONF.CONSTANTE.DEPARTAMENTOS, function (i, v) {
            self.Departamentos.push(v);
        });

    };
    //PROVINCIA
    self.ProvinciaListar = function (lista, ubigeo) {

        var dfd = jQuery.Deferred();

        lista([]);
        //AjaxRequest({
        //    url: '/Ventas/Venta/ListarProvincias',
        //    data: {
        //        UBIGEO: ubigeo
        //    },
        //    success: function (response) {
        //        $.each(response, function (i, v) {
        //            lista.push(v);
        //        });

        //        dfd.resolve();

        //    }
        //});
        var provinciasFilter = CONF.CONSTANTE.PROVINCIAS.filter(x=>x.DEPARTAMENTO === ubigeo);
        $.each(provinciasFilter, function (i, v) {
            lista.push(v);
        });
        dfd.resolve();
        return dfd.promise();

    };
    //DISTRITO
    self.DistritoListar = function (lista, ubigeo) {

        var dfd = jQuery.Deferred();

        lista([]);
        //AjaxRequest({
        //    url: '/Ventas/Venta/ListarDistritos',
        //    data: {
        //        UBIGEO: ubigeo
        //    },
        //    success: function (response) {
        //        $.each(response, function (i, v) {
        //            lista.push(v);
        //        });
        //        dfd.resolve();

        //    }
        //});
        var distritosFilter = CONF.CONSTANTE.DISTRITOS.filter(x=>x.PROVINCIA === ubigeo);
        $.each(distritosFilter, function (i, v) {
            lista.push(v);
        });
        dfd.resolve();
        return dfd.promise();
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

    //Ubigeo Venta
    self.DepartamentosVentaChange = function (vm, event) {

        self.ProvinciaListar(self.ProvinciasVenta, self.Venta().DEPARTAMENTO());
    }
    self.ProvinciasVentaChange = function (vm, event) {

        self.DistritoListar(self.DistritosVenta, self.Venta().PROVINCIA());
    }
    self.SetDeafultUbigeoVenta = function () {

        if (self.Pedido().UBIGEO_TEMP() != null && self.Pedido().UBIGEO_TEMP() != "") {
            self.UbigeoDeaful = {
                DEPARTAMENTO: self.Pedido().UBIGEO_TEMP().substring(0, 2) + "0000",
                PROVINCIA: self.Pedido().UBIGEO_TEMP().substring(0, 4) + "00",
                DISTRITO: self.Pedido().UBIGEO_TEMP()
            }
        } else {
            self.UbigeoDeaful = {
                DEPARTAMENTO: "160000",
                PROVINCIA: "160100",
                DISTRITO: "160101",
            }
        }
        //self.Pedido().DEPARTAMENTO(self.UbigeoDeaful.DEPARTAMENTO);
        self.Venta().DEPARTAMENTO(self.UbigeoDeaful.DEPARTAMENTO);
        $.when(self.ProvinciaListar(self.ProvinciasVenta, self.Venta().DEPARTAMENTO()))
        .then(function (response) {

            self.Venta().PROVINCIA(self.UbigeoDeaful.PROVINCIA);

            $.when(self.DistritoListar(self.DistritosVenta, self.Venta().PROVINCIA()))
            .then(function (response) {

                self.Venta().UBIGEO(self.UbigeoDeaful.DISTRITO);
            });
        });


    }

    //Ubigeo Pedido
    self.DepartamentosPedidoChange = function (vm, event) {

        self.ProvinciaListar(self.ProvinciasPedido, self.Pedido().DEPARTAMENTO());
    }
    self.ProvinciasPedidoChange = function (vm, event) {

        self.DistritoListar(self.DistritosPedido, self.Pedido().PROVINCIA());
    }
    self.SetDeafultUbigeoPedido = function () {

        if (self.Pedido().UBIGEO_TEMP() != null && self.Pedido().UBIGEO_TEMP() != "") {
            self.UbigeoDeaful = {
                DEPARTAMENTO: self.Pedido().UBIGEO_TEMP().substring(0, 2) + "0000",
                PROVINCIA: self.Pedido().UBIGEO_TEMP().substring(0, 4) + "00",
                DISTRITO: self.Pedido().UBIGEO_TEMP()
            }
        } else {
            self.UbigeoDeaful = {
                DEPARTAMENTO: "160000",
                PROVINCIA: "160100",
                DISTRITO: "160101",
            }
        }
        //self.Pedido().DEPARTAMENTO(self.UbigeoDeaful.DEPARTAMENTO);
        self.Pedido().DEPARTAMENTO(self.UbigeoDeaful.DEPARTAMENTO);
        $.when(self.ProvinciaListar(self.ProvinciasPedido, self.Pedido().DEPARTAMENTO()))
        .then(function (response) {

            self.Pedido().PROVINCIA(self.UbigeoDeaful.PROVINCIA);

            $.when(self.DistritoListar(self.DistritosPedido, self.Pedido().PROVINCIA()))
            .then(function (response) {

                self.Pedido().UBIGEO(self.UbigeoDeaful.DISTRITO);
            });
        });


    }
    /***************************************************/
    self.Buscar = function () {
        self.Grilla().pageNumber(1);
        self.Grilla().PaginationListar();
    }
    self.Excel = function () {

        if (self.Grilla().Data().length > 0) {
            var parameters = {
                Data: {
                    ID_SUCURSAL: CONF.PARAMETROS.USUARIO_SUCURSAL_SELECTED.ID_SUCURSAL,
                    NUMERO_PEDIDO: $("#txtNroPedidoFiltro").val() == "" ? null : $("#txtNroPedidoFiltro").val(),
                    FECHA_VENTA: ($("#txtFechaVentaFiltro").val() == undefined || $("#txtFechaVentaFiltro").val() == "") ? null : $("#txtFechaVentaFiltro").val().trim(),
                    PEDIDOS_PENDIENTES: $("#chkPedidoPendiente").prop("checked")
                },
                pageNumber: 1,
                pageSize: 0
            };
            DownloadFileManagerByUrl("/Ventas/Venta/Excel", parameters);
        }

    };
    self.BuscarPedidosPendientes = function () {
        $("#txtNroPedidoFiltro").val("");
        if ($("#chkPedidoPendiente").prop("checked")) {

            $("#txtFechaVentaFiltro").val("");

        } else {
            $("#txtFechaVentaFiltro").val(moment().format('DD/MM/YYYY'));
        }
        self.Grilla().pageNumber(1);
        self.Grilla().PaginationListar();

        return true;
    }
    self.Nuevo = function () {
        //self.MODO_EDICION(true);
        self.LimpiarDatos();
        $("#divVentaBusqueda").hide();
        $("div.page-header").hide();
        $("#divVentaMantenimiento").show();

    }
    self.Cancelar = function () {

        if (self.MODO_EDICION()) {
            MessageConfirm({
                message: "Está seguro que desea salir?. Si ud. acepta se cancelarán los cambios que no haya guardado",
                fnOk: function () {
                    self.Grilla().PaginationListar();
                    $("#divVentaBusqueda").show();
                    $("div.page-header").show();
                    $("#divVentaMantenimiento").hide();
                }
            });
        } else {
            $("#divVentaBusqueda").show();
            $("div.page-header").show();
            $("#divVentaMantenimiento").hide();
        }



    }
    self.LimpiarDatos = function () {

        self.SubTotal(0.0);
        self.Impuesto(0.0);
        self.Descuento(0.0);
        self.TotalPagar(0.0);
        self.ImporteRecibido(0.0);
        self.Devolucion(0.0);

        self.VentaDefault();
        self.PedidoDetalle([]);
        self.BuscarArticulos();
        $("#txtClienteAutoComplete-detalle").val("");

    }
    self.ObtenerPedido = function (pedido) {
        AjaxRequest({
            url: '/Ventas/Pedido/Dar',
            progress: true,
            data: { ID_PEDIDO: pedido.ID_PEDIDO },
            success: function (response) {

                //Se limpian los datos
                self.LimpiarDatos();
                $("#divVentaBusqueda").hide();
                $("div.page-header").hide();
                $("#divVentaMantenimiento").show();

                //Se asignan los datos

                self.Pedido().ID_PEDIDO(response.ID_PEDIDO);
                self.Pedido().ID_CLIENTE(response.ID_CLIENTE);
                self.Pedido().CLIENTE_NOMBRE(response.CLIENTE_NOMBRE);
                self.Pedido().CLIENTE_NOMBRE_SIMPLE(response.CLIENTE_NOMBRE_SIMPLE);
                self.Pedido().ID_SUCURSAL(response.ID_SUCURSAL);
                self.Pedido().NUMERO_PEDIDO(response.NUMERO_PEDIDO);
                self.Pedido().ID_TIPO_PEDIDO(response.ID_TIPO_PEDIDO);
                self.Pedido().FECHA_PEDIDO(moment().format('DD/MM/YYYY'));
                self.Pedido().PRECIO_VENTA(response.PRECIO_VENTA);
                self.Pedido().IMPUESTO(response.IMPUESTO);
                self.Pedido().ESTADO_PEDIDO(response.ESTADO_PEDIDO);
                self.Pedido().ESTADO(response.ESTADO);

                //self.Pedido().ESTADO_NOMBRE(response.ESTADO_NOMBRE);

                self.Pedido().ID_EMPLEADO_SUCURSAL(response.ID_EMPLEADO_SUCURSAL);
                self.Pedido().UBIGEO_TEMP(response.UBIGEO);
                self.Pedido().ID_TIPO_VENTA(response.ID_TIPO_VENTA);
                self.Pedido().ID_TIPO_COMPROBANTE_VENTA(response.ID_TIPO_COMPROBANTE_VENTA);

                self.Pedido().TIPO_DOCUMENTO_CLIENTE(response.ID_TIPO_DOCUMENTO_CLIENTE);
                self.Pedido().NUMERO_DOCUMENTO_CLIENTE(response.NUMERO_DOCUMENTO_CLIENTE);

                self.Pedido().ID_CLIENTE_DOMICILIO(response.ID_CLIENTE_DOMICILIO);
                self.Pedido().DIRECCION_CLIENTE(response.DIRECCION_CLIENTE);
                self.Pedido().DIAS_CREDITO(response.DIAS_CREDITO);
                $("#txtClienteAutoComplete-detalle").text(response.DIRECCION_CLIENTE);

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
                        PRECIO_VENTA: ko.observable(item.PRECIO_VENTA), //ko.observable(item.PRECIO_VENTA_PUBLICO),//falta
                        PRECIO_LIMITE: ko.observable(item.PRECIO_VENTA_DISTRIBUIDOR),//falta
                        PRECIO_VENTA_DISTRIBUIDOR: ko.observable(item.PRECIO_VENTA_DISTRIBUIDOR),
                        PRECIO_VENTA_PUBLICO: ko.observable(item.PRECIO_VENTA_PUBLICO),
                        PRECIO_VENTA_CREDITO: ko.observable(item.PRECIO_VENTA_CREDITO),
                        DESCUENTO: ko.observable(item.DESCUENTO),
                        IMPUESTO: ko.observable(item.IMPUESTO),
                        TOTAL_PRECIO_VENTA: ko.observable(parseFloat(item.PRECIO_VENTA) * parseInt(item.CANTIDAD)),
                        CODIGO_UNIDAD_MEDIDA: ko.observable(item.CODIGO_UNIDAD_MEDIDA),
                        CODIGO_PRODUCTO_SUNAT: ko.observable(item.CODIGO_PRODUCTO_SUNAT),
                        CODIGO_TRIBUTO_IGV: item.CODIGO_TRIBUTO_IGV
                    }

                    if (self.Pedido().ID_TIPO_VENTA() == CONF.CONSTANTE.ID_TIPO_VENTA.CREDITO && item.PRECIO_VENTA < item.PRECIO_VENTA_CREDITO) {
                        articulo.PRECIO_VENTA(item.PRECIO_VENTA_CREDITO);
                        articulo.PRECIO_LIMITE(item.PRECIO_VENTA_CREDITO);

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
    self.EliminarPedido = function (item) {

        MessageConfirm({
            message: "Está seguro de eliminar el registro?",
            fnOk: function () {

                AjaxRequest({
                    url: '/Ventas/Pedido/Delete',
                    progress: true,
                    data: { ID_PEDIDO: item.ID_PEDIDO, ID_SUCURSAL: CONF.PARAMETROS.USUARIO_SUCURSAL_SELECTED.ID_SUCURSAL },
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
            PrintComprobantes("/Ventas/Pedido/PedidoImprimir", parameters);
        }
    }
    self.ImprimirItemExcel = function (item) {
        if (item.ID_VENTA != null) {

            var parameters = { ID_VENTA: item.ID_VENTA };
            var url = '';

            var tipoComprobante = item.ID_TIPO_COMPROBANTE_VENTA;

            if ((tipoComprobante == CONF.CONSTANTE.ID_TIPO_COMPROBANTE_VENTA.BOLETA_ELECTRONICA.VALUE ||
                 tipoComprobante == CONF.CONSTANTE.ID_TIPO_COMPROBANTE_VENTA.FACTURA_ELECTRONICA.VALUE)) {
                url = "/Ventas/Venta/VentaElectronicaExcel";

                PrintComprobantes(url, parameters);
            }




        }
    }
    self.SetPedidoInfo = function () {

        self.Venta().ID_TIPO_VENTA(self.Pedido().ID_TIPO_VENTA());

        if (self.Pedido().ID_PEDIDO() != "") {

            self.Venta().ID_TIPO_COMPROBANTE_VENTA(self.Pedido().ID_TIPO_COMPROBANTE_VENTA());
            self.Venta().ID_EMPLEADO_SUCURSAL(self.Pedido().ID_EMPLEADO_SUCURSAL());
            self.Venta().UBIGEO(self.Pedido().UBIGEO_TEMP());
            self.Venta().TIPO_DOCUMENTO_CLIENTE(self.Pedido().TIPO_DOCUMENTO_CLIENTE());
            self.Venta().NUMERO_DOCUMENTO_CLIENTE(self.Pedido().NUMERO_DOCUMENTO_CLIENTE());
        }

    }

    self.TipoVentaChange = function (vm, event) {
        self.Venta().ID_TIPO_FORMA_PAGO("1");
        if (self.Pedido().ID_TIPO_VENTA() == CONF.CONSTANTE.ID_TIPO_VENTA.CREDITO) {
            MessageConfirm({
                message: "Seguro que desea cambiar el tipo de venta a CRÉDITO?. Esto modificará los valores de precio unitario al precio de venta a crédito",
                fnOk: self.TipoVentaChangeCredito
            });
        } else {

            self.TipoVentaChangeContado();
        }


    }
    self.TipoVentaChangeCredito = function () {

        var detalle = ko.mapping.toJS(self.PedidoDetalle);
        self.PedidoDetalle([]);
        detalle.forEach(function (item) {

            var articulo = {
                ID_PEDIDO_DETALLE: item.ID_PEDIDO_DETALLE,
                ID_PEDIDO: item.ID_PEDIDO,
                ID_ARTICULO: ko.observable(item.ID_ARTICULO),
                NOMBRE: ko.observable(item.NOMBRE),//falta
                CODIGO: ko.observable(item.CODIGO),//falta
                CANTIDAD: ko.observable(item.CANTIDAD),
                DETALLE: ko.observable(item.DETALLE),
                CANTIDAD_LIMITE: ko.observable(item.STOCK_TOTAL),//falta
                PRECIO_VENTA: ko.observable(item.PRECIO_VENTA_CREDITO), //ko.observable(item.PRECIO_VENTA_PUBLICO),//falta
                PRECIO_LIMITE: ko.observable(item.PRECIO_VENTA_CREDITO),//falta
                PRECIO_VENTA_DISTRIBUIDOR: ko.observable(item.PRECIO_VENTA_DISTRIBUIDOR),
                PRECIO_VENTA_PUBLICO: ko.observable(item.PRECIO_VENTA_PUBLICO),
                PRECIO_VENTA_CREDITO: ko.observable(item.PRECIO_VENTA_CREDITO),
                DESCUENTO: ko.observable(item.DESCUENTO),
                IMPUESTO: ko.observable(item.IMPUESTO),
                TOTAL_PRECIO_VENTA: ko.observable(parseFloat(item.PRECIO_VENTA_CREDITO) * parseInt(item.CANTIDAD)),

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
    self.TipoVentaChangeContado = function () {
        self.Pedido().DIAS_CREDITO(null);

        var detalle = ko.mapping.toJS(self.PedidoDetalle);
        self.PedidoDetalle([]);
        detalle.forEach(function (item) {

            var articulo = {
                ID_PEDIDO_DETALLE: item.ID_PEDIDO_DETALLE,
                ID_PEDIDO: item.ID_PEDIDO,
                ID_ARTICULO: ko.observable(item.ID_ARTICULO),
                NOMBRE: ko.observable(item.NOMBRE),//falta
                CODIGO: ko.observable(item.CODIGO),//falta
                CANTIDAD: ko.observable(item.CANTIDAD),
                DETALLE: ko.observable(item.DETALLE),
                CANTIDAD_LIMITE: ko.observable(item.STOCK_TOTAL),//falta
                PRECIO_VENTA: ko.observable(item.PRECIO_VENTA_DISTRIBUIDOR), //ko.observable(item.PRECIO_VENTA_PUBLICO),//falta
                PRECIO_LIMITE: ko.observable(item.PRECIO_VENTA_DISTRIBUIDOR),//falta
                PRECIO_VENTA_DISTRIBUIDOR: ko.observable(item.PRECIO_VENTA_DISTRIBUIDOR),
                PRECIO_VENTA_PUBLICO: ko.observable(item.PRECIO_VENTA_PUBLICO),
                PRECIO_VENTA_CREDITO: ko.observable(item.PRECIO_VENTA_CREDITO),
                DESCUENTO: ko.observable(item.DESCUENTO),
                IMPUESTO: ko.observable(item.IMPUESTO),
                TOTAL_PRECIO_VENTA: ko.observable(parseFloat(item.PRECIO_VENTA_DISTRIBUIDOR) * parseInt(item.CANTIDAD)),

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
    //ARTICULOS
    //ARTICULOS BUSCAR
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

        if (item.PRECIO_VENTA_DISTRIBUIDOR == null || item.PRECIO_VENTA_DISTRIBUIDOR <= 0) {
            MessageAlertNew({
                type: "error",
                message: "El articulo no tiene precio de venta"

            });
        } else {
            var itemExiste = ko.utils.arrayFirst(self.PedidoDetalle(), function (itemAgregado) {
                return itemAgregado.ID_ARTICULO() == item.ID_ARTICULO && itemAgregado.CODIGO_TRIBUTO_IGV != CONF.CONSTANTE.CODIGO_TRIBUTO_IGV.GRATUITO;
            });

            if (itemExiste == null) {
                var articulo = {

                    //ID_PEDIDO_DETALLE: ko.observable(moment().format('YYDDMMHHmmss') + Math.floor(Math.random() * 999999)),
                    ID_PEDIDO: ko.observable(""),
                    ID_ARTICULO: ko.observable(item.ID_ARTICULO),
                    NOMBRE: ko.observable(item.NOMBRE),
                    CODIGO: ko.observable(item.CODIGO),
                    CANTIDAD: ko.observable(1),
                    DETALLE: ko.observable(item.DESCRIPCION),
                    CANTIDAD_LIMITE: ko.observable(item.STOCK_TOTAL),
                    PRECIO_VENTA: ko.observable(item.PRECIO_VENTA_DISTRIBUIDOR),//ko.observable(item.PRECIO_VENTA_PUBLICO),
                    PRECIO_LIMITE: ko.observable(item.PRECIO_VENTA_DISTRIBUIDOR),
                    PRECIO_VENTA_PUBLICO: ko.observable(item.PRECIO_VENTA_PUBLICO),
                    PRECIO_VENTA_DISTRIBUIDOR: ko.observable(item.PRECIO_VENTA_DISTRIBUIDOR),
                    PRECIO_VENTA_CREDITO: ko.observable(item.PRECIO_VENTA_CREDITO),
                    DESCUENTO: ko.observable(0),
                    IMPUESTO: ko.observable(parseFloat(item.PRECIO_VENTA_DISTRIBUIDOR) * (CONF.PARAMETROS.USUARIO_SUCURSAL_SELECTED.IMPUESTO / 100)),//ko.observable(parseFloat(item.PRECIO_VENTA_PUBLICO) * (CONF.PARAMETROS.USUARIO_SUCURSAL_SELECTED.IMPUESTO / 100)),
                    TOTAL_PRECIO_VENTA: ko.observable(item.PRECIO_VENTA_DISTRIBUIDOR),//ko.observable(item.PRECIO_VENTA_PUBLICO)
                    CODIGO_UNIDAD_MEDIDA: ko.observable(item.CODIGO_UNIDAD_MEDIDA),
                    CODIGO_PRODUCTO_SUNAT: ko.observable(item.CODIGO_PRODUCTO_SUNAT),
                    CODIGO_TRIBUTO_IGV: (CONF.PARAMETROS.USUARIO_SUCURSAL_SELECTED.IMPUESTO > 0 ? CONF.CONSTANTE.CODIGO_TRIBUTO_IGV.IGV : CONF.CONSTANTE.CODIGO_TRIBUTO_IGV.EXONERADO)
                    //PORCENTAJE_IGV: (CONF.PARAMETROS.USUARIO_SUCURSAL_SELECTED.IMPUESTO > 0 ? (CONF.PARAMETROS.USUARIO_SUCURSAL_SELECTED.IMPUESTO / 100) : 0),
                }

                if (self.Pedido().ID_TIPO_VENTA() == CONF.CONSTANTE.ID_TIPO_VENTA.CREDITO) {
                    articulo.PRECIO_VENTA(item.PRECIO_VENTA_CREDITO);
                    articulo.PRECIO_LIMITE(item.PRECIO_VENTA_CREDITO);
                    articulo.IMPUESTO(parseFloat(item.PRECIO_VENTA_CREDITO) * (CONF.PARAMETROS.USUARIO_SUCURSAL_SELECTED.IMPUESTO / 100));
                    articulo.TOTAL_PRECIO_VENTA(item.PRECIO_VENTA_CREDITO);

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
        }


    };
    self.AgregarObsequio = function (item, event) {
        if (item.PRECIO_VENTA_DISTRIBUIDOR == null || item.PRECIO_VENTA_DISTRIBUIDOR <= 0) {
            MessageAlertNew({
                type: "error",
                message: "El articulo no tiene precio de venta"

            });
        } else {
            var itemExiste = ko.utils.arrayFirst(self.PedidoDetalle(), function (itemAgregado) {
                return itemAgregado.ID_ARTICULO() == item.ID_ARTICULO && itemAgregado.CODIGO_TRIBUTO_IGV == CONF.CONSTANTE.CODIGO_TRIBUTO_IGV.GRATUITO;
            });

            if (itemExiste == null) {
                var articulo = {

                    //ID_PEDIDO_DETALLE: ko.observable(moment().format('YYDDMMHHmmss') + Math.floor(Math.random() * 999999)),
                    ID_PEDIDO: ko.observable(""),
                    ID_ARTICULO: ko.observable(item.ID_ARTICULO),
                    NOMBRE: ko.observable(item.NOMBRE),
                    CODIGO: ko.observable(item.CODIGO),
                    CANTIDAD: ko.observable(1),
                    DETALLE: ko.observable(item.DESCRIPCION + "Obsequio"),
                    CANTIDAD_LIMITE: ko.observable(item.STOCK_TOTAL),
                    PRECIO_VENTA: ko.observable(item.PRECIO_VENTA_DISTRIBUIDOR),//ko.observable(item.PRECIO_VENTA_PUBLICO),
                    PRECIO_LIMITE: ko.observable(item.PRECIO_VENTA_DISTRIBUIDOR),
                    PRECIO_VENTA_PUBLICO: ko.observable(item.PRECIO_VENTA_PUBLICO),
                    PRECIO_VENTA_DISTRIBUIDOR: ko.observable(item.PRECIO_VENTA_DISTRIBUIDOR),
                    PRECIO_VENTA_CREDITO: ko.observable(item.PRECIO_VENTA_CREDITO),
                    DESCUENTO: ko.observable(0),
                    IMPUESTO: ko.observable(parseFloat(item.PRECIO_VENTA_DISTRIBUIDOR) * (CONF.PARAMETROS.USUARIO_SUCURSAL_SELECTED.IMPUESTO / 100)),//ko.observable(parseFloat(item.PRECIO_VENTA_PUBLICO) * (CONF.PARAMETROS.USUARIO_SUCURSAL_SELECTED.IMPUESTO / 100)),
                    TOTAL_PRECIO_VENTA: ko.observable(item.PRECIO_VENTA_DISTRIBUIDOR),//ko.observable(item.PRECIO_VENTA_PUBLICO)
                    CODIGO_UNIDAD_MEDIDA: ko.observable(item.CODIGO_UNIDAD_MEDIDA),
                    CODIGO_PRODUCTO_SUNAT: ko.observable(item.CODIGO_PRODUCTO_SUNAT),
                    CODIGO_TRIBUTO_IGV: CONF.CONSTANTE.CODIGO_TRIBUTO_IGV.GRATUITO
                    //PORCENTAJE_IGV: (CONF.PARAMETROS.USUARIO_SUCURSAL_SELECTED.IMPUESTO > 0 ? (CONF.PARAMETROS.USUARIO_SUCURSAL_SELECTED.IMPUESTO / 100) : 0),
                }

                if (self.Pedido().ID_TIPO_VENTA() == CONF.CONSTANTE.ID_TIPO_VENTA.CREDITO) {
                    articulo.PRECIO_VENTA(item.PRECIO_VENTA_CREDITO);
                    articulo.PRECIO_LIMITE(item.PRECIO_VENTA_CREDITO);
                    articulo.IMPUESTO(parseFloat(item.PRECIO_VENTA_CREDITO) * (CONF.PARAMETROS.USUARIO_SUCURSAL_SELECTED.IMPUESTO / 100));
                    articulo.TOTAL_PRECIO_VENTA(item.PRECIO_VENTA_CREDITO);

                }

                self.PedidoDetalle.push(articulo);

                //self.CalculoTotalesArticulo(ko.mapping.fromJS(articulo));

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
        }


    };
    self.EliminarArticulo = function (item) {

        self.PedidoDetalle.remove(item);
        self.CalculoTotalesArticulo();

    }

    //******************************************************************//
    //Calculo Totales x Articulo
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
                //Descuento = Descuento + parseFloat(detalle.DESCUENTO());
                Descuento = Descuento + (detalle.DESCUENTO() == '' ? 0 : parseFloat(detalle.DESCUENTO()));
                SubTotal = SubTotal + (parseFloat(detalle.TOTAL_PRECIO_VENTA()) - Impuesto);
            }

        });

        self.Impuesto(parseFloat(Impuesto).toFixed(2));
        self.Descuento(parseFloat(Descuento).toFixed(2));
        self.SubTotal(parseFloat(SubTotal).toFixed(2));
        self.TotalPagar(parseFloat(SubTotal + Impuesto).toFixed(2));
    }
    //******************************************************************//

    //CLIENTE

    self.Cliente = ko.observable({});
    self.ClienteListar = ko.observableArray([]);
    self.ClienteDefault = function () {
        self.Cliente({
            ID_PERSONA: ko.observable(""),
            ID_TIPO_PERSONA: ko.observable(""),
            ID_TIPO_DOCUMENTO: ko.observable(""),
            NUMERO_DOCUMENTO: ko.observable(""),
            NOMBRES: ko.observable(""),
            APELLIDO_PATERNO: ko.observable(""),
            APELLIDO_MATERNO: ko.observable(""),
            SEXO: ko.observable(""),
            FECHA_NACIMIENTO: ko.observable(""),
            DIRECCION: ko.observable(""),
            TELEFONO: ko.observable(""),
            CELULAR: ko.observable(""),
            EMAIL: ko.observable(""),
            VALIDADO_RENIEC: ko.observable(false)
        });
    }
    self.MostrarClientePopUp = function () {
        self.ClienteDefault();
        self.Pedido().ID_CLIENTE("");
        self.Pedido().CLIENTE_NOMBRE("");
        self.GrillaDireccion([]);
        $("#txtClienteAutoComplete-detalle").text("");
        $("#divClienteModal").ModalPopUp("show");
    }
    self.GrillaDireccion = ko.observableArray([]);
    self.DomicilioTemp = {};
    self.Domicilio = ko.observable({});
    self.DepartamentosDomicilio = ko.observableArray([]);
    self.ProvinciasDomicilio = ko.observableArray([]);
    self.DistritosDomicilio = ko.observableArray([]);
    self.DomicilioDefault = function () {
        self.Domicilio(ko.mapping.fromJS(
            {
                ID_PERSONA_DOMICILIO: null,
                ID_PERSONA: null,//self.Cliente().ID_PERSONA(),
                DIRECCION: null,
                PRINCIPAL: null,
                DEPARTAMENTO: "",
                PROVINCIA: "",
                UBIGEO: "",
                UBIGEO_TEMP: "",//se pone en un temporal debido a que cuando se muestra el modal se pierden en los combos anidados
                UBIGEO_DESC: "",
                ACCION: "N"
            }
            ));
    };
    self.DepartamentosDomicilioChange = function (vm, event) {

        self.ProvinciaListar(self.ProvinciasDomicilio, self.Domicilio().DEPARTAMENTO());
    }
    self.ProvinciasDomicilioChange = function (vm, event) {

        self.DistritoListar(self.DistritosDomicilio, self.Domicilio().PROVINCIA());
    }
    self.SetDefaultUbigeoDomicilio = function () {


        if (self.Domicilio().UBIGEO_TEMP() != null && self.Domicilio().UBIGEO_TEMP() != "") {

            self.Domicilio().DEPARTAMENTO(self.Domicilio().UBIGEO_TEMP().substring(0, 2) + "0000");
            //Provincia***************************************************//
            $.when(self.ProvinciaListar(self.ProvinciasDomicilio, self.Domicilio().DEPARTAMENTO()))
             .then(function (response) {

                 self.Domicilio().PROVINCIA(self.Domicilio().UBIGEO_TEMP().substring(0, 4) + "00");
                 //Distrito**************************************************//
                 $.when(self.DistritoListar(self.DistritosDomicilio, self.Domicilio().PROVINCIA()))
                  .then(function (response) {

                      self.Domicilio().UBIGEO(self.Domicilio().UBIGEO_TEMP());
                  });
                 //************************************************************//
             });
            //**********************************************************//
        }


    }
    //RENIEC
    self.BuscarPersona = function () {

        AjaxRequest({
            url: '/Mantenimiento/Persona/PersonarReniec',
            data: { NUMERO_DOCUMENTO: self.Cliente().NUMERO_DOCUMENTO() },

            success: function (response) {

                self.Cliente().NOMBRES(response.NOMBRES);
                self.Cliente().APELLIDO_PATERNO(response.APELLIDO_PATERNO);
                self.Cliente().APELLIDO_MATERNO(response.APELLIDO_MATERNO);
                self.Cliente().SEXO(response.SEXO);
                self.Cliente().FECHA_NACIMIENTO(response.FECHA_NACIMIENTO);
                self.Cliente().VALIDADO_RENIEC(response.VALIDADO_RENIEC);


            },
            fail: function (response) {

                self.Cliente().VALIDADO_RENIEC(false);
                MessageAlertNew({ message: "Ingrese los datos manualmente", type: "warning" });
            }
        });

    };
    self.LimpiarPersona = function () {
        self.Cliente().NUMERO_DOCUMENTO("");
        self.Cliente().NOMBRES("");
        self.Cliente().APELLIDO_PATERNO("");
        self.Cliente().APELLIDO_MATERNO("");
        self.Cliente().SEXO("");
        self.Cliente().FECHA_NACIMIENTO("");
        self.Cliente().VALIDADO_RENIEC(false);

    };

    self.GuardarCliente = function () {
        var vm = {};
        if (self.TipoRegistro == "venta") {
            vm = self.Venta();
        } else if (self.TipoRegistro == "pedido") {
            vm = self.Pedido();
        }

        //if (self.Cliente().ID_TIPO_DOCUMENTO() == CONF.CONSTANTE.TIPO_DOCUMENTO.DNI && self.Cliente().VALIDADO_RENIEC() == false) {
        //    MessageAlertNew({
        //        type: "warning",
        //        title: "Aviso",
        //        message: "Debe realizar la búsqueda del DNI"
        //    });
        //    return false;
        //}

        //if (self.Cliente().ID_TIPO_DOCUMENTO() == CONF.CONSTANTE.TIPO_DOCUMENTO.RUC) {
        //    var testRuc = new RegExp("^(10|20)[0-9]{9}$", 'g');
        //    if (!testRuc.test(self.Cliente().NUMERO_DOCUMENTO())) {
        //        MessageAlert({ message: "El RUC como Persona Jurídica no es la correcta. <br/> Debe empezar con el dígito 10 o 20 seguido de 9 dígitos", icon: "alert" });
        //        return false;
        //    }
        //}

        //Valida Si va ha Generar Factura o Boleta
        if (vm.ID_TIPO_COMPROBANTE_VENTA() == "3" || vm.ID_TIPO_COMPROBANTE_VENTA() == "5") {
            //if (self.Cliente().ID_TIPO_DOCUMENTO() != CONF.CONSTANTE.TIPO_DOCUMENTO.RUC && self.Cliente().CON_NEGOCIO_RUC() == "") {
            if (self.Cliente().ID_TIPO_DOCUMENTO() != CONF.CONSTANTE.TIPO_DOCUMENTO.RUC) {
                MessageAlert({ message: "Para generar un pedido con Factura debe registrar el RUC de la Persona Natural.", icon: "alert" });
                return false;
            }
        }

        var datosValidos = $("#frmCliente").valid();

        if (!datosValidos) {
            MessageAlert({ message: "Debe ingresar los datos requeridos." });
            return false;
        }

        MessageConfirm({
            message: "Seguro que desea registrar el cliente?",
            fnOk: function () {

                var cliente = ko.mapping.toJS(self.Cliente());
                cliente.Domicilios = ko.mapping.toJS(self.GrillaDireccion);

                AjaxRequest({
                    url: '/Mantenimiento/Persona/Insert',
                    progress: true,
                    data: cliente,
                    success: function (response) {


                        //self.Pedido().ID_CLIENTE(response.ID_PERSONA);
                        //vm.TIPO_DOCUMENTO_CLIENTE(response.ID_TIPO_DOCUMENTO);
                        //vm.NUMERO_DOCUMENTO_CLIENTE(response.NUMERO_DOCUMENTO);

                        //var tipoDocumento = ko.utils.arrayFirst(self.TipoDocumento(), function(item) { return item.VALOR_ENUMERADO == response.ID_TIPO_DOCUMENTO; });

                        //if (vm.ID_TIPO_COMPROBANTE_VENTA() == "3" || vm.ID_TIPO_COMPROBANTE_VENTA() == "5") {
                        //    //FACTURA
                        //    self.Pedido().CLIENTE_NOMBRE("RUC:" + response.NUMERO_DOCUMENTO + " - " + response.NOMBRES);
                        //    self.Pedido().CLIENTE_NOMBRE_SIMPLE(response.NOMBRES);

                        //} else {
                        //    //BOLETA
                        //    if (self.Cliente().ID_TIPO_DOCUMENTO() != CONF.CONSTANTE.TIPO_DOCUMENTO.RUC) {
                        //        self.Pedido().CLIENTE_NOMBRE(tipoDocumento.TEXTO_ENUMERADO + ":" + response.NUMERO_DOCUMENTO + " - " + response.NOMBRES + ", " + response.APELLIDO_PATERNO + " " + response.APELLIDO_MATERNO);
                        //        self.Pedido().CLIENTE_NOMBRE_SIMPLE(response.NOMBRES + ", " + response.APELLIDO_PATERNO + " " + response.APELLIDO_MATERNO);
                        //    } else {
                        //        self.Pedido().CLIENTE_NOMBRE("RUC:" + response.NUMERO_DOCUMENTO + " - " + response.NOMBRES);
                        //        self.Pedido().CLIENTE_NOMBRE_SIMPLE(response.NOMBRES);
                        //    }
                        //}

                        MessageAlertNew({
                            type: "success",
                            title: "Cliente registrado",
                            message: "Se ha registrado el cliente, relice la búsqueda nuevamente"
                        });
                        debugger;
                        $("#divClienteModal").ModalPopUp("hide");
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
    self.TipoDocumentoChange = function (vm, event) {

        if (event.originalEvent != undefined) {
            var element = event.currentTarget;
            self.TipoDocumentoHandle(element.value);

        }


    }
    self.TipoDocumentoHandle = function (tipoDocumento) {
        $("#txtNroDocumento").unbind("paste").unbind("keypress").unbind("keydown");
        $("#txtNroDocumento").rules("remove", "minlength");

        if (tipoDocumento == CONF.CONSTANTE.TIPO_DOCUMENTO.RUC) {
            $("#txtNroDocumento").NumeroEntero();
            $("#txtNroDocumento").attr("maxlength", 11);
            $("#txtNroDocumento").rules("add", { minlength: 11, messages: { minlength: "El número de RUC debe tener 11 dígitos" } });
            $("#frmCliente div.personaNatural").hide();
            $("#frmCliente div.personaJuridica").show();

            if (self.Cliente().ID_TIPO_PERSONA != undefined)
                self.Cliente().ID_TIPO_PERSONA(CONF.CONSTANTE.ID_TIPO_PERSONA.PERSONA_JURIDICA);
        } else {
            $("#txtNroDocumento").attr("maxlength", 8);
            if (tipoDocumento != CONF.CONSTANTE.TIPO_DOCUMENTO.DNI) {
                $("#txtNroDocumento").attr("maxlength", 18);
                $("#txtNroDocumento").Alfanumerico();
            } else {
                $("#txtNroDocumento").rules("add", { minlength: 8, messages: { minlength: "El número de DNI debe tener 8 dígitos" } });
                $("#txtNroDocumento").NumeroEntero();
            }

            $("#frmCliente div.personaNatural").show();
            $("#frmCliente div.personaJuridica").hide();

            if (self.Cliente().ID_TIPO_PERSONA != undefined)
                self.Cliente().ID_TIPO_PERSONA(CONF.CONSTANTE.ID_TIPO_PERSONA.PERSONA_NATURAL);
        }
    }

    //Autocomplete
    self.ClienteAutoCompleteVenta = function () {
        var $txtClienteAutoComplete = $("#txtClienteAutoCompleteVenta");
        var $txtClienteAutoCompleteDetalle = $("#txtClienteAutoComplete-detalle");
        $txtClienteAutoCompleteDetalle.text("");
        $txtClienteAutoComplete.off("blur");
        $txtClienteAutoComplete.blur(function (e) {

            if (this.value.trim() === "") {
                $txtClienteAutoCompleteDetalle.text("");
            }
        });
        $txtClienteAutoComplete.autocomplete({
            source: function (request, response) {

                var tipoDocumento = null;//CONF.CONSTANTE.TIPO_DOCUMENTO.DNI;
                if (self.Venta().ID_TIPO_COMPROBANTE_VENTA() == "3" || self.Venta().ID_TIPO_COMPROBANTE_VENTA() == "5") {
                    tipoDocumento = CONF.CONSTANTE.TIPO_DOCUMENTO.RUC;
                }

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
                                data: item,
                                label: item.ID_TIPO_DOCUMENTO_NOMBRE + ":" + item.NUMERO_DOCUMENTO + " - " + item.NOMBRES + ", " + item.APELLIDO_PATERNO + " " + item.APELLIDO_MATERNO,
                                value: item.ID_PERSONA + "|" + item.ID_TIPO_DOCUMENTO + "|" + item.NUMERO_DOCUMENTO + "|" + item.NOMBRES + ", " + item.APELLIDO_PATERNO + " " + item.APELLIDO_MATERNO + "|" + item.ID_PERSONA_DOMICILIO + "|" + item.UBIGEO
                            };
                        } else {
                            return {
                                data: item,
                                label: "RUC:" + item.NUMERO_DOCUMENTO + " - " + item.NOMBRES,
                                value: item.ID_PERSONA + "|" + item.ID_TIPO_DOCUMENTO + "|" + item.NUMERO_DOCUMENTO + "|" + item.NOMBRES + "|" + item.ID_PERSONA_DOMICILIO + "|" + item.UBIGEO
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
                $txtClienteAutoCompleteDetalle.text("");
                if (ui.item.value != '') {


                    $(this).val(ui.item.label);
                    $txtClienteAutoCompleteDetalle.text("Dir: " + ui.item.data.DIRECCION);

                    var arrCliente = ui.item.value.split('|');
                    if (arrCliente.length > 1) {
                        self.Pedido().ID_CLIENTE(arrCliente[0]);
                        self.Venta().TIPO_DOCUMENTO_CLIENTE(arrCliente[1]);
                        self.Venta().NUMERO_DOCUMENTO_CLIENTE(arrCliente[2]);
                        self.Pedido().CLIENTE_NOMBRE_SIMPLE(arrCliente[3]);
                        self.Pedido().ID_CLIENTE_DOMICILIO(arrCliente[4]);

                        if (arrCliente[5] != null) {
                            self.Pedido().UBIGEO_TEMP(arrCliente[5]);
                            self.SetDeafultUbigeoVenta();
                        }

                    } else {
                        self.Pedido().ID_CLIENTE("");
                        self.Venta().TIPO_DOCUMENTO_CLIENTE("");
                        self.Venta().NUMERO_DOCUMENTO_CLIENTE("");
                        self.Pedido().CLIENTE_NOMBRE_SIMPLE("");
                        self.Pedido().ID_CLIENTE_DOMICILIO(null);
                    }


                } else {
                    $(this).val("");

                    self.Pedido().ID_CLIENTE("");
                    self.Venta().TIPO_DOCUMENTO_CLIENTE("");
                    self.Venta().NUMERO_DOCUMENTO_CLIENTE("");
                    self.Pedido().CLIENTE_NOMBRE_SIMPLE("");
                    self.Pedido().ID_CLIENTE_DOMICILIO(null);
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
                if (self.Pedido().ID_CLIENTE() == "") {
                    $(this).val("");
                }

            },
            appendTo: "#divGenerarVenta"//creo q esto es cuando esta en un popup
        }).autocomplete("instance")._renderItem = function (ul, item) {
            var resultItem = "";

            if (item.data != null) {
                if (item.data.ID_TIPO_DOCUMENTO != CONF.CONSTANTE.TIPO_DOCUMENTO.RUC) {

                    resultItem += "<div>";
                    resultItem += "<div><span style='color:#53ad53 !important'><b>" + item.data.ID_TIPO_DOCUMENTO_NOMBRE + ":</b></span>" + item.data.NUMERO_DOCUMENTO + " - " + item.data.NOMBRES + " " + item.data.APELLIDO_PATERNO + " " + item.data.APELLIDO_MATERNO + "<br>";
                    resultItem += "<span style='color:#53ad53'><b>Dir:</b></span> " + item.data.DIRECCION + " - " + item.data.UBIGEO_DESC;
                    resultItem += "</div>";

                    return $("<li>")
                        .append(resultItem)
                        .appendTo(ul);

                } else {

                    resultItem += "<div>";
                    resultItem += "<div><span style='color:#53ad53 !important'><b>RUC:</b></span>" + item.data.NUMERO_DOCUMENTO + " - " + item.data.NOMBRES + "<br>";
                    resultItem += "<span style='color:#53ad53'><b>Dir:</b></span> " + item.data.DIRECCION + " - " + item.data.UBIGEO_DESC;
                    resultItem += "</div>";

                    return $("<li>")
                        .append(resultItem)
                        .appendTo(ul);

                }
            } else {
                return $("<li>")
                         .append("")
                         .appendTo(ul);
            }



        };
    }
    self.ClienteAutoCompletePedido = function () {
        var $txtClienteAutoComplete = $("#txtClienteAutoCompletePedido");
        var $txtClienteAutoCompleteDetalle = $("#txtClienteAutoComplete-detalle");

        $txtClienteAutoCompleteDetalle.text("");
        $txtClienteAutoComplete.off("blur");
        $txtClienteAutoComplete.blur(function (e) {

            if (this.value.trim() === "") {
                $txtClienteAutoCompleteDetalle.text("");
            }
        });

        $txtClienteAutoComplete.autocomplete({
            source: function (request, response) {

                var tipoDocumento = null;//CONF.CONSTANTE.TIPO_DOCUMENTO.DNI;
                if (self.Pedido().ID_TIPO_COMPROBANTE_VENTA() == "3" || self.Pedido().ID_TIPO_COMPROBANTE_VENTA() == "5") {
                    tipoDocumento = CONF.CONSTANTE.TIPO_DOCUMENTO.RUC;
                }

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
                                data: item,
                                label: item.ID_TIPO_DOCUMENTO_NOMBRE + ":" + item.NUMERO_DOCUMENTO + " - " + item.NOMBRES + ", " + item.APELLIDO_PATERNO + " " + item.APELLIDO_MATERNO,
                                value: item.ID_PERSONA + "|" + item.ID_TIPO_DOCUMENTO + "|" + item.NUMERO_DOCUMENTO + "|" + item.ID_PERSONA_DOMICILIO + "|" + item.UBIGEO
                            };
                        } else {
                            return {
                                data: item,
                                label: "RUC:" + item.NUMERO_DOCUMENTO + " - " + item.NOMBRES,
                                value: item.ID_PERSONA + "|" + item.ID_TIPO_DOCUMENTO + "|" + item.NUMERO_DOCUMENTO + "|" + item.ID_PERSONA_DOMICILIO + "|" + item.UBIGEO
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
                $txtClienteAutoCompleteDetalle.text("");
                if (ui.item.value != '') {


                    $(this).val(ui.item.label);
                    $txtClienteAutoCompleteDetalle.text("Dir: " + ui.item.data.DIRECCION);

                    var arrCliente = ui.item.value.split('|');
                    if (arrCliente.length > 1) {
                        self.Pedido().ID_CLIENTE(arrCliente[0]);
                        self.Pedido().TIPO_DOCUMENTO_CLIENTE(arrCliente[1]);
                        self.Pedido().NUMERO_DOCUMENTO_CLIENTE(arrCliente[2]);
                        self.Pedido().ID_CLIENTE_DOMICILIO(arrCliente[3]);
                        if (arrCliente[4] != null) {
                            self.Pedido().UBIGEO_TEMP(arrCliente[4]);
                            self.SetDeafultUbigeoPedido();
                        }

                    } else {
                        self.Pedido().ID_CLIENTE("");
                        self.Pedido().TIPO_DOCUMENTO_CLIENTE("");
                        self.Pedido().NUMERO_DOCUMENTO_CLIENTE("");
                        self.Pedido().ID_CLIENTE_DOMICILIO(null);
                    }


                } else {
                    $(this).val("");

                    self.Pedido().ID_CLIENTE("");
                    self.Pedido().TIPO_DOCUMENTO_CLIENTE("");
                    self.Pedido().NUMERO_DOCUMENTO_CLIENTE("");
                    self.Pedido().ID_CLIENTE_DOMICILIO(null);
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
                if (self.Pedido().ID_CLIENTE() == "") {
                    $(this).val("");
                }

            },
            appendTo: "#divRegistrarPedido"//creo q esto es cuando esta en un popup
        }).autocomplete("instance")._renderItem = function (ul, item) {
            var resultItem = "";

            if (item.data != null) {
                if (item.data.ID_TIPO_DOCUMENTO != CONF.CONSTANTE.TIPO_DOCUMENTO.RUC) {

                    resultItem += "<div>";
                    resultItem += "<div><span style='color:#53ad53 !important'><b>" + item.data.ID_TIPO_DOCUMENTO_NOMBRE + ":</b></span>" + item.data.NUMERO_DOCUMENTO + " - " + item.data.NOMBRES + " " + item.data.APELLIDO_PATERNO + " " + item.data.APELLIDO_MATERNO + "<br>";
                    resultItem += "<span style='color:#53ad53'><b>Dir:</b></span> " + item.data.DIRECCION + " - " + item.data.UBIGEO_DESC;
                    resultItem += "</div>";

                    return $("<li>")
                        .append(resultItem)
                        .appendTo(ul);

                } else {

                    resultItem += "<div>";
                    resultItem += "<div><span style='color:#53ad53 !important'><b>RUC:</b></span>" + item.data.NUMERO_DOCUMENTO + " - " + item.data.NOMBRES + "<br>";
                    resultItem += "<span style='color:#53ad53'><b>Dir:</b></span> " + item.data.DIRECCION + " - " + item.data.UBIGEO_DESC;
                    resultItem += "</div>";

                    return $("<li>")
                        .append(resultItem)
                        .appendTo(ul);

                }
            } else {
                return $("<li>")
                         .append("")
                         .appendTo(ul);
            }



        };;
    }

    self.ListarDomicilio = function () {
        self.GrillaDireccion([]);
        AjaxRequest({
            url: '/Mantenimiento/Persona/ListarDomicilio',
            data: {
                ID_PERSONA: self.Persona().ID_PERSONA()
            },
            success: function (response) {

                response.forEach(function (item) {
                    item.ACCION = "L";
                    self.GrillaDireccion.push(ko.mapping.fromJS(item));
                });

            }
        });
    }
    self.NuevoDireccion = function () {
        //self.GrillaDireccion.push(ko.mapping.fromJS({
        //    ID_PERSONA_DOMICILIO: null,
        //    ID_PERSONA: self.Cliente().ID_PERSONA(),
        //    DIRECCION: "",
        //    ACCION: "E"
        //}));
        self.DomicilioDefault();
        $("#divDomicilioModal").ModalPopUp("show");
    }
    self.EditarDomicilio = function (item) {
        //self.DomicilioDefault();
        $("#divDomicilioModal").ModalPopUp("show");
        item.ACCION("E");
        item.UBIGEO_TEMP(item.UBIGEO());
        //self.DomicilioTemp = item;
        self.Domicilio(item);

        //ko.mapping.fromJS(response, self.Datos);
    }
    self.EliminarDomicilio = function (item) {
        self.GrillaDireccion.remove(item);
    }
    self.GuardarDomicilio = function (item) {

        if ($("#frmDomicilio").valid()) {

            self.Domicilio().UBIGEO_DESC($("select[name='ddlDepartamentoDomicilio'] option:selected").text() + "/" + $("select[name='ddlProvinciaDomicilio'] option:selected").text() + "/" + $("select[name='ddlDistritoDomicilio'] option:selected").text());

            if (self.Domicilio().ACCION() == "N")
                self.GrillaDireccion.push(self.Domicilio());

            $("#divDomicilioModal").ModalPopUp("hide");
        }
    }
    self.CancelarDomicilio = function (item) {
        item.DIRECCION(self.DomicilioTemp.DIRECCION);
        item.ACCION("L");
        self.DomicilioTemp = {};
    }
    //****************************************************************************//

    //***************************1.GENERAR VENTA**********************************//
    self.SalirVentaGenerada = function () {
        //Aqui Limpiar todo el formulario
        //self.LimpiarDatos();
        if (self.VentaGenerada()) {
            self.SubTotal(0.0);
            self.Impuesto(0.0);
            self.Descuento(0.0);
            self.TotalPagar(0.0);
            self.ImporteRecibido(0.0);
            self.Devolucion(0.0);

            self.VentaDefault();
            self.PedidoDetalle([]);
        }
        $("#divGenerarVenta").ModalPopUp("hide");
    };
    self.GenerarVenta = function () {

        if (self.PedidoDetalle().length <= 0) {
            MessageAlert({ message: "Debe agregar al menos un articulo." });
            return false;
        } else {
            var articuloInvalido = true;
            self.PedidoDetalle().forEach(function (item) {
                if (item.PRECIO_VENTA() == null || item.PRECIO_VENTA() <= 0) {
                    MessageAlertNew({
                        type: "error",
                        message: "El articulo " + item.CODIGO() + "-" + item.NOMBRE() + " </br> no tiene precio de venta"

                    });
                    articuloInvalido = false;
                }
            });

            if (!articuloInvalido) {
                return false;
            }
        }

        var datosValidos = $("#frmVenta").valid();

        if (!datosValidos) {
            MessageAlert({ message: "Debe ingresar los datos requeridos de los artículos." });
            return false;
        }

        if (self.Pedido().ID_PEDIDO() == "") {
            self.ClienteDefault();
            self.Pedido().ID_CLIENTE("");
            self.Pedido().CLIENTE_NOMBRE("");
        }

        if (self.Venta().ID_VENTA() == "") {
            self.Venta().SERIE_COMPROBANTE("");
            self.Venta().NUMERO_COMPROBANTE("");
        }


        self.ImporteRecibido(0);
        self.Devolucion(0);
        self.VentaGenerada(false);
        $("#btnGenerarVentaAceptar").show();
        $("#divGenerarVenta").ModalPopUp("show");
    }
    self.GenerarVentaAceptar = function () {


        //TIPO DE VENTA
        var tipoVenta = _VentaVM.Venta().ID_TIPO_VENTA();
        var tipoComprobante = _VentaVM.Venta().ID_TIPO_COMPROBANTE_VENTA();

        //*********VENTA ELECTRONICA********//
        //VENTA AL CONTADO ELECTRONICA
        if (tipoVenta == CONF.CONSTANTE.ID_TIPO_VENTA.CONTADO &&
            (tipoComprobante == CONF.CONSTANTE.ID_TIPO_COMPROBANTE_VENTA.BOLETA_ELECTRONICA.VALUE ||
             tipoComprobante == CONF.CONSTANTE.ID_TIPO_COMPROBANTE_VENTA.FACTURA_ELECTRONICA.VALUE)) {

            if (self.VentaValidarContado()) {
                self.VentaElectronicaInsertar();
            }
        }

        //VENTA A CREDITO ELECTRONICA
        if (tipoVenta == CONF.CONSTANTE.ID_TIPO_VENTA.CREDITO &&
            (tipoComprobante == CONF.CONSTANTE.ID_TIPO_COMPROBANTE_VENTA.BOLETA_ELECTRONICA.VALUE ||
             tipoComprobante == CONF.CONSTANTE.ID_TIPO_COMPROBANTE_VENTA.FACTURA_ELECTRONICA.VALUE)) {

            if (self.VentaValidarCredito()) {
                self.VentaElectronicaInsertar();
            }

        }

        //*********VENTA MANUAL********//
        //VENTA AL CONTADO MANUAL
        if (tipoVenta == CONF.CONSTANTE.ID_TIPO_VENTA.CONTADO &&
            (tipoComprobante == CONF.CONSTANTE.ID_TIPO_COMPROBANTE_VENTA.BOLETA.VALUE ||
             tipoComprobante == CONF.CONSTANTE.ID_TIPO_COMPROBANTE_VENTA.FACTURA.VALUE)) {

            if (self.VentaManualValidarContado()) {
                self.VentaManualInsertar();
            }
        }
        //VENTA A CREDITO MANUAL
        if (tipoVenta == CONF.CONSTANTE.ID_TIPO_VENTA.CREDITO &&
            (tipoComprobante == CONF.CONSTANTE.ID_TIPO_COMPROBANTE_VENTA.BOLETA.VALUE ||
             tipoComprobante == CONF.CONSTANTE.ID_TIPO_COMPROBANTE_VENTA.FACTURA.VALUE)) {

            if (self.VentaManualValidarCredito()) {
                self.VentaManualInsertar();
            }
        }


    }

    //VALIDACIONES VENTA ELECTRONICA
    self.VentaValidarContado = function () {
        //VALIDA

        $("label.error").hide();
        var validar = true;
        validar = $("#frmGenerarVenta").valid();

        var ImporteRecibido = parseFloat(self.ImporteRecibido());
        var TotalPagar = parseFloat(self.TotalPagar());
        var tipoComprobante = _VentaVM.Venta().ID_TIPO_COMPROBANTE_VENTA();

        if (ImporteRecibido < TotalPagar) {
            //MessageAlert({ message: "Por favor Ingrese El Importe Recibido mayor o igual a Total a Pagar.", fnOk: function () { $("#ImporteRecibido").focus(); } });
            $("#txtImporteRecibido-error").text("El Importe debe ser mayor o igual a Total a Pagar.").show();
            validar = false;
        }

        if (tipoComprobante == CONF.CONSTANTE.ID_TIPO_COMPROBANTE_VENTA.FACTURA_ELECTRONICA.VALUE && self.Pedido().ID_CLIENTE() == '') {
            $("#txtClienteAutoCompleteVenta-error").text("Por favor Ingrese el Cliente.").show();
            validar = false;
        } else if (tipoComprobante == CONF.CONSTANTE.ID_TIPO_COMPROBANTE_VENTA.BOLETA_ELECTRONICA.VALUE && TotalPagar > CONF.PARAMETROS.MONTO_CLIENTE_OBLIGATORIO_BOLETA()) {
            if (self.Pedido().ID_CLIENTE() == '') {
                //MessageAlert({ message: "Por favor Ingrese El Importe Recibido mayor o igual a Total a Pagar.", fnOk: function () { $("#ImporteRecibido").focus(); } });
                $("#txtClienteAutoCompleteVenta-error").text("Por favor Ingrese el Cliente.").show();
                validar = false;
            }
        } else {

            if (self.Pedido().ID_CLIENTE() == "") {
                self.Pedido().ID_CLIENTE(null);
            }

            if (self.Pedido().CLIENTE_NOMBRE() == null || self.Pedido().CLIENTE_NOMBRE().trim() == "") {
                self.Pedido().CLIENTE_NOMBRE("-");
            }

        }


        return validar;

    }
    self.VentaValidarCredito = function () {

        //VALIDA
        $("label.error").hide();
        var validar = true;
        validar = $("#frmGenerarVenta").valid();
        if (self.Pedido().ID_CLIENTE() == '') {
            //MessageAlert({ message: "Por favor Ingrese El Importe Recibido mayor o igual a Total a Pagar.", fnOk: function () { $("#ImporteRecibido").focus(); } });
            $("#txtClienteAutoCompleteVenta-error").text("Por favor Ingrese el Cliente.").show();
            validar = false;
        }

        return validar;
    }

    //VALIDACIONES VENTA MANUAL
    self.VentaManualValidarContado = function () {
        //VALIDA
        $("label.error").hide();
        var validar = true;
        validar = $("#frmGenerarVenta").valid();

        var ImporteRecibido = parseFloat(self.ImporteRecibido());
        var TotalPagar = parseFloat(self.TotalPagar());
        var tipoComprobante = _VentaVM.Venta().ID_TIPO_COMPROBANTE_VENTA();

        //if (ImporteRecibido != TotalPagar) {
        //    $("#txtImporteRecibido-error").text("El Importe debe ser igual a Total a Pagar.").show();
        //    validar = false;
        //}
        if (ImporteRecibido < TotalPagar) {
            $("#txtImporteRecibido-error").text("El Importe debe ser mayor o igual a Total a Pagar.").show();
            validar = false;
        }

        if (tipoComprobante == CONF.CONSTANTE.ID_TIPO_COMPROBANTE_VENTA.FACTURA.VALUE && self.Pedido().ID_CLIENTE() == '') {
            $("#txtClienteAutoComplete-error").text("Por favor Ingrese el Cliente.").show();
            validar = false;
        } else {

            if (self.Pedido().ID_CLIENTE() == "") {
                self.Pedido().ID_CLIENTE(null);
            }

            if (self.Pedido().CLIENTE_NOMBRE() == null || self.Pedido().CLIENTE_NOMBRE().trim() == "") {
                self.Pedido().CLIENTE_NOMBRE("-");
            }

        }


        return validar;

    }
    self.VentaManualValidarCredito = function () {
        //VALIDA
        $("label.error").hide();
        var validar = true;
        validar = $("#frmGenerarVenta").valid();

        if (self.Pedido().ID_CLIENTE() == '') {
            //MessageAlert({ message: "Por favor Ingrese El Importe Recibido mayor o igual a Total a Pagar.", fnOk: function () { $("#ImporteRecibido").focus(); } });
            $("#txtClienteAutoComplete-error").text("Por favor Ingrese el Cliente.").show();
            validar = false;
        }

        return validar;
    }


    //VENTA ELECTRONICA INSERTAR
    self.VentaElectronicaInsertar = function () {

        MessageConfirm({
            message: "Está seguro de Generar la Venta?",

            fnOk: function () {
                $("#btnGenerarVentaAceptar").hide();

                //Venta
                var venta = ko.mapping.toJS(self.Venta());
                venta.TOTAL_VENTA = self.TotalPagar();
                venta.FECHA_VENTA = moment().format('DD/MM/YYYY');
                venta.TOTAL_PAGADO = parseFloat(self.ImporteRecibido()) > parseFloat(self.TotalPagar()) ? parseFloat(self.TotalPagar()) : parseFloat(self.ImporteRecibido());
                venta.DEVOLUCION = parseFloat(self.Devolucion());//0;
                venta.DESCUENTO = 0;
                venta.IMPUESTO = self.Impuesto();

                //Pedido
                var pedido = ko.mapping.toJS(self.Pedido());
                pedido.ID_TIPO_PEDIDO = CONF.CONSTANTE.ID_TIPO_PEDIDO.ORDEN_VENTA;
                pedido.FECHA_PEDIDO = pedido.ID_PEDIDO != "" ? pedido.FECHA_PEDIDO : venta.FECHA_VENTA;
                pedido.ESTADO_PEDIDO = CONF.CONSTANTE.ESTADO_PEDIDO.PEDIDO_PROCESADO;
                pedido.PRECIO_VENTA = self.TotalPagar();
                pedido.IMPUESTO = self.Impuesto();

                //Pedido Detalle
                var pedidoDetalle = ko.mapping.toJS(self.PedidoDetalle());


                //Forma de Pago
                var formaPago = ko.mapping.toJS(self.GrillaFormaPago);
                //Efectivo
                //var pago = {
                //    ID_TIPO_FORMA_PAGO: venta.ID_TIPO_FORMA_PAGO,//CONF.CONSTANTE.ID_TIPO_FORMA_PAGO.EFECTIVO,
                //    ID_TIPO_TARJETA_PAGO: null,
                //    ID_BANCO: (venta.ID_TIPO_FORMA_PAGO == CONF.CONSTANTE.ID_TIPO_FORMA_PAGO.EFECTIVO ? null : venta.ID_BANCO),
                //    NRO_TARJETA: null,
                //    NRO_PAGO: null,
                //    FECHA: venta.FECHA_VENTA,
                //    MONTO: parseFloat(self.ImporteRecibido()) > parseFloat(self.TotalPagar()) ? parseFloat(self.TotalPagar()) : parseFloat(self.ImporteRecibido())
                //}
                //formaPago.push(pago);

                venta.Pedido = pedido;
                venta.PedidoDetalle = pedidoDetalle;
                venta.FormasPago = formaPago;


                AjaxRequest({
                    url: "/Ventas/Venta/VentaElectronicaInsert",
                    progress: true,
                    data: venta,
                    success: function (response) {

                        self.Venta().ID_VENTA(response.ID_VENTA);
                        self.Venta().SERIE_COMPROBANTE(response.SERIE_COMPROBANTE);
                        self.Venta().NUMERO_COMPROBANTE(response.NUMERO_COMPROBANTE);

                        self.VentaElectronicaImprimir();
                        self.VentaGenerada(true);
                        //***************************************************************************

                        //***************************************************************************

                        self.BuscarArticulos();

                    },
                    fail: function (response) {
                        $("#btnGenerarVentaAceptar").show();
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

    //VENTA MANUAL INSERTAR
    self.VentaManualInsertar = function () {
        MessageConfirm({
            message: "Está seguro de Generar la Venta?",

            fnOk: function () {
                $("#btnGenerarVentaAceptar").hide();
                //Venta
                var venta = ko.mapping.toJS(self.Venta());
                venta.TOTAL_VENTA = self.TotalPagar();
                venta.FECHA_VENTA = $("#txtFechaVenta").val();
                venta.TOTAL_PAGADO = parseFloat(self.ImporteRecibido()) > parseFloat(self.TotalPagar()) ? parseFloat(self.TotalPagar()) : parseFloat(self.ImporteRecibido());
                venta.DEVOLUCION = 0;// self.Devolucion();
                venta.DESCUENTO = 0;//self.Descuento();
                venta.IMPUESTO = self.Impuesto();

                //Pedido
                var pedido = ko.mapping.toJS(self.Pedido());
                pedido.ID_TIPO_PEDIDO = CONF.CONSTANTE.ID_TIPO_PEDIDO.ORDEN_VENTA;
                pedido.FECHA_PEDIDO = pedido.ID_PEDIDO != "" ? pedido.FECHA_PEDIDO : venta.FECHA_VENTA;
                pedido.ESTADO_PEDIDO = CONF.CONSTANTE.ESTADO_PEDIDO.PEDIDO_PROCESADO;
                pedido.PRECIO_VENTA = self.TotalPagar();
                pedido.IMPUESTO = self.Impuesto();

                pedido.ID_EMPLEADO_SUCURSAL = venta.ID_EMPLEADO_SUCURSAL;
                pedido.UBIGEO = venta.UBIGEO;
                pedido.ID_TIPO_VENTA = venta.ID_TIPO_VENTA;
                pedido.ID_TIPO_COMPROBANTE_VENTA = venta.ID_TIPO_COMPROBANTE_VENTA;

                //Pedido Detalle
                var pedidoDetalle = ko.mapping.toJS(self.PedidoDetalle());

                //Forma de Pago
                var formaPago = [];
                //Efectivo
                var pago = {
                    ID_TIPO_FORMA_PAGO: CONF.CONSTANTE.ID_TIPO_FORMA_PAGO.EFECTIVO,
                    ID_TIPO_TARJETA_PAGO: null,
                    NRO_TARJETA: null,
                    NRO_PAGO: null,
                    FECHA: venta.FECHA_VENTA,
                    MONTO: parseFloat(self.ImporteRecibido()) > parseFloat(self.TotalPagar()) ? parseFloat(self.TotalPagar()) : parseFloat(self.ImporteRecibido())
                }
                formaPago.push(pago);

                venta.Pedido = pedido;
                venta.PedidoDetalle = pedidoDetalle;
                venta.FormasPago = formaPago;


                AjaxRequest({
                    url: "/Ventas/Venta/VentaManualInsert",
                    progress: true,
                    data: venta,
                    success: function (response) {

                        self.Venta().ID_VENTA(response.ID_VENTA);
                        self.VentaManualImprimir();
                        self.VentaGenerada(true);
                        self.BuscarArticulos();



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

    //PRINT BOLETA ELECTRONICA
    self.VentaElectronicaImprimir = function () {

        var parameters = {
            ID_VENTA: self.Venta().ID_VENTA()
        };

        PrintComprobantes("/Ventas/Venta/VentaElectronicaImprimir", parameters);

    }

    //PRINT BOLETA MANUAL
    self.VentaManualImprimir = function () {

        var parameters = {
            ID_VENTA: self.Venta().ID_VENTA()
        };

        PrintComprobantes("/Ventas/Venta/VentaManualImprimir", parameters);

    }

    self.PrintComprobante = function (item) {
        //TIPO DE VENTA
        var tipoVenta = _VentaVM.Venta().ID_TIPO_VENTA();
        var tipoComprobante = _VentaVM.Venta().ID_TIPO_COMPROBANTE_VENTA();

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

    //FACTURADOR SUNAT
    self.GenerarXmlFacturadorSunat = function (facturador_sunat) {

        try {
            var form = $('<form>', { action: CONF.PARAMETROS.FACTURADOR_SUNAT_PATH + "/api/GenerarComprobante.htm", method: 'post' });
            var parameters = {
                "hddNumRuc": facturador_sunat.NUM_RUC,
                "hddTipDoc": facturador_sunat.TIP_DOCU,
                "hddNumDoc": facturador_sunat.NUM_DOCU,
                "hddNomArc": facturador_sunat.NOM_ARCH,
                "hddEstArc": "01"
            };
            $.each(parameters, function (key, value) {
                $(form).append($('<input>', { type: 'hidden', name: key, value: value }));
            });

            $(form).on("submit", function (event) {
                event.preventDefault();
                var frm = $(this);
                $.ajax({
                    url: frm.attr('action'),
                    type: "POST",
                    data: frm.serialize()
                });
            });

            $(form).appendTo('body').submit();
            delete form;
        } catch (e) {

        }

    }
    self.EnviarFacturadorSunat = function (facturador_sunat) {


        var form = $('<form>', { action: CONF.PARAMETROS.FACTURADOR_SUNAT_PATH + "/api/enviarXML.htm", method: 'post' });
        var parameters = {
            "hddNumRuc": facturador_sunat.NUM_RUC,
            "hddTipDoc": facturador_sunat.TIP_DOCU,
            "hddNumDoc": facturador_sunat.NUM_DOCU,
            "hddNomArc": facturador_sunat.NOM_ARCH,
            "hddEstArc": "02"
        };
        $.each(parameters, function (key, value) {

            $(form).append($('<input>', { type: 'hidden', name: key, value: value }));

        });

        $(form).on("submit", function (event) {
            event.preventDefault();
            var frm = $(this);
            $.ajax({
                url: frm.attr('action'),
                type: "POST",
                data: frm.serialize()
            });
        });


        $(form).appendTo('body').submit();
        delete form;
    }
    self.GetDatosFacturadorSunat = function (facturador_sunat) {
        var result = {};
        AjaxRequest({
            url: "/Ventas/Venta/GetDatosFacturadorSunat",
            async: false,
            data: facturador_sunat,
            success: function (response) {
                result = response;
            }
        });

        return result;
    }
    self.VerificarXmlGeneradoFacturadorSunat = function (facturador_sunat) {
        var result = false;
        AjaxRequest({
            url: "/Ventas/Venta/VerificarXmlGeneradoFacturadorSunat",
            async: false,
            data: facturador_sunat,
            success: function (response) {
                result = response;
            }
        });

        return result;
    }
    self.GenerarPdf417 = function (facturador_sunat) {
        var result = {};
        AjaxRequest({
            url: "/Ventas/Venta/GenerarCodigoPdf417",
            async: false,
            data: facturador_sunat
        });

        return result;
    }
    self.GenerarQr = function (facturador_sunat) {
        var result = {};
        AjaxRequest({
            url: "/Ventas/Venta/GenerarCodigoQr",
            //async: false,
            data: facturador_sunat
        });

        return result;
    }
    //****************************************************************************//

    //***************************2.REGISTRAR PEDIDO**********************************//

    self.RegistrarPedido = function () {
        if (self.PedidoDetalle().length <= 0) {
            MessageAlert({ message: "Debe agregar al menos un articulo." });
            return false;
        } else {
            var articuloInvalido = true;
            self.PedidoDetalle().forEach(function (item) {
                if (item.PRECIO_VENTA() == null || item.PRECIO_VENTA() <= 0) {
                    MessageAlertNew({
                        type: "error",
                        message: "El articulo " + item.CODIGO() + "-" + item.NOMBRE() + " </br> no tiene precio de venta"

                    });
                    articuloInvalido = false;
                }
            });

            if (!articuloInvalido) {
                return false;
            }
        }

        var datosValidos = $("#frmVenta").valid();

        if (!datosValidos) {
            MessageAlert({ message: "Debe ingresar los datos requeridos de los artículos." });
            return false;
        }

        if (self.Pedido().ID_PEDIDO() == "") {
            self.ClienteDefault();
            self.Pedido().ID_CLIENTE("");
            self.Pedido().CLIENTE_NOMBRE("");
        }

        $("#divRegistrarPedido").ModalPopUp("show");
    }
    self.RegistrarPedidoAceptar = function () {
        var valido = $("#frmRegistrarPedido").valid();
        if (valido) {
            MessageConfirm({
                message: "Está seguro de Registrar el Pedido?",
                fnOk: function () {


                    //Pedido
                    var pedido = ko.mapping.toJS(self.Pedido());
                    pedido.ID_TIPO_PEDIDO = CONF.CONSTANTE.ID_TIPO_PEDIDO.ORDEN_VENTA;
                    pedido.ESTADO_PEDIDO = CONF.CONSTANTE.ESTADO_PEDIDO.PEDIDO_PENDIENTE;
                    pedido.PRECIO_VENTA = self.TotalPagar();
                    pedido.IMPUESTO = self.Impuesto();

                    //Pedido Detalle
                    var pedidoDetalle = ko.mapping.toJS(self.PedidoDetalle());
                    pedido.PedidoDetalle = pedidoDetalle;

                    AjaxRequest({
                        url: "/Ventas/Pedido/Insert",
                        progress: true,
                        data: pedido,
                        success: function (response) {

                            self.Pedido().ID_PEDIDO(response.ID_PEDIDO);
                            self.Pedido().NUMERO_PEDIDO(response.NUMERO_PEDIDO);
                            MessageAlert({ icon: "information", message: "Se ha registrado el pedido N°:" + self.Pedido().NUMERO_PEDIDO() });
                            self.BuscarArticulos();
                            self.PedidoPrint();
                            self.SalirRegistrarPedido();

                        },
                        fail: function (response) {
                            //$("#btnRegistrarPedidoAceptar").show();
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
        //self.RegistrarPedidoInsertar()
    }
    self.RegistrarPedidoInsertar = function () {

        MessageConfirm({
            message: "Está seguro de Registrar el Pedido?",
            fnOk: function () {


                //Pedido
                var pedido = ko.mapping.toJS(self.Pedido());
                pedido.ID_TIPO_PEDIDO = CONF.CONSTANTE.ID_TIPO_PEDIDO.ORDEN_VENTA;
                pedido.ID_CLIENTE = pedido.ID_CLIENTE == "" ? null : pedido.ID_CLIENTE;
                pedido.FECHA_PEDIDO = self.Venta().FECHA_VENTA();
                pedido.ESTADO_PEDIDO = CONF.CONSTANTE.ESTADO_PEDIDO.PEDIDO_PENDIENTE;
                pedido.PRECIO_VENTA = self.TotalPagar();
                pedido.IMPUESTO = self.Impuesto();

                //Pedido Detalle
                var pedidoDetalle = ko.mapping.toJS(self.PedidoDetalle());
                pedido.PedidoDetalle = pedidoDetalle;

                AjaxRequest({
                    url: "/Ventas/Pedido/Insert",
                    progress: true,
                    data: pedido,
                    success: function (response) {

                        self.Pedido().ID_PEDIDO(response.ID_PEDIDO);
                        MessageAlert({ icon: "information", message: "Se ha registrado el pedido N°:" + response.NUMERO_PEDIDO });
                        self.BuscarArticulos();
                        self.PedidoPrint();
                        self.SalirPedido();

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
    //PRINT BOLETA ELECTRONICA
    self.PedidoPrint = function () {

        var parameters = {
            ID_PEDIDO: self.Pedido().ID_PEDIDO()
        };

        PrintComprobantes("/Ventas/Pedido/PedidoImprimir", parameters);

    }
    self.SalirRegistrarPedido = function () {
        //Aqui Limpiar todo el formulario
        //self.LimpiarDatos();

        if (self.Pedido().ID_PEDIDO() == "") {
            self.SubTotal(0.0);
            self.Impuesto(0.0);
            self.Descuento(0.0);
            self.TotalPagar(0.0);
            self.ImporteRecibido(0.0);
            self.Devolucion(0.0);
            self.PedidoDetalle([]);
        }

        $("#divRegistrarPedido").ModalPopUp("hide");
    };
    //****************************************************************************//
    self.urlExists = function (url, callback) {

        if (!$.isFunction(callback)) {
            throw Error('Not a valid callback');
        }

        //$.ajax({
        //    type: 'HEAD',
        //    url: url + "/FacturadorSunat/index.htm",
        //    success: $.proxy(callback, this, true),
        //    error: $.proxy(callback, this, false)
        //});
        var xhr = new XMLHttpRequest();

        xhr.open("GET", url + "/FacturadorSunat/index.htm", true);
        //xhr.setRequestHeader("Origin", url);
        //xhr.setRequestHeader("Origin", url);
        xhr.onreadystatechange = function () {

            if (xhr.readyState === XMLHttpRequest.DONE) {
                //callback(xhr.status === 200);
            }
        };
        xhr.onload = function () {

            callback(xhr.status === 200);

        };
        xhr.send();


    };

    //***************************FORMA DE PAGO**********************************//
    self.NuevoPago = function () {
        self.GrillaFormaPago.push(ko.mapping.fromJS({
            ID_TIPO_FORMA_PAGO: CONF.CONSTANTE.ID_TIPO_FORMA_PAGO.EFECTIVO,
            ID_TIPO_TARJETA_PAGO: null,
            ID_BANCO: null,
            NRO_TARJETA: null,
            NRO_PAGO: null,
            FECHA: moment().format('DD/MM/YYYY'),
            MONTO: 0//parseFloat(self.ImporteRecibido()) > parseFloat(self.TotalPagar()) ? parseFloat(self.TotalPagar()) : parseFloat(self.ImporteRecibido())
        }));

        var tr = $("#tblFormaPago tbody tr:last");
        var txtMontoPago = tr.find("input[name='txtMontoPago']");
        txtMontoPago.ImporteRecibidoEvents();


    }
    self.EliminarPago = function (item) {
        self.GrillaFormaPago.remove(item);
    }
    self.CalcularImpoteRecibido = function () {

        var formasPago = ko.mapping.toJS(self.GrillaFormaPago());
        //var sumMonto = formasPago.filter(x=>x.ID_TIPO_FORMA_PAGO == CONF.CONSTANTE.ID_TIPO_FORMA_PAGO.EFECTIVO).reduce((a, b) => a.MONTO + b.MONTO, 0);
        //var sumMonto = formasPago.reduce((a, b) => a.MONTO + b.MONTO, 0);
        var sumMonto = 0;
        formasPago.forEach(function (pago) {
            if (pago.MONTO !== "") {
                sumMonto = sumMonto + parseFloat(pago.MONTO);
            }
        });
        self.ImporteRecibido(sumMonto);
        //var importeRecibido = parseFloat(e.currentTarget.value);
        var totalPagar = parseFloat(_VentaVM.TotalPagar());
        if (self.ImporteRecibido() > totalPagar) {
            _VentaVM.Devolucion(self.ImporteRecibido() - totalPagar);
        } else {
            _VentaVM.Devolucion(0.0);
        }
    }

}

$.fn.CantidadArticuloEvents = function () {
    $(this).unbind("paste").unbind("keydown").unbind("keypress").unbind("keyup").unbind("blur");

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

            _VentaVM.CalculoTotalesArticulo(item);
        }


    });

    $(this).on("blur", function (e) {

        var item = ko.contextFor(this).$data;
        var cantidad = e.currentTarget.value == '' ? 0 : parseInt(item.CANTIDAD());
        var cantidadLimite = parseInt(item.CANTIDAD_LIMITE());

        if (cantidad <= 0) {
            item.CANTIDAD(1);
        } else if (cantidad > cantidadLimite) {
            item.CANTIDAD(cantidadLimite);
        }

        _VentaVM.CalculoTotalesArticulo(item);

    });

};

$.fn.PrecioArticuloEvents = function () {
    $(this).unbind("paste").unbind("keydown").unbind("keypress").unbind("keyup").unbind("blur");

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

            _VentaVM.CalculoTotalesArticulo(item);
        }


    });

    $(this).on("blur", function (e) {

        var item = ko.contextFor(this).$data;

        var precioVenta = e.currentTarget.value == '' ? 0 : parseFloat(item.PRECIO_VENTA());
        var precioVentaLimite = parseFloat(item.PRECIO_LIMITE());
        if (precioVenta <= 0 || precioVenta < precioVentaLimite) {
            precioVenta = precioVentaLimite;
            item.PRECIO_VENTA(precioVenta);
            _VentaVM.CalculoTotalesArticulo(item);
        }

    });

};

$.fn.DescuentoArticuloEvents = function () {
    $(this).unbind("paste").unbind("keydown").unbind("keypress").unbind("keyup").unbind("blur");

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

            _VentaVM.CalculoTotalesArticulo(item);
        }

    });

    $(this).on("blur", function (e) {

        var item = ko.contextFor(this).$data;

        var descuento = e.currentTarget.value == '' ? 0 : parseFloat(e.currentTarget.value);
        var totalPrecioVenta = parseFloat(item.TOTAL_PRECIO_VENTA());
        if (descuento > totalPrecioVenta) {
            descuento = totalPrecioVenta;
            item.DESCUENTO(descuento);
            _VentaVM.CalculoTotalesArticulo(item);
        }

    });

};

$.fn.ImporteRecibidoEvents = function () {
    $(this).unbind("paste").unbind("keydown").unbind("keypress").unbind("keyup").unbind("blur");
    var keydownEnable;
    var keyPaste;
    $(this).on("paste", function (e) {
        keyPaste = true;
        var value = "";
        if (e.originalEvent.clipboardData != undefined) {
            value = e.originalEvent.clipboardData.getData('text');
        } else {
            value = window.clipboardData.getData("Text");
        }

        return /^[0-9.]*$/g.test(value);
    });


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

        //if (e.currentTarget.value != '') {
        //    var importeRecibido = parseFloat(e.currentTarget.value);
        //    var totalPagar = parseFloat(_VentaVM.TotalPagar());
        //    if (importeRecibido > totalPagar) {
        //        _VentaVM.Devolucion(importeRecibido - totalPagar);
        //    } else {
        //        _VentaVM.Devolucion(0.0);
        //    }

        //}
        keyPaste = false;
        var item = ko.contextFor(this).$data;
        if (e.currentTarget.value != '') {
            item.MONTO(parseFloat(e.currentTarget.value));
        } else {
            item.MONTO(0);
        }
        _VentaVM.CalcularImpoteRecibido();

    });

    $(this).on("blur", function (e) {

        //if (e.currentTarget.value == '') {
        //    _VentaVM.Devolucion(0.0);
        //}
        if (keyPaste) {
            var item = ko.contextFor(this).$data;
            if (e.currentTarget.value != '') {
                item.MONTO(parseFloat(e.currentTarget.value));
            } else {
                item.MONTO(0);
            }
            _VentaVM.CalcularImpoteRecibido();
        }

    });

};