var _UnidadMedidaVM = new UnidadMedidaVM();
$(document).ready(function () {

    ko.applyBindings(_UnidadMedidaVM, document.getElementById("divUnidadMedida"));
    _UnidadMedidaVM.Buscar();
    $("#txtNombreFiltro").on("keypress", function (event) {
        var key = event.keyCode || event.which;
        if (key == 13) {
            _UnidadMedidaVM.Buscar();
        }
    });
});

$("#divUnidadMedidaModal").ModalPopUp({
    title: "Registro de Unidad de Medida",
    fnOk: _UnidadMedidaVM.Guardar,
    fnReady: function () {
        $("#frmUnidadMedida").validate({
            rules: {
                txtUnidadMedida: { required: true }
            }
        }).resetForm();
    }
});



function UnidadMedidaVM() {
    var self = this;
    self.pageSize = 10;

   
    self.Grilla = ko.observable(new PaginationGridViewModel());
    
    self.UnidadMedida = ko.observable({});
    self.UnidadMedidaDefault = function () {
        self.UnidadMedida({
            ID_UNIDAD_MEDIDA: ko.observable(""),
            NOMBRE: ko.observable(""),
            PREFIJO: ko.observable(""),
            ESTADO: ko.observable()
        });
    };

    

    
    //LISTAR
    self.Grilla().PaginationListar = function () {

        self.Grilla().Data([]);
        AjaxRequest({
            url: '/Almacen/UnidadMedida/ListarPaginado',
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

    }
    self.Buscar = function () {
        self.Grilla().PaginationListar();

    }
    self.Nuevo = function () {

        self.UnidadMedidaDefault();
        $("#divUnidadMedidaModal").ModalPopUp("show");
        

    }
    self.Editar = function (item) {

        self.UnidadMedida(ko.mapping.fromJS(item));
        $("#divUnidadMedidaModal").ModalPopUp("show");

    }
    self.Eliminar = function (item) {

        
        MessageConfirm({
            message: "Está seguro de elininar el registro?",
            fnOk: function () {

                var request = item;

                AjaxRequest({
                    url: "/Almacen/UnidadMedida/Delete",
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

        if ($("#frmUnidadMedida").valid()) {

            MessageConfirm({
                message: "Está seguro de guardar el registro?",
                fnOk: function () {

                    var request = ko.mapping.toJS(self.UnidadMedida);
                    var url = "/Almacen/UnidadMedida/Insert";
                    if (request.ID_UNIDAD_MEDIDA != "")
                        url = "/Almacen/UnidadMedida/Update";

                    AjaxRequest({
                        url: url,
                        data: request,
                        success: function (response) {

                            MessageAlert({
                                message: "Se ha registrado con éxito.",
                                fnOk: function () {
                                    $("#divUnidadMedidaModal").ModalPopUp("hide");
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
            NOMBRE: $("#txtNombreFiltro").val()
        };
        DownloadFileManagerByUrl("/Almacen/UnidadMedida/Excel", parameters);
    };
}

