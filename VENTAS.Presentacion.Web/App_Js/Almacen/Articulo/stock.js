var _StockVM = new StockVM();
$(document).ready(function () {

    ko.applyBindings(_StockVM, document.getElementById("divStock"));

    _StockVM.BuscarArticulos();

    $("#txtArticuloNombre").on("keypress", function (event) {
        var key = event.keyCode || event.which;
        if (key == 13) {
            _StockVM.BuscarArticulos();
        }
    });


});

$("#divArticuloModal").ModalPopUp({
    title: "Registro de Stock",
    fnOk: _StockVM.Guardar,
    fnReady: function () {
        $("#txtStockTotal").NumeroEntero();
        $("#txtStockMinimo").NumeroEntero();
        $("#txtPrecioVentaPublico").NumeroDecimal();
        $("#txtPrecioDistribuidor").NumeroDecimal();

        $("#frmArticulo").validate({
            rules: {
                txtStockTotal: { required: true },
                txtStockMinimo: { required: true },
                txtPrecioVentaPublico: { required: true },
                txtPrecioDistribuidor: { required: true }
            }
        }).resetForm();
    }
});

function StockVM() {
    var self = this;
    self.Articulos = ko.observable(new PaginationGridViewModel());
    self.Articulo = ko.observable({});
    self.ConStock = ko.observable(false);
    self.SinStock = ko.observable(false);
    self.StockMinimo = ko.observable(false);

    //ARTICULOS
    //ARTICULOS BUSCAR
    self.Articulos().PaginationListar = function () {

        self.Articulos().Data([]);
        AjaxRequest({
            url: '/Almacen/Articulo/StockArticuloPaginado',
            progress: true,
            data: {
                Data: {
                    NOMBRE: $("#txtArticuloNombre").val(),
                    ID_SUCURSAL: CONF.PARAMETROS.USUARIO_SUCURSAL_SELECTED.ID_SUCURSAL,
                    CON_STOCK: self.ConStock(),
                    SIN_STOCK: self.SinStock(),
                    CON_STOCK_MINIMO: self.StockMinimo()
                },
                pageNumber: self.Articulos().pageNumber(),
                pageSize: self.Articulos().pageSize
            },
            success: function (response) {

                self.Articulos().TotalPages(response.TotalPages);
                self.Articulos().TotalRows(response.TotalRows);
                self.Articulos().Data(response.Data);

            }
        });

    };

    self.BuscarArticulos = function () {
        self.Articulos().pageNumber(1);
        self.Articulos().PaginationListar();
    };
    self.ConStockSelected = function (item) {
        self.ConStock(event.target.checked);
        self.BuscarArticulos();
        return true;
    };

    self.SinStockSelected = function (item) {
        self.SinStock(event.target.checked);
        self.BuscarArticulos();
        return true;
    };

    self.StockMinimoSelected = function (item) {
        self.StockMinimo(event.target.checked);
        self.BuscarArticulos();
        return true;
    };

    self.Editar = function (item) {

        self.Articulo(ko.mapping.fromJS(item));
        $("#divArticuloModal").ModalPopUp("show");
    };

    self.Guardar = function () {

        if ($("#frmArticulo").valid()) {

            MessageConfirm({
                message: "Está seguro de guardar el registro?",
                fnOk: function () {

                    var request = ko.mapping.toJS(self.Articulo);
                    request.ID_SUCURSAL = CONF.PARAMETROS.USUARIO_SUCURSAL_SELECTED.ID_SUCURSAL;
                    AjaxRequest({
                        url: "/Almacen/Articulo/ActualizarStock",
                        data: request,
                        success: function (response) {

                            $("#divArticuloModal").ModalPopUp("hide");
                            self.Articulos().PaginationListar();

                        }
                    });


                }
            });

        }
    };
    self.Excel = function () {

        var parameters = {
            NOMBRE: $("#txtArticuloNombre").val(),
            ID_SUCURSAL: CONF.PARAMETROS.USUARIO_SUCURSAL_SELECTED.ID_SUCURSAL,
            CON_STOCK: self.ConStock(),
            SIN_STOCK: self.SinStock(),
            CON_STOCK_MINIMO: self.StockMinimo()
        };
        DownloadFileManagerByUrl("/Almacen/Articulo/ExcelStock", parameters);
    };
    self.kardex = function (item) {
        
        var parameters = {
            ID_ARTICULO: item.ID_ARTICULO,
            ID_SUCURSAL: CONF.PARAMETROS.USUARIO_SUCURSAL_SELECTED.ID_SUCURSAL,
            NOMBRE_ARTICULO: item.NOMBRE,
            CODIGO_ARTICULO: item.CODIGO,
            RAZON_SOCIAL: CONF.PARAMETROS.USUARIO_SUCURSAL_SELECTED.RAZON_SOCIAL,
            DIRECCION: CONF.PARAMETROS.USUARIO_SUCURSAL_SELECTED.DIRECCION,
            TELEFONO: CONF.PARAMETROS.USUARIO_SUCURSAL_SELECTED.TELEFONO,
            UBIGEO_DESC: CONF.PARAMETROS.USUARIO_SUCURSAL_SELECTED.UBIGEO_DESC

        };
        DownloadFileManagerByUrl("/Almacen/Articulo/Kardex", parameters);
    };
};