var _CategoriaVM = new CategoriaVM();
$(document).ready(function () {

    ko.applyBindings(_CategoriaVM, document.getElementById("divCategoria"));
    _CategoriaVM.Buscar();
    $("#txtNombreFiltro").on("keypress", function (event) {
        var key = event.keyCode || event.which;
        if (key == 13) {
            _CategoriaVM.Buscar();
        }
    });
});

$("#divCategoriaModal").ModalPopUp({
    title: "Registro de Categoria",
    fnOk: _CategoriaVM.Guardar,
    fnReady: function () {
        $("#frmCategoria").validate({
            rules: {
                txtCategoria: { required: true }
            }
        }).resetForm();
    }
});



function CategoriaVM() {
    var self = this;
    self.pageSize = 10;

   
    self.Grilla = ko.observable(new PaginationGridViewModel());
    
    self.Categoria = ko.observable({});
    self.CategoriaDefault = function () {
        self.Categoria({
            ID_CATEGORIA: ko.observable(""),
            NOMBRE: ko.observable(""),
            ESTADO: ko.observable()
        });
    };

    

    
    //LISTAR
    self.Grilla().PaginationListar = function () {

        self.Grilla().Data([]);
        AjaxRequest({
            url: '/Almacen/Categoria/ListarPaginado',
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

        self.CategoriaDefault();
        $("#divCategoriaModal").ModalPopUp("show");
        

    }
    self.Editar = function (item) {

        self.Categoria(ko.mapping.fromJS(item));
        $("#divCategoriaModal").ModalPopUp("show");

    }
    self.Eliminar = function (item) {

        
        MessageConfirm({
            message: "Está seguro de elininar el registro?",
            fnOk: function () {

                var request = item;

                AjaxRequest({
                    url: "/Almacen/Categoria/Delete",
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

        if ($("#frmCategoria").valid()) {

            MessageConfirm({
                message: "Está seguro de guardar el registro?",
                fnOk: function () {
                    
                    var request = ko.mapping.toJS(self.Categoria);
                    var url = "/Almacen/Categoria/Insert";
                    if (request.ID_CATEGORIA != "")
                        url = "/Almacen/Categoria/Update";

                    AjaxRequest({
                        url: url,
                        data: request,
                        success: function (response) {

                            MessageAlert({
                                message: "Se ha registrado con éxito.",
                                fnOk: function () {
                                    $("#divCategoriaModal").ModalPopUp("hide");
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
        DownloadFileManagerByUrl("/Almacen/Categoria/Excel", parameters);
    };
}

