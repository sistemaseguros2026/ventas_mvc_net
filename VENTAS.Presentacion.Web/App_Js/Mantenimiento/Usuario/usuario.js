var _UsuarioVM = new UsuarioVM();
$(document).ready(function () {
    _UsuarioVM.UsuarioDefault();
    ko.applyBindings(_UsuarioVM, document.getElementById("divUsuario"));

    _UsuarioVM.Buscar();
    _UsuarioVM.EmpleadoListar();
    _UsuarioVM.RolListar();

    $("#frmUsuario").validate({
        rules: {
            txtUsuario: { required: true },
            txtContrasenia: { required: true }
        }
    });

    $("#txtUsuarioFiltro").on("keypress", function (event) {
        var key = event.keyCode || event.which;
        if (key == 13) {
            _UsuarioVM.Buscar();
        }
    });

});

$('#treeMenu').ace_tree({
    multiSelect: true,
    //    cacheItems: true,
    'open-icon': 'ace-icon tree-minus',
    'close-icon': 'ace-icon tree-plus',
    'itemSelect': true,
    'folderSelect': false,
    'selected-icon': 'ace-icon fa fa-check',
    'unselected-icon': 'ace-icon fa fa-times',
    loadingHTML: '<div class="tree-loading"><i class="ace-icon fa fa-refresh fa-spin blue"></i></div>'
});
$('#treeMenu').html('<!--ko foreach:_UsuarioVM.Menu()-->\
                    <li class="tree-branch tree-open" role="treeitem" aria-expanded="true">\
                        <div class="tree-branch-header">\
                            <span class="tree-branch-name">\
                                <i class="icon-folder ace-icon tree-minus"></i>\
                                <span class="tree-label" data-bind="text:NOMBRE"></span>\
                            </span>\
                        </div>\
                        <ul class="tree-branch-children" role="group">\
                            <!--ko foreach:HIJOS()-->\
                            <li class="tree-item" role="treeitem" data-bind="css:{\'tree-selected\':ESTADO()==1},click:_UsuarioVM.MenuSelected">\
                                <span class="tree-item-name">\
                                    <i class="icon-item ace-icon fa fa-times"></i>\
                                    <span class="tree-label" data-bind="text:NOMBRE"></span>\
                                </span>\
                            </li>\
                            <!-- /ko -->\
                        </ul>\
                    </li>\
                    <!-- /ko -->');



function UsuarioVM() {
    var self = this;

    //VARIABLES
    self.Grilla = ko.observable(new PaginationGridViewModel());
    self.Sucursal = ko.observableArray([]);
    self.Empleados = ko.observableArray([]);
    self.Roles = ko.observableArray([]);
    self.SucursalSelectedList = ko.observableArray([]);
    self.SucursalSelected = ko.observable();
    self.Menu = ko.observableArray([]);
    self.Usuario = ko.observable({});
    self.UsuarioDefault = function () {
        self.Sucursal([]);
        self.SucursalSelectedList([]);
        self.SucursalSelected("");
        self.Menu([]);
        self.Usuario({
            ID_USUARIO: ko.observable(""),
            ID_PERSONA: ko.observable(""),
            ID_ROL: ko.observable(""),
            USUARIO: ko.observable(""),
            CONTRASENIA: ko.observable(""),
            ESTADO: ko.observable(CONF.CONSTANTE.ESTADO.ACTIVO),
        });
    };


    //USUARIOS LISTAR
    self.Grilla().PaginationListar = function () {

        self.Grilla().Data([]);
        AjaxRequest({
            url: '/Mantenimiento/Usuario/ListarPaginado',
            progress: true,
            data: {
                Data: {
                    USUARIO: $("#txtUsuarioFiltro").val()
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
    //SUCURSAL LISTAR
    self.SucursalListar = function () {

        self.Sucursal([]);
        AjaxRequest({
            url: '/Mantenimiento/Usuario/SucursalListar',
            data: { ID_USUARIO: self.Usuario().ID_USUARIO() },
            success: function (response) {
                self.Sucursal(ko.mapping.fromJS(response)());

                self.SucursalSelectedList([]);
                $.each(self.Sucursal(), function (index, row) {
                    if (row.ESTADO() == 1) {
                        self.SucursalSelectedList.push(ko.mapping.toJS(row));
                    };

                });
            }
        });

    }
    //MENU LISTAR
    self.MenuListar = function () {
        self.Menu([]);

        if (self.SucursalSelected() != "" && self.SucursalSelected() != undefined) {
            AjaxRequest({
                url: '/Mantenimiento/Usuario/MenuListar',
                data: { ID_USUARIO_SUCURSAL: self.SucursalSelected() },
                success: function (response) {
                    self.Menu(ko.mapping.fromJS(response));

                }
            });
        }

    };

    //ROLES
    self.RolListar = function () {

        self.Roles([]);
        AjaxRequest({
            url: '/Mantenimiento/Enumerado/Listar',
            data: { CODIGO_ENUMERADO: "ID_ROL" },

            success: function (response) {
                $.each(response, function (i, v) {
                    self.Roles.push(v);
                });

            }
        });

    };

    //EMPLEADOS
    self.EmpleadoListar = function () {

        self.Empleados([]);
        AjaxRequest({
            url: '/Mantenimiento/Persona/EmpleadoSucursalListar',
            data: { ID_PERSONA: null,ID_SUCURSAL:null},

            success: function (response) {
                
                $.each(response, function (i, v) {
                    self.Empleados.push(v);
                });

            }
        });

    };
    //EVENTOS CONTROLES
    self.SucursalListChange = function () {
        self.MenuListar();
    };
    self.MenuSelected = function (item, event) {

        event.stopPropagation();
        item.ESTADO(item.ESTADO() == null ? 1 : (item.ESTADO() == 1 ? 0 : 1));

        self.GuardarMenu(ko.mapping.toJS(item));
    };
    self.SucursalEstadoChecked = function (item, event) {

        item.ESTADO(event.target.checked == true ? 1 : 0);
        self.GuardarSucursal(item);

        return true;
    };
    self.SucursalPrincipalChecked = function (item) {
        var checked = event.target.checked;

        $.each(self.Sucursal(), function (index, row) {
            row.PRINCIPAL(false);
        });

        item.PRINCIPAL(event.target.checked);
        self.GuardarSucursal(item);
        return true;
    };
    self.EstadoSelected = function (item, event) {
        self.Usuario().ESTADO(event.target.checked == true ? 1 : 0);
        return true;
    };

    //ACCIONES
    self.Buscar = function () {
        self.Grilla().PaginationListar();
    };
    self.Nuevo = function () {

        self.UsuarioDefault();
        self.ResetTab();
        $("#divBusqueda").hide();
        $("#divMantenimiento").show();


    };
    self.Editar = function (item) {

        self.Usuario(ko.mapping.fromJS(item));
        self.SucursalListar();
        self.ResetTab();
        $("#divBusqueda").hide();
        $("#divMantenimiento").show();


    };
    self.Cancelar = function () {


        _UsuarioVM.Buscar();
        $("#divBusqueda").show();
        $("#divMantenimiento").hide();



    };
    self.Eliminar = function (item) {


        MessageConfirm({
            message: "Está seguro de elininar el registro?",
            fnOk: function () {

                var request = item;

                AjaxRequest({
                    url: "/Mantenimiento/Usuario/Delete",
                    data: request,
                    success: function (response) {

                        MessageAlert({
                            message: "Se ha eliminado con éxito.",
                            fnOk: function () {
                                //AjaxRedirectPost("/App/LogOff");
                                self.Buscar();
                            }
                        });

                    }
                });


            }
        });

    };
    self.Guardar = function () {

        if ($("#frmUsuario").valid()) {



            MessageConfirm({
                message: "Está seguro de guardar los datos?",
                fnOk: function () {

                    var usuario = ko.mapping.toJS(self.Usuario);
                    var url = "/Mantenimiento/Usuario/Insert";

                    if (usuario.ID_USUARIO != "")
                        url = "/Mantenimiento/Usuario/Update";

                    AjaxRequest({
                        url: url,
                        data: usuario,
                        success: function (response) {

                            if (url == "/Mantenimiento/Usuario/Insert") {
                                self.Usuario().ID_USUARIO(response)
                                self.SucursalListar();
                            }

                            MessageAlert({
                                message: "Se ha guardado el usuario con éxito.",
                                fnOk: function () {
                                    //$("#divUsuarioModal").ModalPopUp("hide");
                                    //self.Grilla().PaginationListar();
                                    //self.Buscar();
                                }
                            });

                        }
                    });


                }
            });

        }
    };
    self.GuardarSucursal = function (sucursalObservable) {

        if (sucursalObservable.ID_USUARIO_SUCURSAL() == null) {
            sucursalObservable.ID_USUARIO(self.Usuario().ID_USUARIO());
        }

        var sucursal = ko.mapping.toJS(sucursalObservable);
        AjaxRequest({
            url: "/Mantenimiento/Usuario/SucursalGuardar",
            data: sucursal,
            success: function (response) {
                if (sucursalObservable.ID_USUARIO_SUCURSAL() == null) {
                    sucursalObservable.ID_USUARIO_SUCURSAL(response);
                };

                self.SucursalSelectedList([]);
                $.each(self.Sucursal(), function (index, row) {
                    if (row.ESTADO() == 1) {
                        self.SucursalSelectedList.push(ko.mapping.toJS(row));
                    };

                });

            }
        });

    };
    self.GuardarMenu = function (menu) {

        AjaxRequest({
            url: "/Mantenimiento/Usuario/SucursalMenuGuardar",
            data: { ID_USUARIO_SUCURSAL: _UsuarioVM.SucursalSelected(), ID_MENU: menu.ID_MENU, ESTADO: menu.ESTADO },
        });

    };
    self.Excel = function () {

        var parameters = {
            USUARIO: $("#txtUsuarioFiltro").val()
        };
        DownloadFileManagerByUrl("/Mantenimiento/Usuario/Excel", parameters);
    };
    self.ResetTab = function () {

        var tabActive = $("#myTab li.active");
        var tabFirst = $("#myTab li")[0];


        $(tabFirst).addClass("active");
        tabActive.removeClass("active");


        var tabContent = $("div.tab-content");
        tabContent.find("div.active").removeClass("active in");
        var tabFirst = $("div.tab-content").children()[0];
        $(tabFirst).addClass("active in");

    };
}

