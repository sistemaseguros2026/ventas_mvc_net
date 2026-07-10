var _PersonaVM = new PersonaVM();
_PersonaVM.PersonaDefault();
$(document).ready(function () {

    ko.applyBindings(_PersonaVM, document.getElementById("divPersona"));
    //_PersonaVM.Buscar();
    _PersonaVM.TipoDocumentoListar();
    _PersonaVM.CargoListar();
    _PersonaVM.SucursalListar();
    
    _PersonaVM.DepartamentoListar();
    _PersonaVM.DepartamentosFiltro(_PersonaVM.Departamentos());
    _PersonaVM.TipoClienteListar();
    _PersonaVM.ClasificacionClienteListar();
    _PersonaVM.EmpleadosListar();
    $("#txtNombreFiltro").on("keypress", function (event) {
        var key = event.keyCode || event.which;
        if (key == 13) {

            _PersonaVM.Buscar();
        }
    });
    //$("#txtConNegocioRuc").NumeroEntero();

});

$("#divPersonaModal").ModalPopUp({
    title: "Registro de Persona",
    fnOk: _PersonaVM.Guardar,
    fnReady: function () {

        $("#txtNroDocumento").NumeroEntero();

        $("#frmPersona").validate({
            rules: {
                txtNroDocumento: { required: true, minlength: 8 },
                txtNombre: { required: true },
                txtApellidoPaterno: { required: true }

            }
            //messages: {
            //    txtConNegocioRuc: { minlength: "El número de RUC debe tener 11 dígitos" }
            //}
        }).resetForm();

        if (_PersonaVM.Persona().ID_PERSONA() == "") {
            _PersonaVM.Persona().ID_TIPO_DOCUMENTO(1);
            _PersonaVM.Persona().ID_TIPO_PERSONA(CONF.CONSTANTE.ID_TIPO_PERSONA.PERSONA_NATURAL);
            _PersonaVM.TipoDocumentoHandle(_PersonaVM.Persona().ID_TIPO_DOCUMENTO());

        } else {
            _PersonaVM.TipoDocumentoHandle(_PersonaVM.Persona().ID_TIPO_DOCUMENTO());
        }

    }
});
$("#divEmpleadoModal").ModalPopUp({
    title: "Registro de Empleado",
    fnOk: _PersonaVM.GuardarEmpleado,
    fnReady: function () {

        $("#frmEmpleado").validate({
            rules: {
                txtEmpleadoSucursal: { required: true },
                txtEmpleadoCargo: { required: true },
                txtAlias: { required: true },

            }
        }).resetForm();

    }
});
$("#divDomicilioModal").ModalPopUp({
    title: "Registro de domicilios",
    fnOk: _PersonaVM.GuardarDomicilio,
    fnReady: function () {

        _PersonaVM.DepartamentosDomicilio(_PersonaVM.Departamentos());

        $("#frmDomicilio").validate({
            rules: {
                txtDomicilio: { required: true, maxlength: 100 },
                ddlDepartamentoDomicilio: { required: true },
                ddlProvinciaDomicilio: { required: true },
                ddlDistritoDomicilio: { required: true },
                txtReferencia: { required: true }

            },
            messages: {
                txtDomicilio: { maxlength: "La dirección debe tener como máximo 100 caracteres" },
                txtReferencia: { maxlength: "La dirección debe tener como máximo 500 caracteres" }
            }
        }).resetForm();

        //self.SetDefaultUbigeoDomicilio();
        
        if (_PersonaVM.Domicilio().ACCION() == "E") {
            _PersonaVM.SetDefaultUbigeoDomicilio();
        }

        //if (_PersonaVM.DomicilioTemp != null) {
        //    _PersonaVM.Domicilio(_PersonaVM.DomicilioTemp);
        //    //_PersonaVM.SetDefaultUbigeoDomicilio();
        //}
    }
});
$("#divTipoClienteModal").ModalPopUp({
    title: "Tipo de cliente",
    fnOk: _PersonaVM.GuardarTipoCliente,
    fnReady: function () {

    }
});
function PersonaVM() {
    var self = this;
    self.pageSize = 10;


    self.Grilla = ko.observable(new PaginationGridViewModel());
    //Array
    self.GrillaDireccion = ko.observableArray([]);//ko.observable(new PaginationGridViewModel());
    self.TipoDocumento = ko.observableArray([]);
    self.Cargos = ko.observableArray([]);
    self.ListaTipoCliente = ko.observableArray([]);
    self.Sucursales = ko.observableArray([]);
    self.Departamentos = ko.observableArray([]);
    self.DepartamentosDomicilio = ko.observableArray([]);
    self.ProvinciasDomicilio = ko.observableArray([]);
    self.DistritosDomicilio = ko.observableArray([]);
    self.ListaClasificacionCliente = ko.observableArray([]);
    self.Vendedores = ko.observableArray([]);
    
    self.DepartamentosFiltro = ko.observableArray([]);
    self.ProvinciasFiltro = ko.observableArray([]);
    self.DistritosFiltro = ko.observableArray([]);
    //Objetos
    self.Persona = ko.observable({});
    self.DomicilioTemp = {};
    self.Domicilio = ko.observable({});
    self.PersonaDefault = function () {
        self.Persona({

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
            ES_EMPLEADO: ko.observable(false),
            ID_EMPLEADO_SUCURSAL: ko.observable(""),
            ID_SUCURSAL: ko.observable(""),
            ID_SUCURSAL_NOMBRE: ko.observable(""),
            ID_CARGO: ko.observable(""),
            ID_CARGO_NOMBRE: ko.observable(""),
            NOMBRE_ALIAS: ko.observable(""),
            ESTADO_EMPLEADO: ko.observable(1),
            VALIDADO_RENIEC: ko.observable(false),
            ID_TIPO_CLIENTE: ko.observable(1),
            ID_VENDEDOR_SUCURSAL: ko.observable(),
            ID_CLASIFICACION_CLIENTE: ko.observable()

        });
    };
    self.DomicilioDefault = function () {
        self.Domicilio(ko.mapping.fromJS(
            {
                ID_PERSONA_DOMICILIO: null,
                ID_PERSONA: self.Persona().ID_PERSONA(),
                DIRECCION: null,
                PRINCIPAL: null,
                DEPARTAMENTO: "",
                PROVINCIA: "",
                UBIGEO: "",
                REFERENCIA:"",
                UBIGEO_TEMP: "",//se pone en un temporal debido a que cuando se muestra el modal se pierden en los combos anidados
                UBIGEO_DESC: "",
                ACCION: "N"
            }
            ));
    };
    //----
    //self.DepartamentoFiltro = ko.observable();
    //LISTAR
    self.Grilla().PaginationListar = function () {

        self.Grilla().Data([]);
        AjaxRequest({
            url: '/Mantenimiento/Persona/ListarPaginado',
            progress: true,
            data: {
                Data: {
                    NOMBRES: $("#txtNombreFiltro").val(),
                    CODIGO_DEPARTAMENTO: $("#ddlDepartamentoFiltro").val(),
                    CODIGO_PROVINCIA: $("#ddlProvinciaFiltro").val(),
                    CODIGO_DISTRITO: $("#ddlDistritoFiltro").val(),
                    ID_CLASIFICACION_CLIENTE: $("#ddlClasificacionClienteFitro").val()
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
    self.TipoClienteListar = function () {

        self.ListaTipoCliente([]);
        //AjaxRequest({
        //    url: '/Mantenimiento/Enumerado/Listar',
        //    data: { CODIGO_ENUMERADO: "ID_TIPO_CLIENTE" },

        //    success: function (response) {

        //        $.each(response, function (i, v) {
        //            self.ListaTipoCliente.push(v);
        //        });

        //    }
        //});
        $.each(CONF.CONSTANTE.ID_TIPO_CLIENTE, function (i, v) {
            self.ListaTipoCliente.push(v);
        });

    };
    self.ClasificacionClienteListar = function () {

        self.ListaClasificacionCliente([]);
        //AjaxRequest({
        //    url: '/Mantenimiento/Enumerado/Listar',
        //    data: { CODIGO_ENUMERADO: "ID_TIPO_CLIENTE" },

        //    success: function (response) {

        //        $.each(response, function (i, v) {
        //            self.ListaTipoCliente.push(v);
        //        });

        //    }
        //});
        $.each(CONF.CONSTANTE.ID_CLASIFICACION_CLIENTE, function (i, v) {
            self.ListaClasificacionCliente.push(v);
        });

    };
    //TIPO DOCUMENTO
    self.TipoDocumentoListar = function () {

        self.TipoDocumento([]);
        //AjaxRequest({
        //    url: '/Mantenimiento/Enumerado/Listar',
        //    data: { CODIGO_ENUMERADO: "ID_TIPO_DOCUMENTO" },

        //    success: function (response) {
        //        $.each(response, function (i, v) {
        //            if (v.VALOR_ENUMERADO !== "0")
        //                self.TipoDocumento.push(v);
        //        });

        //    }
        //});
        $.each(CONF.CONSTANTE.ID_TIPO_DOCUMENTO, function (i, v) {
            if (v.VALOR_ENUMERADO !== "0")
                self.TipoDocumento.push(v);
        });

    };

    //CARGOS
    self.CargoListar = function () {

        self.Cargos([]);
        AjaxRequest({
            url: '/Mantenimiento/Enumerado/Listar',
            data: { CODIGO_ENUMERADO: "ID_CARGO" },

            success: function (response) {
                $.each(response, function (i, v) {
                    self.Cargos.push(v);
                });

            }
        });

    };

    //RENIEC
    self.BuscarPersona = function () {

        AjaxRequest({
            url: '/Mantenimiento/Persona/PersonarReniec',
            data: { NUMERO_DOCUMENTO: self.Persona().NUMERO_DOCUMENTO() },

            success: function (response) {

                self.Persona().NOMBRES(response.NOMBRES);
                self.Persona().APELLIDO_PATERNO(response.APELLIDO_PATERNO);
                self.Persona().APELLIDO_MATERNO(response.APELLIDO_MATERNO);
                self.Persona().SEXO(response.SEXO);
                self.Persona().FECHA_NACIMIENTO(response.FECHA_NACIMIENTO);
                self.Persona().VALIDADO_RENIEC(response.VALIDADO_RENIEC);


            },
            fail: function (response) {

                self.Persona().VALIDADO_RENIEC(false);
                $("#txtNombre").focus();
                MessageAlertNew({ message: "Ingrese los datos manualmente", type: "warning" });
            }
        });

    };
    self.LimpiarPersona = function () {
        //self.Persona().NUMERO_DOCUMENTO("");
        //self.Persona().NOMBRES("");
        //self.Persona().APELLIDO_PATERNO("");
        //self.Persona().APELLIDO_MATERNO("");
        //self.Persona().SEXO("");
        //self.Persona().FECHA_NACIMIENTO("");
        //self.Persona().VALIDADO_RENIEC(false);
        self.PersonaDefault();
    };

    //EVENTOS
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
            $("#frmPersona div.personaNatural").hide();
            $("#frmPersona div.personaJuridica").show();

            if (self.Persona().ID_TIPO_PERSONA != undefined)
                self.Persona().ID_TIPO_PERSONA(CONF.CONSTANTE.ID_TIPO_PERSONA.PERSONA_JURIDICA);
        } else {
            $("#txtNroDocumento").attr("maxlength", 8);
            if (tipoDocumento != CONF.CONSTANTE.TIPO_DOCUMENTO.DNI) {
                $("#txtNroDocumento").attr("maxlength", 18);
                $("#txtNroDocumento").Alfanumerico();
            } else {
                $("#txtNroDocumento").rules("add", { minlength: 8, messages: { minlength: "El número de DNI debe tener 8 dígitos" } });
                $("#txtNroDocumento").NumeroEntero();
            }

            $("#frmPersona div.personaNatural").show();
            $("#frmPersona div.personaJuridica").hide();

            if (self.Persona().ID_TIPO_PERSONA != undefined)
                self.Persona().ID_TIPO_PERSONA(CONF.CONSTANTE.ID_TIPO_PERSONA.PERSONA_NATURAL);
        }
    }

    
    //UBIGEO FILTRO

    self.DepartamentosFiltroChange = function (vm, event) {

        self.ProvinciaListar(self.ProvinciasFiltro, $("#ddlDepartamentoFiltro").val());
    }
    self.ProvinciasFiltroChange = function (vm, event) {

        self.DistritoListar(self.DistritosFiltro, $("#ddlProvinciaFiltro").val());
    }



    //ACCIONES 
    self.Buscar = function () {
        _PersonaVM.Grilla().pageNumber(1);
        self.Grilla().PaginationListar();

    }
    self.Nuevo = function () {
        self.PersonaDefault();
        $("#divPersonaModal").ModalPopUp("show");

    }
    self.Editar = function (item) {

        self.Persona(ko.mapping.fromJS(item));
        self.ListarDomicilio();
        $("#divPersonaModal").ModalPopUp("show");

    }
    self.Eliminar = function (item) {


        MessageConfirm({
            message: "Está seguro de eliminar el registro?",
            fnOk: function () {

                var request = item;

                AjaxRequest({
                    url: "/Mantenimiento/Persona/Delete",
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


        //if (self.Persona().ID_TIPO_DOCUMENTO() == CONF.CONSTANTE.TIPO_DOCUMENTO.DNI && self.Persona().VALIDADO_RENIEC() == false) {
        //    MessageAlertNew({
        //        type: "warning",
        //        title: "Aviso",
        //        message: "Debe realizar la búsqueda del DNI"
        //    });
        //    return false;
        //}



        if ($("#frmPersona").valid()) {

            MessageConfirm({
                message: "Está seguro de guardar el registro?",
                fnOk: function () {
                    
                    var request = ko.mapping.toJS(self.Persona);
                    request.Domicilios = ko.mapping.toJS(self.GrillaDireccion);

                    var url = "/Mantenimiento/Persona/Insert";
                    if (request.ID_PERSONA != "")
                        url = "/Mantenimiento/Persona/Update";

                    AjaxRequest({
                        url: url,
                        data: request,
                        success: function (response) {

                            MessageAlert({
                                message: "Se ha registrado con éxito.",
                                fnOk: function () {
                                    $("#divPersonaModal").ModalPopUp("hide");
                                    self.Grilla().PaginationListar();
                                }
                            });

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
    }

    self.Excel = function () {

        var parameters = {
            NOMBRES: $("#txtNombreFiltro").val().trim(),
            CODIGO_DEPARTAMENTO: $("#ddlDepartamentoFiltro").val(),
            CODIGO_PROVINCIA: $("#ddlProvinciaFiltro").val(),
            CODIGO_DISTRITO: $("#ddlDistritoFiltro").val(),
            ID_CLASIFICACION_CLIENTE: $("#ddlClasificacionClienteFitro").val()
        };
        DownloadFileManagerByUrl("/Mantenimiento/Persona/Excel", parameters);
    };

    //TIPO DE CLIENTE
    self.EditarTipoCliente = function (item) {
        self.Persona(ko.mapping.fromJS(item));
        $("#divTipoClienteModal").ModalPopUp("show");
    }
    self.GuardarTipoCliente = function () {

        var persona = ko.mapping.toJS(self.Persona);

        MessageConfirm({
            message: "Está seguro de guardar los cambios del cliente?",
            fnOk: function () {

                AjaxRequest({
                    url: "/Mantenimiento/Persona/UpdateTipoCliente",
                    data: persona,
                    success: function (response) {

                        MessageAlert({
                            message: "Se ha registrado con éxito.",
                            fnOk: function () {
                                $("#divTipoClienteModal").ModalPopUp("hide");
                                self.Grilla().PaginationListar();
                            }
                        });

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

    //DOMICILIO
    self.ListarDomicilio = function () {
        self.GrillaDireccion([]);
        AjaxRequest({
            url: '/Mantenimiento/Persona/ListarDomicilio',
            data: {
                ID_PERSONA: self.Persona().ID_PERSONA()
            },
            success: function (response) {
                
                response.forEach(function (item) {
                    item.ACCION = "";
                    item.UBIGEO_TEMP = item.UBIGEO;
                    self.GrillaDireccion.push(ko.mapping.fromJS(item));
                });

            }
        });
    }
    self.NuevoDireccion = function () {
        //self.GrillaDireccion.push(ko.mapping.fromJS({
        //    ID_PERSONA_DOMICILIO: null,
        //    ID_PERSONA: self.Persona().ID_PERSONA(),
        //    DIRECCION: "",
        //    ACCION: "E"
        //}));
        //self.DomicilioTemp = null;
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
        //self.Domicilio(ko.mapping.fromJS(ko.mapping.toJS(item)));
        //ko.mapping.fromJS(ko.mapping.toJS(item), self.Domicilio);
        //self.SetDefaultUbigeoDomicilio();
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

        if (item.ID_PERSONA_DOMICILIO() != null) {
            item.DIRECCION(self.DomicilioTemp.DIRECCION);
            item.ACCION("L");
            self.DomicilioTemp = {};
        } else {
            self.GrillaDireccion.remove(item);
        }

    }

    //UBIGEO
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
            self.Departamentos().push(v);
        });

    };
    self.DepartamentosDomicilioChange = function (vm, event) {

        self.ProvinciaListar(self.ProvinciasDomicilio, self.Domicilio().DEPARTAMENTO());
    }
    self.ProvinciasDomicilioChange = function (vm, event) {

        self.DistritoListar(self.DistritosDomicilio, self.Domicilio().PROVINCIA());
    }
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

    //ACCIONES EMPLEADO
    self.Empleado = function (item) {
        //self.PersonaSucursalListar(item);
        self.Persona(ko.mapping.fromJS(item));
        $("#divEmpleadoModal").ModalPopUp("show");

    }
    self.GuardarEmpleado = function () {


        if ($("#frmEmpleado").valid()) {

            MessageConfirm({
                message: "Está seguro de guardar el registro?",
                fnOk: function () {

                    var request = ko.mapping.toJS(self.Persona);
                    //var sucursales = ko.mapping.toJS(self.PersonaSucursal);

                    //request.Sucursales = sucursales;
                    request.ESTADO_EMPLEADO = request.ESTADO_EMPLEADO ? 1 : 0;
                    var url = "/Mantenimiento/Persona/InsertEmpleado";
                    if (request.ID_EMPLEADO_SUCURSAL != null && request.ID_EMPLEADO_SUCURSAL != "")
                        url = "/Mantenimiento/Persona/UpdateEmpleado";

                    AjaxRequest({
                        url: url,
                        data: request,
                        success: function (response) {

                            MessageAlert({
                                message: "Se ha registrado con éxito.",
                                fnOk: function () {
                                    $("#divEmpleadoModal").ModalPopUp("hide");
                                    self.Grilla().PaginationListar();
                                }
                            });

                        }
                    });


                }
            });

        }
    }
    self.SucursalListar = function () {

        self.Sucursales([]);
        AjaxRequest({
            url: '/Mantenimiento/Sucursal/Listar',
            data: { RAZON_SOCIAL: null },
            //async:false,
            success: function (response) {
                //self.PersonaSucursal(ko.mapping.fromJS(response));
                $.each(response, function (i, v) {
                    //if (v.VALOR_ENUMERADO !== "0")
                    self.Sucursales.push(v);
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
}

