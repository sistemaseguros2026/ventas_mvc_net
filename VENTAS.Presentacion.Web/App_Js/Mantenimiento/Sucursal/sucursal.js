var _SucursalVM = new SucursalVM();
$(document).ready(function () {

    ko.applyBindings(_SucursalVM, document.getElementById("divSucursal"));
    _SucursalVM.Buscar();

    

    $("#txtImpuesto").on("keypress", function (e) {
        return fnSoloNumeros(e, '.');
    });

    $("#txtRuc").on("keypress", function (e) {
        return fnSoloNumeros(e,null);
    });

    $("#txtTelefono").on("keypress", function (e) {
        return fnSoloNumeros(e,"- ");
    });

    $("#txtRazonSocialFiltro").on("keypress", function (e) {
        
        var key = event.keyCode || event.which;
        if (key == 13) {
            _SucursalVM.Buscar();
        }
    });

    
});

$("#divSucursalModal").ModalPopUp({
    title: "Registro de Sucursal",
    fnOk: _SucursalVM.Guardar,
    fnReady: function () {
        $("#frmSucursal").validate({
            rules: {
                txtRazonSocial: { required: true },
                txtRuc: { required: true },
                txtEmail:{correoValido:true}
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


function SucursalVM() {
    var self = this;
   
    self.Grilla = ko.observable(new PaginationGridViewModel());
    
    self.Sucursal = ko.observable({});
    self.SucursalDefault = function () {
        self.Sucursal({
            ID_SUCURSAL: ko.observable(""),
            RAZON_SOCIAL: ko.observable(""),
            RUC: ko.observable(""),
            IMPUESTO: ko.observable(0),
            DIRECCION: ko.observable(""),
            TELEFONO: ko.observable(""),
            EMAIL: ko.observable(""),
            ID_REPRESENTANTE: ko.observable(),
            LOGO: ko.observable(""),
            ESTADO: ko.observable(),
            ESTADO_NOMBRE: ko.observable("")
        });
    };

    

    
    //LISTAR
    self.Grilla().PaginationListar = function () {

        self.Grilla().Data([]);
        AjaxRequest({
            url: '/Mantenimiento/Sucursal/ListarPaginado',
            progress: true,
            data: {
                Data: {
                    RAZON_SOCIAL: $("#txtRazonSocialFiltro").val()
                    //RUC: $("#txtRucFiltro").val()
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

    }
    self.Buscar = function () {
        self.Grilla().PaginationListar();

    };
    self.Nuevo = function () {

        self.SucursalDefault();
        $("#fuImagen").fileUpload("clear");
        $("#divSucursalModal").ModalPopUp("show");


    };
    self.Editar = function (item) {

        self.Sucursal(ko.mapping.fromJS(item));
        $("#fuImagen").fileUpload("clear");
        if (item.LOGO != null || item.LOGO != '') {
            $("#fuImagen").fileUpload("setBase64", item.LOGO);
        }
        $("#divSucursalModal").ModalPopUp("show");

    };
    self.Eliminar = function (item) {


        MessageConfirm({
            message: "Está seguro de elininar el registro?",
            fnOk: function () {

                var request = item;

                AjaxRequest({
                    url: "/Mantenimiento/Sucursal/Delete",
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

    };
    self.Guardar = function () {

        if ($("#frmSucursal").valid()) {

            MessageConfirm({
                message: "Está seguro de guardar el registro?",
                fnOk: function () {

                    var request = ko.mapping.toJS(self.Sucursal);
                    var url = "/Mantenimiento/Sucursal/Insert";
                    if (request.ID_SUCURSAL != "")
                        url = "/Mantenimiento/Sucursal/Update";

                    var image = $("#fuImagen").fileUpload("getFile");
                    if (image.file != null && image.base64) {
                        request.LOGO = image.base64;//request.IMAGEN_BASE64 = image.base64;
                    }

                    AjaxRequest({
                        url: url,
                        data: request,
                        success: function (response) {

                            MessageAlert({
                                message: "Se ha registrado con éxito.",
                                fnOk: function () {
                                    $("#divSucursalModal").ModalPopUp("hide");
                                    self.Grilla().PaginationListar();
                                }
                            });

                        }
                    });


                }
            });

        }
    };
    self.Excel = function () {

        var parameters = {
            RAZON_SOCIAL: $("#txtRazonSocialFiltro").val()
            //RUC: $("#txtRucFiltro").val()
        };
        DownloadFileManagerByUrl("/Mantenimiento/Sucursal/Excel", parameters);
    };
}

