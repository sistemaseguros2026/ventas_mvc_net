var _PedidoVM = new PedidoVM();
_PedidoVM.PedidoDefault();
_PedidoVM.ClienteDefault();

$(document).ready(function () {

    ko.applyBindings(_PedidoVM, document.getElementById("divPedido"));

    $("#txtFechaPedidoFiltro").val(moment().format('DD/MM/YYYY'));
    //_PedidoVM.Buscar();
    _PedidoVM.InicializarDataTablePedidos();
    _PedidoVM.BuscarArticulos();
    _PedidoVM.ComprobantesListar();
    _PedidoVM.TipoVentaListar();
    _PedidoVM.EmpleadosListar();
    _PedidoVM.DepartamentoListar(_PedidoVM.Departamentos);
    _PedidoVM.TipoDocumentoListar();

    $(".date").datetimepicker({
        format: 'DD/MM/YYYY',
        locale: 'es'

    });

    $("#txtArticuloNombre").on("keypress", function (event) {
        var key = event.keyCode || event.which;
        if (key == 13) {
            _PedidoVM.BuscarArticulos();
        }
    });

    $("#txtNroPedidoFiltro").on("keypress", function (e) {

        var key = event.keyCode || event.which;
        if (key == 13) {
            //_PedidoVM.Buscar();
            _PedidoVM.InicializarDataTablePedidos();
        }
    });


    $("#frmPedido").validate({
        rules: {
            txtFechaPedido: { required: true },
            ddlTipoVenta: { required: true }
        }
    });



});
//Registrar Pedido Modal
$("#divRegistrarPedido").ModalPopUp({
    title: "Registrar Pedido",
    buttons: function () {
        return '<button name="btnOkPopUp" id="btnRegistrarPedidoAceptar" type="button" class="btn btn-success btn-sm" data-bind="click:_PedidoVM.RegistrarPedidoAceptar"><i class="fa fa-save"></i>&ensp;Aceptar</button>\
                 <button class="btn btn-sm btn-grey" title="Imprimir" data-bind="click:_PedidoVM.PrintComprobante,visible:_PedidoVM.Pedido().ID_PEDIDO()!=\'\'"><i class="ace-icon fa fa-print bigger-120"></i></button>\
                 <button name="btnCancelPopUp" class="btn btn-primary btn-sm" data-bind="click:_PedidoVM.SalirRegistrarPedido"><i class="fa fa-window-close"></i>&ensp; Salir</button>';


    },
    fnReady: function () {
        //if (_PedidoVM.Pedido().ID_PEDIDO() == "")
        _PedidoVM.SetDeafultUbigeo();

        _PedidoVM.ClienteAutoComplete();

        $("#frmRegistrarPedido").validate({
            rules: {
                ddlVendedor: { required: true },
                ddlDepartamento: { required: true },
                ddlProvincia: { required: true },
                ddlDistrito: { required: true },
                //ddlTipoVenta: { required: true },
                ddlComprobanteVenta: { required: true },
                ddlDiasCredito: { required: true }
            }
        }).resetForm();

    }
});

//Registrar Cliente Modal
$("#divClienteModal").ModalPopUp({
    title: "Registro de Cliente",
    fnOk: _PedidoVM.GuardarCliente,
    fnReady: function () {
        $('[data-rel=popover]').popover({ container: 'body', placement: 'right' });
        $("#txtNroDocumento").NumeroEntero();

        $("#frmCliente").validate({
            rules: {
                txtNroDocumento: { required: true, minlength: 8 },
                txtNombre: { required: true },
                txtApellidoPaterno: { required: true },
                //txtConNegocioRuc: { required: true, minlength: 11 },
                //txtConNegocioNombre: { required: true }
            },
            //messages: {
            //    txtConNegocioRuc: { minlength: "El número de RUC debe tener 11 dígitos" }
            //}
        }).resetForm();

        if (_PedidoVM.Cliente().ID_PERSONA() == "") {
            _PedidoVM.Cliente().ID_TIPO_DOCUMENTO(1);
            _PedidoVM.Cliente().ID_TIPO_PERSONA(CONF.CONSTANTE.ID_TIPO_PERSONA.PERSONA_NATURAL);
            _PedidoVM.TipoDocumentoHandle(_PedidoVM.Cliente().ID_TIPO_DOCUMENTO());

        } else {
            _PedidoVM.TipoDocumentoHandle(_PedidoVM.Cliente().ID_TIPO_DOCUMENTO());
        }

    }
});

$("#divDomicilioModal").ModalPopUp({
    title: "Registro de domicilios",
    fnOk: _PedidoVM.GuardarDomicilio,
    fnReady: function () {

        _PedidoVM.DepartamentosDomicilio(_PedidoVM.Departamentos());

        $("#frmDomicilio").validate({
            rules: {
                txtDomicilio: { required: true, maxlength: 100 },
                ddlDepartamentoDomicilio: { required: true },
                ddlProvinciaDomicilio: { required: true },
                ddlDistritoDomicilio: { required: true }

            },
            messages: {
                txtDomicilio: { maxlength: "La dirección debe tener como máximo 100 caracteres" }
            }
        }).resetForm();

        //if (_PedidoVM.Domicilio().ACCION() == "E") {
        //    _PedidoVM.SetDefaultUbigeoDomicilio();
        //}

        //if (_PersonaVM.DomicilioTemp != null) {
        //    _PersonaVM.Domicilio(_PersonaVM.DomicilioTemp);
        //    //_PersonaVM.SetDefaultUbigeoDomicilio();
        //}
    }
});
function PedidoVM() {
    var self = this;
    self.tblPedido = null;
    self.UbigeoDeaful = {};

    self.Grilla = ko.observable(new PaginationGridViewModel());


    self.SubTotal = ko.observable(0.0);
    self.Impuesto = ko.observable(0.0);
    self.Descuento = ko.observable(0.0);
    self.TotalPagar = ko.observable(0.0);
    self.ImporteRecibido = ko.observable(0.0);
    self.Devolucion = ko.observable(0.0);

    //Pedido
    //self.PedidoRegistrado = ko.observable(false);
    self.Pedido = ko.observable({});
    self.PedidoDetalle = ko.observableArray([]);
    self.PedidoDefault = function () {

        self.Pedido({
            ID_INSERT: GetRandonId(CONF.PARAMETROS.USUARIO_SUCURSAL_SELECTED.ID_SUCURSAL),
            ID_PEDIDO: ko.observable(""),
            ID_VENTA: ko.observable(""),
            ID_CLIENTE: ko.observable(""),
            CLIENTE_NOMBRE: ko.observable(""),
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
    /*self.Grilla().PaginationListar = function () {

        self.Grilla().Data([]);
        AjaxRequest({
            url: '/Ventas/Pedido/ListarPaginado',
            data: {
                Data: {
                    ID_SUCURSAL: CONF.PARAMETROS.USUARIO_SUCURSAL_SELECTED.ID_SUCURSAL,
                    NUMERO_PEDIDO: $("#txtNroPedidoFiltro").val() == "" ? null : $("#txtNroPedidoFiltro").val(),
                    FECHA_PEDIDO: $("#txtFechaPedidoFiltro").val().trim() == "" ? null : $("#txtFechaPedidoFiltro").val().trim()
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

    };*/

    //LISTAR CON DATATABLE SERVER-SIDE
    /***************************************************/
    self.InicializarDataTablePedidos = function () {

        if ($.fn.DataTable.isDataTable("#tblPedido")) {
            $("#tblPedido").DataTable().destroy();
            $("#tblPedido tbody").empty();
        }

        self.tblPedido = $("#tblPedido").DataTable({
            processing: true,
            serverSide: true,
            searching: true,
            ordering: false,
            pageLength: 10,
            lengthMenu: [[10, 25, 50, 100], [10, 25, 50, 100]],
            ajax: {
                url: "/Ventas/Pedido/ListarDataTable",
                type: "POST",
                contentType: "application/json; charset=utf-8",
                data: function (d) {
                    return JSON.stringify({
                        draw: d.draw,
                        start: d.start,
                        length: d.length,
                        search: d.search,
                        order: d.order,
                        columns: d.columns,
                        filtro: {
                            ID_SUCURSAL: CONF.PARAMETROS.USUARIO_SUCURSAL_SELECTED.ID_SUCURSAL,
                            NUMERO_PEDIDO: $("#txtNroPedidoFiltro").val() === "" ? null : $("#txtNroPedidoFiltro").val(),
                            FECHA_PEDIDO: $("#txtFechaPedidoFiltro").val().trim() === "" ? null : $("#txtFechaPedidoFiltro").val().trim()
                        }
                    });
                },
                error: function () {
                    MessageError("Ocurrió un error al listar pedidos.");
                }
            },
            columns: [
                {
                    data: null,
                    className: "text-center",
                    orderable: false,
                    searchable: false,
                    render: function (data, type, row) {
                        var html = '<div class="hidden-sm hidden-xs action-buttons">';

                        if (row.ESTADO_PEDIDO == "1") {
                            html += '<a class="green btn-obtener-pedido" title="Obtener Pedido"><i class="ace-icon fa fa-pencil bigger-130"></i></a> ';
                        }

                        html += '<a class="green btn-imprimir-pedido" title="Imprimir"><i class="ace-icon fa fa-print bigger-130" style="color:#555555"></i></a> ';

                        if (row.ID_VENTA != null) {
                            html += '<a class="green btn-excel-pedido" title="Descargar Excel"><i class="ace-icon fa fa-file-excel-o bigger-130" style="color:#107c41"></i></a> ';
                        }

                        if (row.ESTADO_PEDIDO == "1") {
                            html += '<a class="red btn-eliminar-pedido" title="Eliminar Pedido"><i class="ace-icon fa fa-trash bigger-130"></i></a>';
                        }

                        html += '</div>';

                        return html;
                    }
                },
                {
                    data: null,
                    className: "text-center",
                    render: function (row) {
                        var tipo = "";
                        if (row.ID_TIPO_DOCUMENTO_CLIENTE == "1") tipo = "DNI:";
                        if (row.ID_TIPO_DOCUMENTO_CLIENTE == "6") tipo = "RUC:";
                        return tipo + (row.NUMERO_DOCUMENTO_CLIENTE || "");
                    }
                },
                {
                    data: null,
                    className: "text-left",
                    render: function (row) {
                        return ((row.NOMBRES_CLIENTE || "") + " " +
                            (row.APELLIDO_PATERNO_CLIENTE || "") + " " +
                            (row.APELLIDO_MATERNO_CLIENTE || "")).trim();
                    }
                },
                { data: "NUMERO_PEDIDO", className: "text-center" },
                { data: "FECHA_VENTA", className: "text-center" },
                {
                    data: "TOTAL_VENTA",
                    className: "text-center",
                    render: function (data) {
                        return formatoMilesDecimal(data || 0);
                    }
                },
                { data: "ID_TIPO_COMPROBANTE_NOMBRE", className: "text-right" },
                {
                    data: null,
                    className: "text-right",
                    render: function (row) {
                        var serie = row.SERIE_COMPROBANTE || "";
                        var numero = row.NUMERO_COMPROBANTE || "";
                        return serie || numero ? serie + "-" + numero : "";
                    }
                },
                {
                    data: null,
                    className: "text-right",
                    render: function (row) {
                        return ((row.NOMBRES_EMPLEADO || "") + " " +
                            (row.APELLIDO_PATERNO_EMPLEADO || "")).trim();
                    }
                }
            ],
            rowCallback: function (row, data) {
                if (data.DADO_BAJA) {
                    $(row).addClass("anulado");
                }
            },
            language: {
                processing: "Procesando...",
                search: "Buscar:",
                lengthMenu: "Mostrar _MENU_ registros",
                info: "Mostrando _START_ a _END_ de _TOTAL_ registros",
                infoEmpty: "Mostrando 0 a 0 de 0 registros",
                infoFiltered: "(filtrado de _MAX_ registros en total)",
                loadingRecords: "Cargando...",
                zeroRecords: "No se encontraron registros",
                emptyTable: "No se encontraron registros",
                paginate: {
                    first: "Primero",
                    previous: "Anterior",
                    next: "Siguiente",
                    last: "Último"
                }
            }
        });

        $("#tblPedido tbody").off("click", ".btn-obtener-pedido").on("click", ".btn-obtener-pedido", function () {
            var row = self.tblPedido.row($(this).closest("tr")).data();
            self.ObtenerPedido(row);
        });

        $("#tblPedido tbody").off("click", ".btn-imprimir-pedido").on("click", ".btn-imprimir-pedido", function () {
            var row = self.tblPedido.row($(this).closest("tr")).data();
            self.ImprimirItem(row);
        });

        $("#tblPedido tbody").off("click", ".btn-excel-pedido").on("click", ".btn-excel-pedido", function () {
            var row = self.tblPedido.row($(this).closest("tr")).data();
            self.ImprimirItemExcel(row);
        });

        $("#tblPedido tbody").off("click", ".btn-eliminar-pedido").on("click", ".btn-eliminar-pedido", function () {
            var row = self.tblPedido.row($(this).closest("tr")).data();
            self.EliminarPedido(row);
        });
    };

    self.RecargarDataTablePedidos = function () {
        if (self.tblPedido != null) {
            self.tblPedido.ajax.reload();
        } else {
            self.InicializarDataTablePedidos();
        }
    };

    self.Buscar = function () {
        self.RecargarDataTablePedidos();
    };

    self.ListaDiasCredito = ko.observableArray(CONF.CONSTANTE.DIAS_CREDITO);
    /***************************************************/
    self.Buscar = function () {
        self.Grilla().pageNumber(1);
        self.RecargarDataTablePedidos();
        //self.Grilla().PaginationListar();

    }
    self.Nuevo = function () {

        self.LimpiarDatos();
        $("#divPedidoBusqueda").hide();
        $("div.page-header").hide();
        $("#divPedidoMantenimiento").show();

    }
    self.Cancelar = function () {

        MessageConfirm({
            message: "Está seguro que desea salir?. Si ud. acepta se cancelarán los cambios que no haya guardado",
            fnOk: function () {
                //self.Grilla().PaginationListar();
                self.RecargarDataTablePedidos();
                $("#divPedidoBusqueda").show();
                $("div.page-header").show();
                $("#divPedidoMantenimiento").hide();
            }
        });


    }
    self.LimpiarDatos = function () {

        self.SubTotal(0.0);
        self.Impuesto(0.0);
        self.Descuento(0.0);
        self.TotalPagar(0.0);
        self.ImporteRecibido(0.0);
        self.Devolucion(0.0);

        self.PedidoDefault();
        self.PedidoDetalle([]);
        self.BuscarArticulos();
        $("#txtClienteAutoComplete-detalle").val("");
        //sel.Pedido().ID_TIPO_VENTA();
    }
    self.ObtenerPedido = function (pedido) {
        self.LimpiarDatos();
        AjaxRequest({
            url: '/Ventas/Pedido/Dar',
            data: { ID_PEDIDO: pedido.ID_PEDIDO },
            success: function (response) {

                //Se limpian los datos

                $("#divPedidoBusqueda").hide();
                $("div.page-header").hide();
                $("#divPedidoMantenimiento").show();

                //Se asignan los datos

                self.Pedido().ID_PEDIDO(response.ID_PEDIDO);
                self.Pedido().ID_CLIENTE(response.ID_CLIENTE);
                self.Pedido().CLIENTE_NOMBRE(response.CLIENTE_NOMBRE);
                self.Pedido().ID_SUCURSAL(response.ID_SUCURSAL);
                self.Pedido().NUMERO_PEDIDO(response.NUMERO_PEDIDO);
                self.Pedido().ID_TIPO_PEDIDO(response.ID_TIPO_PEDIDO);

                self.Pedido().FECHA_PEDIDO(response.FECHA_PEDIDO);//self.Pedido().FECHA_PEDIDO(moment().format('DD/MM/YYYY'));
                self.Pedido().PRECIO_VENTA(response.PRECIO_VENTA);
                self.Pedido().IMPUESTO(response.IMPUESTO);
                self.Pedido().ESTADO_PEDIDO(response.ESTADO_PEDIDO);
                self.Pedido().ESTADO(response.ESTADO);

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

                    if (_PedidoVM.Pedido().ID_TIPO_VENTA() == CONF.CONSTANTE.ID_TIPO_VENTA.CREDITO && item.PRECIO_VENTA < item.PRECIO_VENTA_CREDITO) {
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
                    data: { ID_PEDIDO: item.ID_PEDIDO, ID_SUCURSAL: CONF.PARAMETROS.USUARIO_SUCURSAL_SELECTED.ID_SUCURSAL },
                    success: function (response) {

                        MessageAlert({
                            message: "Se ha eliminado con éxito.",
                            fnOk: function () {
                                //self.Grilla().PaginationListar();
                                self.RecargarDataTablePedidos();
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
    //******************************************************************//
    self.Comprobantes = ko.observableArray([]);
    self.TipoVenta = ko.observableArray([]);
    self.Vendedores = ko.observableArray([]);
    self.Departamentos = ko.observableArray([]);
    self.Provincias = ko.observableArray([]);
    self.Distritos = ko.observableArray([]);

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
    self.DepartamentoListar = function (lista) {

        lista([]);
        //AjaxRequest({
        //    url: '/Ventas/Venta/ListarDepartamentos',
        //    success: function (response) {
        //        $.each(response, function (i, v) {
        //            lista.push(v);
        //        });

        //    }
        //});
        $.each(CONF.CONSTANTE.DEPARTAMENTOS, function (i, v) {
            lista.push(v);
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

    self.DepartamentosChange = function (vm, event) {
        //var dfd = jQuery.Deferred();
        self.ProvinciaListar(self.Provincias, self.Pedido().DEPARTAMENTO());

    }
    self.ProvinciasChange = function (vm, event) {

        self.DistritoListar(self.Distritos, self.Pedido().PROVINCIA());
    }
    self.SetDeafultUbigeo = function () {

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
        self.Pedido().DEPARTAMENTO(self.UbigeoDeaful.DEPARTAMENTO);
        $.when(self.ProvinciaListar(self.Provincias, self.Pedido().DEPARTAMENTO()))
        .then(function (response) {

            self.Pedido().PROVINCIA(self.UbigeoDeaful.PROVINCIA);

            $.when(self.DistritoListar(self.Distritos, self.Pedido().PROVINCIA()))
            .then(function (response) {

                self.Pedido().UBIGEO(self.UbigeoDeaful.DISTRITO);
            });
        });

        //self.DepartamentosChange();
        //setTimeout(function () {
        //     self.Pedido().PROVINCIA(self.UbigeoDeaful.PROVINCIA);
        //     self.ProvinciasChange();
        //     setTimeout(function () {
        //         self.Pedido().UBIGEO(self.UbigeoDeaful.DISTRITO);

        //     }, 500);
        // }, 500);

    }

    self.TipoVentaChange = function (vm, event) {

        if (_PedidoVM.Pedido().ID_TIPO_VENTA() == CONF.CONSTANTE.ID_TIPO_VENTA.CREDITO) {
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
        _PedidoVM.Pedido().DIAS_CREDITO(null);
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
    //******************************************************************//
    //ARTICULOS
    //ARTICULOS BUSCAR
    self.ArticulosBusqueda = ko.observable(new PaginationGridViewModel({ pageSize: 5 }));
    self.ArticulosBusqueda().PaginationListar = function () {

        self.ArticulosBusqueda().Data([]);
        AjaxRequest({
            url: '/Ventas/Venta/ArticuloListarPaginado',
            progress: true,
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
                }

                if (_PedidoVM.Pedido().ID_TIPO_VENTA() == CONF.CONSTANTE.ID_TIPO_VENTA.CREDITO) {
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

                if (_PedidoVM.Pedido().ID_TIPO_VENTA() == CONF.CONSTANTE.ID_TIPO_VENTA.CREDITO) {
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

    //****************************************************************************//
    //TIPO DOCUMENTO
    self.TipoDocumento = ko.observableArray([]);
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
        //self.Pedido().UBIGEO_TEMP("");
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

    //Autocomplete
    self.ClienteAutoComplete = function () {
        var $txtClienteAutoComplete = $("#txtClienteAutoComplete");
        var $txtClienteAutoCompleteDetalle = $("#txtClienteAutoComplete-detalle");
        $txtClienteAutoComplete.autocomplete({
            source: function (request, response) {

                var tipoDocumento = null;//CONF.CONSTANTE.TIPO_DOCUMENTO.DNI;
                if (self.Pedido().ID_TIPO_COMPROBANTE_VENTA() == "3" || self.Pedido().ID_TIPO_COMPROBANTE_VENTA() == "5") {
                    tipoDocumento = CONF.CONSTANTE.TIPO_DOCUMENTO.RUC;
                }

                AjaxRequest({
                    url: '/Ventas/Cliente/ListarAutoComplete',
                    async: false,
                    data: { NOMBRES: $txtClienteAutoComplete.val(), ID_TIPO_DOCUMENTO: tipoDocumento },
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
                        if (tipoDocumento != CONF.CONSTANTE.TIPO_DOCUMENTO.RUC) {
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
                            self.SetDeafultUbigeo();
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



        };
    }

    //Guardar
    self.GuardarCliente = function () {

        //if (self.Cliente().ID_TIPO_DOCUMENTO() == CONF.CONSTANTE.TIPO_DOCUMENTO.DNI && self.Cliente().VALIDADO_RENIEC() == false) {
        //    MessageAlertNew({
        //        type: "warning",
        //        title: "Aviso",
        //        message: "Debe realizar la búsqueda del DNI"
        //    });
        //    return false;
        //}

        //Valida Si va ha Generar Factura o Boleta
        if (self.Pedido().ID_TIPO_COMPROBANTE_VENTA() == CONF.CONSTANTE.ID_TIPO_COMPROBANTE_VENTA.FACTURA_ELECTRONICA.VALUE || self.Pedido().ID_TIPO_COMPROBANTE_VENTA() == CONF.CONSTANTE.ID_TIPO_COMPROBANTE_VENTA.FACTURA.VALUE) {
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
                    data: cliente,
                    success: function (response) {

                        
                        MessageAlertNew({
                            type: "success",
                            title: "Cliente registrado",
                            message: "Se ha registrado el cliente, relice la búsqueda nuevamente"
                        });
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
    //Eventos Guardar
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
    //****************************************************************************//
    self.SalirRegistrarPedido = function () {
        //Aqui Limpiar todo el formulario
        //self.LimpiarDatos();
        //if (self.Pedido().ID_PEDIDO() == "") {
        //    self.SubTotal(0.0);
        //    self.Impuesto(0.0);
        //    self.Descuento(0.0);
        //    self.TotalPagar(0.0);
        //    self.ImporteRecibido(0.0);
        //    self.Devolucion(0.0);
        //    self.PedidoDetalle([]);
        //}

        $("#divRegistrarPedido").ModalPopUp("hide");
    };
    self.PedidoPrint = function () {

        var parameters = {
            ID_PEDIDO: self.Pedido().ID_PEDIDO()
        };

        PrintComprobantes("/Ventas/Pedido/PedidoImprimir", parameters);

    }
    //REGISTRAR PEDIDO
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

        var datosValidos = $("#frmPedido").valid();

        if (!datosValidos) {
            MessageAlert({ message: "Debe ingresar los datos requeridos de los artículos." });
            return false;
        }

        if (self.Pedido().ID_PEDIDO() == "") {
            self.ClienteDefault();
            self.Pedido().ID_CLIENTE("");
            self.Pedido().CLIENTE_NOMBRE("");
        }

        $("#btnRegistrarPedidoAceptar").show();
        $("#divRegistrarPedido").ModalPopUp("show");
    }
    self.RegistrarPedidoAceptar = function () {

        var valido = $("#frmRegistrarPedido").valid();
        if (valido) {
            MessageConfirm({
                message: "Está seguro de Registrar el Pedido?",
                fnOk: function () {

                    $("#btnRegistrarPedidoAceptar").hide();
                    //Pedido
                    var pedido = ko.mapping.toJS(self.Pedido());
                    pedido.ID_TIPO_PEDIDO = CONF.CONSTANTE.ID_TIPO_PEDIDO.ORDEN_VENTA;
                    //pedido.ID_CLIENTE = pedido.ID_CLIENTE == "" ? null : pedido.ID_CLIENTE;
                    //pedido.FECHA_PEDIDO = self.Venta().FECHA_VENTA();
                    pedido.ESTADO_PEDIDO = CONF.CONSTANTE.ESTADO_PEDIDO.PEDIDO_PENDIENTE;
                    pedido.PRECIO_VENTA = self.TotalPagar();
                    pedido.IMPUESTO = self.Impuesto();

                    //Pedido Detalle
                    var pedidoDetalle = ko.mapping.toJS(self.PedidoDetalle());
                    pedido.PedidoDetalle = pedidoDetalle;

                    AjaxRequest({
                        url: "/Ventas/Pedido/Insert",
                        data: pedido,
                        success: function (response) {

                            self.Pedido().ID_PEDIDO(response.ID_PEDIDO);
                            self.Pedido().NUMERO_PEDIDO(response.NUMERO_PEDIDO);
                            MessageAlert({ icon: "information", message: "Se ha registrado el pedido N°:" + self.Pedido().NUMERO_PEDIDO() });
                            self.PedidoPrint();
                            self.BuscarArticulos();
                            
                            self.SalirRegistrarPedido();

                        },
                        fail: function (response) {
                            $("#btnRegistrarPedidoAceptar").show();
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

            _PedidoVM.CalculoTotalesArticulo(item);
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

            _PedidoVM.CalculoTotalesArticulo(item);
        }


    });

    $(this).on("blur", function (e) {

        var item = ko.contextFor(this).$data;

        var precioVenta = e.currentTarget.value == '' ? 0 : parseFloat(item.PRECIO_VENTA());
        var precioVentaLimite = parseFloat(item.PRECIO_LIMITE());
        if (precioVenta <= 0 || precioVenta < precioVentaLimite) {
            precioVenta = precioVentaLimite;
            item.PRECIO_VENTA(precioVenta);
            _PedidoVM.CalculoTotalesArticulo(item);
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

            _PedidoVM.CalculoTotalesArticulo(item);
        }

    });

    $(this).on("blur", function (e) {

        var item = ko.contextFor(this).$data;

        var descuento = e.currentTarget.value == '' ? 0 : parseFloat(e.currentTarget.value);
        var totalPrecioVenta = parseFloat(item.TOTAL_PRECIO_VENTA());
        if (descuento > totalPrecioVenta) {
            descuento = totalPrecioVenta;
            item.DESCUENTO(descuento);
            _PedidoVM.CalculoTotalesArticulo(item);
        }

    });

};

$.fn.ImporteRecibidoEvents = function () {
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

        if (e.currentTarget.value != '') {
            var importeRecibido = parseFloat(e.currentTarget.value);
            var totalPagar = parseFloat(_PedidoVM.TotalPagar());
            if (importeRecibido > totalPagar) {
                _PedidoVM.Devolucion(importeRecibido - totalPagar);
            } else {
                _PedidoVM.Devolucion(0.0);
            }

        }

    });

    $(this).on("blur", function (e) {

        if (e.currentTarget.value == '') {
            _PedidoVM.Devolucion(0.0);
        }

    });

};