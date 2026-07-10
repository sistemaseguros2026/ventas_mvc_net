var _ProveedorVM = new ProveedorVM();
$(document).ready(function () {

    ko.applyBindings(_ProveedorVM, document.getElementById("divProveedor"));
    _ProveedorVM.Buscar();
    $("#txtNombreFiltro").on("keypress", function (event) {
        var key = event.keyCode || event.which;
        if (key == 13) {
            _ProveedorVM.Buscar();
        }
    });
   
});

$("#divProveedorModal").ModalPopUp({
    title: "Registro de Proveedor",
    fnOk: _ProveedorVM.Guardar,
    fnReady: function () {
        $("#frmProveedor").validate({
            rules: {
                txtNombre: { required: true },
                txtRuc: { required: true }
            }
        }).resetForm();
    }
});


function ProveedorVM() {
    var self = this;
    self.pageSize = 10;


    self.Grilla = ko.observable(new PaginationGridViewModel());
   
    self.Proveedor = ko.observable({});
    self.ProveedorDefault = function () {
        self.Proveedor({
            ID_PROVEEDOR: ko.observable(""),
            NOMBRE: ko.observable(""),
            ID_TIPO_DOCUMENTO: ko.observable("3"),
            ID_TIPO_DOCUMENTO_NOMBRE: ko.observable(""),
            NUMERO_DOCUMENTO: ko.observable(""),
            ID_REPRESENTANTE: ko.observable(""),
            ID_REPRESENTANTE_NOMBRE: ko.observable(""),
            DIRECCION: ko.observable(""),
            TELEFONO: ko.observable(""),
            EMAIL: ko.observable(""),
            ESTADO: ko.observable(),
            ESTADO_NOMBRE: ko.observable("")
        });
    };




    //LISTAR
    self.Grilla().PaginationListar = function () {

        self.Grilla().Data([]);
        AjaxRequest({
            url: '/Compras/Proveedor/ListarPaginado',
            progress: true,
            data: {
                Data: {
                    NOMBRE: $("#txtNombreFiltro").val().trim()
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
    
    self.Buscar = function () {
        self.Grilla().PaginationListar();

    }
    self.Nuevo = function () {

        self.ProveedorDefault();
        $("#divProveedorModal").ModalPopUp("show");


    }
    self.Editar = function (item) {

        self.Proveedor(ko.mapping.fromJS(item));
        $("#divProveedorModal").ModalPopUp("show");

    }
    self.Eliminar = function (item) {


        MessageConfirm({
            message: "Está seguro de elininar el registro?",
            fnOk: function () {

                var request = item;

                AjaxRequest({
                    url: "/Compras/Proveedor/Delete",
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


        if ($("#frmProveedor").valid()) {

            MessageConfirm({
                message: "Está seguro de guardar el registro?",
                fnOk: function () {

                    var request = ko.mapping.toJS(self.Proveedor);
                    var url = "/Compras/Proveedor/Insert";
                    if (request.ID_PROVEEDOR != "")
                        url = "/Compras/Proveedor/Update";


                    AjaxRequest({
                        url: url,
                        data: request,
                        success: function (response) {

                            MessageAlert({
                                message: "Se ha registrado con éxito.",
                                fnOk: function () {
                                    $("#divProveedorModal").ModalPopUp("hide");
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
            NOMBRE: $("#txtNombreFiltro").val().trim()
        };
        DownloadFileManagerByUrl("/Compras/Proveedor/Excel", parameters);
    };
}

