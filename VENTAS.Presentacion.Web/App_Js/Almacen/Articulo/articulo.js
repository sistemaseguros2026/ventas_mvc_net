var _ArticuloVM = new ArticuloVM();
$(document).ready(function () {

    ko.applyBindings(_ArticuloVM, document.getElementById("divArticulo"));
    _ArticuloVM.Buscar();
    _ArticuloVM.UnidadMedidaListar();
    _ArticuloVM.CategoriasListar();


    $("#txtNombreFiltro").on("keypress", function (event) {
        var key = event.keyCode || event.which;
        if (key == 13) {
            _ArticuloVM.Buscar();
        }
    });
    $("#ddlCategoriaFiltro,#ddlUnidadMedidaFiltro").on("change", function () {
        _ArticuloVM.Buscar();
    });
});

$("#divArticuloModal").ModalPopUp({
    title: "Registro de Articulo",
    fnOk: _ArticuloVM.Guardar,
    fnReady: function () {
        $("#frmArticulo").validate({
            rules: {
                txtNombre: { required: true },
                ddlCategoria: { required: true }
            }
        }).resetForm();
    }
});

$("#fuImagen").fileUpload({
    IsDragable: true,
    format: ".jpg,.jpeg,.png,.bmp",
    fileSize: 3,
    prepNameToSave: "legajo_foto"
});

function ArticuloVM() {
    var self = this;
    self.pageSize = 10;


    self.Grilla = ko.observable(new PaginationGridViewModel());
    self.Categorias = ko.observableArray([]);
    self.UnidadesMedida = ko.observableArray([]);

    self.Articulo = ko.observable({});
    self.ArticuloDefault = function () {
        self.Articulo({
            ID_ARTICULO: ko.observable(""),
            ID_CATEGORIA: ko.observable(""),
            ID_CATEGORIA_NOMBRE: ko.observable(""),
            ID_UNIDAD_MEDIDA: ko.observable(""),
            ID_UNIDAD_MEDIDA_NOMBRE: ko.observable(""),
            NOMBRE: ko.observable(""),
            DESCRIPCION: ko.observable(""),
            CODIGO: ko.observable(""),
            IMAGEN: ko.observable(),
            IMAGEN_BASE64: ko.observable(""),
            ESTADO: ko.observable(),
            ESTADO_NOMBRE: ko.observable("")
        });
    };




    //LISTAR
    self.Grilla().PaginationListar = function () {

        self.Grilla().Data([]);
        AjaxRequest({
            url: '/Almacen/Articulo/ListarPaginado',
            progress: true,
            data: {
                Data: {
                    NOMBRE: $("#txtNombreFiltro").val(),
                    ID_CATEGORIA: $("#ddlCategoriaFiltro").val() == '' ? null : $("#ddlCategoriaFiltro").val(),
                    ID_UNIDAD_MEDIDA: $("#ddlUnidadMedidaFiltro").val() == '' ? null : $("#ddlUnidadMedidaFiltro").val()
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
    //CATEGORIA LISTAR
    self.CategoriasListar = function () {

        self.Categorias([]);
        AjaxRequest({
            url: '/Almacen/Categoria/Listar',
            success: function (response) {
                $.each(response, function (i, v) {
                    self.Categorias.push(v);
                });

            }
        });

    };

    //UNIDADES DE MEDIDA LISTAR
    self.UnidadMedidaListar = function () {

        self.UnidadesMedida([]);
        AjaxRequest({
            url: '/Almacen/UnidadMedida/Listar',
            success: function (response) {
                $.each(response, function (i, v) {
                    self.UnidadesMedida.push(v);
                });

            }
        });

    };

    //EVENTOS
    //self.CategoriaChange = function() {

    //}; 

    //ACCIONES
    self.Buscar = function () {
        self.Grilla().PaginationListar();

    }
    self.Nuevo = function () {

        self.ArticuloDefault();
        $("#fuImagen").fileUpload("clear");
        $("#divArticuloModal").ModalPopUp("show");


    }
    self.Editar = function (item) {

        self.Articulo(ko.mapping.fromJS(item));
        $("#fuImagen").fileUpload("clear");
        if (item.IMAGEN != null || item.IMAGEN != '') {
            $("#fuImagen").fileUpload("setBase64", item.IMAGEN);
        }
        $("#divArticuloModal").ModalPopUp("show");

    }
    self.Eliminar = function (item) {


        MessageConfirm({
            message: "Está seguro de elininar el registro?",
            fnOk: function () {

                var request = item;

                AjaxRequest({
                    url: "/Almacen/Articulo/Delete",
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


        if ($("#frmArticulo").valid()) {

            MessageConfirm({
                message: "Está seguro de guardar el registro?",
                fnOk: function () {

                    var request = ko.mapping.toJS(self.Articulo);
                    var url = "/Almacen/Articulo/Insert";
                    if (request.ID_ARTICULO != "")
                        url = "/Almacen/Articulo/Update";


                    var image = $("#fuImagen").fileUpload("getFile");
                    request.IMAGEN = null;
                    if (image.file != null && image.base64) {
                        request.IMAGEN = image.base64;//request.IMAGEN_BASE64 = image.base64;
                    }

                    AjaxRequest({
                        url: url,
                        data: request,
                        success: function (response) {

                            MessageAlert({
                                message: "Se ha registrado con éxito.",
                                fnOk: function () {
                                    $("#divArticuloModal").ModalPopUp("hide");
                                    self.Grilla().PaginationListar();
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
            NOMBRE: $("#txtNombreFiltro").val().trim(),
            ID_CATEGORIA: $("#ddlCategoriaFiltro").val() == '' ? null : $("#ddlCategoriaFiltro").val(),
            ID_UNIDAD_MEDIDA: $("#ddlUnidadMedidaFiltro").val() == '' ? null : $("#ddlUnidadMedidaFiltro").val()
        };
        DownloadFileManagerByUrl("/Almacen/Articulo/Excel", parameters);
    };
}

