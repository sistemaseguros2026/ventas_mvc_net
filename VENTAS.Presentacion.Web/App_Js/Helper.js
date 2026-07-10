(function () {
    $.validator.setDefaults({
        errorPlacement: function (error, element) {

            error.addClass("help-block");

            element.parent().addClass("has-feedback");

            if (element.prop("type") === "checkbox") {
                error.insertAfter(element.parent("label"));
            } else {
                error.insertAfter(element);
            }

            //if (!element.next("span")[0]) {
            //    $("<span class='glyphicon glyphicon-remove form-control-feedback' style='right: -25px;'></span>").insertAfter(element);
            //}
        },
        highlight: function (element, errorClass, validClass) {
            //$(element).parent().addClass("has-error").removeClass("has-success");
            //$(element).next("span").addClass("glyphicon-remove").removeClass("glyphicon-ok");
            $(element).parent().addClass("has-error");
            $(element).next("span").addClass("glyphicon-remove");
        },
        unhighlight: function (element, errorClass, validClass) {
            //$(element).parent().addClass("has-success").removeClass("has-error");
            //$(element).next("span").addClass("glyphicon-ok").removeClass("glyphicon-remove");
            $(element).parent().removeClass("has-error");
            $(element).next("span").removeClass("glyphicon-remove");
        }
    });

    $.extend($.validator.messages, {
        required: "obligatorio",
        equalTo: "ingresa el mismo valor nuevamente"
    });
})();
function HtmlEncode(str) {
    var s = String(str)
        .replace(/\&quot;/g, '"')
        .replace(/\&#39;/g, "'")
        .replace(/\&lt;/g, "<")
        .replace(/\&gt;/g, ">");
    return s;
}

/**********************AJAX****************************/
var AjaxGlobalHandler = {
    Initiate: function (options) {
        $.ajaxSetup({ cache: false });
        $(document).ajaxStart(function () {

            //Bloquear();
        }).ajaxSend(function (e, xhr, opts) {

            //Bloquear();
        }).ajaxError(function (e, xhr, opts) {

            //Desbloquear();
            if (options.SessionOut.StatusCode == xhr.status) {
                document.location.replace(options.SessionOut.RedirectUrl);

            } if (xhr.status === 404) {

                //MessageAlert({ icon: "information",message:"Permiso denegado" });
            } else {

                //MessageShow("Ocurrió un error de comunicación. Por favor vuelva a intentar, si el error persiste comuniquese con el administrador ", "error");

            }

        }).ajaxSuccess(function (e, xhr, opts) {
        }).ajaxComplete(function (e, xhr, opts) {
        }).ajaxStop(function () {
            //Desbloquear();
        });
    }
};

function AjaxRequest(option) {

    option.progress = option.progress == undefined ? false : option.progress,
    option.type = option.type == undefined ? 'POST' : option.type,
    option.async = option.async == undefined ? true : option.async,
    option.dataType = option.dataType == undefined ? 'json' : option.dataType,
    option.contentType = option.contentType == undefined ? 'application/json; charset=utf-8' : option.contentType;

    //************************************
    var parameters;
    if (option.data != undefined || option.data != null) {
        if (CONF.PARAMETROS.ENCRIPTACION) {
            parameters = JSON.stringify({ filter: Encrypt(JSON.stringify(option.data), CONF.PARAMETROS.ENCRIPTACION_KEY) });
        } else {
            parameters = JSON.stringify(option.data);
        }
    }
    console.log("Puma -->  ", option);
    //************************************

    $.ajax({
        type: option.type,
        url: CONF.PARAMETROS.APPLICATION_PATH + option.url,
        async: option.async,
        dataType: option.dataType,
        contentType: option.contentType,
        data: parameters,
        beforeSend: function () {
            if (option.progress) {
                Bloquear();
            }
        },
        success: function (response) {

            if (option.dataType.toUpperCase() === "JSON") {

                //************************************
                if (CONF.PARAMETROS.ENCRIPTACION) {
                    var decrypted = Decrypt(response, CONF.PARAMETROS.ENCRIPTACION_KEY);

                    if (isJSON(decrypted)) {
                        response = JSON.parse(decrypted);
                    } else {
                        response = decrypted;
                    }

                }
                //************************************

                if (!response.StateError) {
                    if (response.StateResult) {

                        
                        if (typeof option.success === "function") {
                            option.success(response);
                        }

                    } else {

                        if (typeof option.fail === "function") {
                            option.fail(response);
                        } else {
                            MessageAlert({
                                type: "warning",
                                title: "Aviso",
                                message: response.Message
                            });
                        }
                        
                    }
                }
                else if (response.StatusCode === CONF.CONSTANTE.HTTP_STATUS_CODE.SESSION_NO_FOUND) {
                    MessageAlert({
                        icon: "warning",
                        title: "Advertencia de Sesión",
                        message: "Se ha terminado la sesión de usuario. Por favor vuelva a ingresar",
                        fnOk: function () {
                            //window.location.href = "/App/Login";
                            $("#divLoginAgain").modal("show");
                        }
                    });
                }
                else if (response.StatusCode === CONF.CONSTANTE.HTTP_STATUS_CODE.NO_CONTENT) {

                    if (option.emptyResultMessage != undefined && option.emptyResultMessage !== "") {
                        MessageAlert({
                            icon: "warning",
                            title: "Advertencia de Resultado",
                            message: option.emptyResultMessage
                        });
                    }
                    else if (response.message != undefined && response.message !== "") {
                        MessageAlert({
                            icon: "warning",
                            title: "Advertencia de Operación",
                            message: response.message
                        });
                    }
                }
                else if (response.StatusCode === CONF.CONSTANTE.HTTP_STATUS_CODE.INTERNAL_SERVER_ERROR) {
                    console.log("Pumin")
                    MessageAlert({
                        icon: "error",
                        title: "Error de Operación",
                        message: "Ocurrió un error interno"
                    });
                }
                else if (response.StatusCode === CONF.CONSTANTE.HTTP_STATUS_CODE.METHOD_NOT_ALLOWED) {
                    MessageAlert({
                        icon: "warning",
                        title: "Permiso Denegado",
                        message: "Usted no tiene permiso para realizar esta acción"
                    });
                } else {//si entra hasta aca es una vista
                    if (typeof option.success === "function") {
                        option.success(response);
                    }
                }
            } else {
                console.log("YOOOOOO")
                option.success(response);
            }


        },
        complete: function () {
            if (option.progress) {
                Desbloquear();
            }
        }
    });
};

function AjaxRequestView(option) {

    $.ajax({
        type: "GET",
        url: CONF.PARAMETROS.APPLICATION_PATH + option.url,
        contentType: "text/html",
        beforeSend: function () {
            Bloquear();
        },
        success: function (response) {
            if (response.StatusCode != undefined) {
                if (response.StatusCode === CONF.CONSTANTE.HTTP_STATUS_CODE.SESSION_NO_FOUND) {
                    MessageAlert({
                        icon: "warning",
                        title: "Advertencia de Sesión",
                        message: "Se ha terminado la sesión de usuario. Por favor vuelva a ingresar",
                        fnOk: function () {
                            //window.location.href = "/App/Login";
                            $("#divLoginAgain").modal("show");
                        }
                    });
                }
            } else {
                option.success(response);
            }
            
            
        },
        complete: function () {
            Desbloquear();
        }
    });
};
//url:'mirUrl',params:{ID:1,TEXT:'MiText'}
function AjaxRedirectPost(url, params) {

    var urlRedirect = CONF.PARAMETROS.APPLICATION_PATH + url;
    var form = $('<form>', { action: urlRedirect, method: 'post' });

    if (params != null) {
        var parameters = params;
        if (CONF.PARAMETROS.ENCRIPTACION) {
            parameters = { filter: Encrypt(JSON.stringify(params), CONF.PARAMETROS.ENCRIPTACION_KEY) };
        }
        $.each(parameters, function (key, value) {

            $(form).append($('<input>', { type: 'hidden', name: key, value: value }));

        });
    }


    $(form).appendTo('body').submit();
    delete form;

}

/**********************MESSAGE ALERT****************************/
function MessageAlert(option) {
    //HEADER
    var icono = "";
    $("#divMessageAlertHeader").html("");
    switch (option.icon) {
        case "error":
            icono = "<span class='glyphicon glyphicon-remove-sign' style='color:orangered; font-size:14px'></span> ";
            break;
        case "information":
            icono = "<span class='glyphicon glyphicon-info-sign' style='color:skyblue; font-size:14px'></span> ";
            break;
        case "warning":
            icono = "<span class='glyphicon glyphicon-warning-sign' style='color:orange; font-size:14px'></span> ";
            break;
        case "question":
            icono = "<span class='glyphicon glyphicon-question-sign' style='color:lightgreen; font-size:14px'></span> ";
            break;
        default:
            icono = "";
    }


    $("#divMessageAlertHeader").html(icono+(option.title == undefined ? "Mensaje" : option.title));

    //BODY
    //by HTML
    if (option.message != undefined && option.message !== "") {
        $("#divMessageAlertBody").html("<strong>" + option.message + "</strong>");
    } else {
        $("#divMessageAlertBody").html("");
    }


    //ACEPTAR
    $("#btnOkAlert").off("click");

    $("#btnOkAlert").on("click", function () {
        if ($.isFunction(option.fnOk)) {
            $("#divMessageAlert").modal("hide");
            var backdrop = $("div.modal-backdrop");
            if (backdrop.length > 0) {
                backdrop[backdrop.length - 1].remove();
            }

            option.fnOk();

        } else {
            $("#divMessageAlert").modal("hide");
        }
    });


    if (option.btnOkText != undefined && option.btnOkText !== "") {
        $("#btnOkAlert").html(option.btnOkText);
    }

    //READY
    $("#divMessageAlert").ready(function () {

        //Z-INDEX
        var backdrop = $("div.modal-backdrop");
        if (backdrop.length > 1) {
            $(backdrop[backdrop.length - 1]).css("z-index", 9000);
        }

    });


    //SHOW
    $("#divMessageAlert").modal({
        backdrop: 'static',
        keyboard: false,
        show: true
    });
};

function MessageAlertSetOK(fn) {
    //ACEPTAR
    $("#btnOkAlert").off("click");

    if ($.isFunction(fn)) {
        $("#btnOkAlert").on("click", function () {
            $("#divMessageAlert").modal("hide");
            fn();
        });
    }
};

function MessageConfirm(option) {
    var icono = "";
    $("#divMessageAlertHeader").html("");
    switch (option.icon) {
        case "error":
            icono = "<span class='glyphicon glyphicon-remove-sign' style='color:orangered; font-size:37px';margin-bottom: 15px></span>";
            break;
        case "information":
            icono = "<span class='glyphicon glyphicon-info-sign' style='color:skyblue; font-size:37px;margin-bottom: 15px'></span>";
            break;
        case "warning":
            icono = "<span class='glyphicon glyphicon-warning-sign' style='color:orange; font-size:37px';margin-bottom: 15px></span>";
            break;
        case "question":
            icono = "<span class='glyphicon glyphicon-question-sign' style='color:lightgreen; font-size:37px;margin-bottom: 15px'></span>";
            break;
        default:
            icono = "";
    }

    //HEADER
    $("#divMessageConfirmHeader").html("");
    $("#divMessageConfirmHeader").html(option.title == undefined ? "Confirmar" : option.title);

    //BODY
    //by HTML
    if (option.message != undefined && option.message !== "") {
        $("#divMessageConfirmBody").html(icono + "<strong>" + option.message + "</strong>");
    } else {
        $("#divMessageConfirmBody").html("");
    }


    //ACEPTAR
    $("#btnOkConfirm").prop( "disabled", false);
    $("#btnOkConfirm").off("click");
    $("#btnOkConfirm").off('dblclick');
    $("#btnOkConfirm").off('mousedown');
    $("#btnOkConfirm").on("click", function () {
        if ($.isFunction(option.fnOk)) {
            $("#divMessageConfirm").modal("hide");
            $("#btnOkConfirm").prop("disabled", true);
            option.fnOk();
        } else {
            $("#divMessageConfirm").modal("hide");
        }

    });



    //CANCELAR
    $("#btnCancelarConfirm").off("click");
    $("#btnCancelarConfirm").on("click", function () {
        if ($.isFunction(option.fnCancel))
            option.fnCancel();
        else {
            $("#divMessageConfirm").modal("hide");
        }

    });
    if (option.btnCancelarText != undefined && option.btnCancelarText !== "") {
        $("#btnCancelarConfirm").html(option.btnCancelarText);
    }

    //READY
    $("#divMessageConfirm").ready(function () {

        //Z-INDEX
        var backdrop = $("div.modal-backdrop");
        if (backdrop.length > 1) {
            $(backdrop[backdrop.length - 1]).css("z-index", 9000);
        }

    });

    //SHOW
    $("#divMessageConfirm").modal({
        backdrop: 'static',
        keyboard: false,
        show: true
    });
};

function MessageConfirmSetOK(fn) {
    //ACEPTAR
    $("#btnOkConfirm").off("click");

    if ($.isFunction(fn)) {
        $("#btnOkConfirm").on("click", function () {
            $("#divMessageConfirm").modal("hide");
            fn();
        });
    }
};

function ModalPopUpSetCancel(fn) {
    //CANCELAR
    $("#btnCancelarConfirm").off("click");
    $("#btnCancelarConfirm").on("click", function () {
        if ($.isFunction(fn))
            fn();
        else {
            $("#divMessageConfirm").modal("hide");
        }

    });
};

function MessageAlertNew(option) {
    if (typeof option == "string") {
        option = { message: option }
    }
    option = option || {};
    option.title = option.title == undefined ? "" : option.title;
    option.message = option.message == undefined ? "Ocurrió un error en el servidor" : option.message;
    option.type = option.type == undefined ? "error" : option.type;

    toastr.options = {
        "closeButton": true,
        "debug": false,
        "newestOnTop": false,
        "progressBar": false,
        "positionClass": "toast-top-right",
        "preventDuplicates": false,
        "onclick": null,
        "showDuration": "300",
        "hideDuration": "1000",
        "timeOut": "4000",
        "extendedTimeOut": "1000",
        "showEasing": "swing",
        "hideEasing": "linear",
        "showMethod": "fadeIn",
        "hideMethod": "fadeOut"
    }

    toastr[option.type](option.message, option.title);

};
//*************FILE DOWNLOAD MANAGER***************//
DownloadFileGlobal = function (fileName, pathRoot) {

    window.open("/General/DownloadFileByName?fileName=" + fileName + "&pathRoot=" + pathRoot, "_blank");


};
//enviar el url y parameters:{p1:p1,p2:p3,...}
function DownloadFileManagerByUrl(url, parameters) {
    Bloquear("Descargando archivo...", "icon-downloading");
    if (window.File && window.FileReader && window.FileList && window.Blob) {
        DownloadFileManagerExec(url, parameters, false);
    } else {
        Desbloquear();
        MessageAlert({ message: "No se pudo realizar la descarga por la versión del navegador,<br/> actualice su navegador a la última versión ó<br/>utilice otro navegador." });

    }

}
//enviar el formulario ejem:$("#formulario")
function DownloadFileManagerByForm($form) {
    Bloquear("Descargando archivo...", "icon-downloading");

    if (window.File && window.FileReader && window.FileList && window.Blob) {
        DownloadFileManagerExec($form.attr('action'), $form.serialize(), true);
    } else {
        $form.submit();
        Desbloquear();
    }
}
//SESSION NULL
function DownloadFileManagerExec(url, params, isForm) {

    var xhr = new XMLHttpRequest();
    xhr.responseType = 'blob';
    xhr.onreadystatechange = function () {
        if (xhr.readyState == 2) {
            if (xhr.getResponseHeader("Content-Type") != null) {//No deberia retornar null, deberia retornar un tipo de error en JSON
                if (xhr.getResponseHeader("Content-Type").indexOf("application/json") >= 0) {
                    xhr.responseType = "json";
                }
            }

        }
    };
    xhr.onload = function () {

        if (xhr.status === 200) {
            
            if (xhr.responseType == "json") {
                var response = xhr.response;
                if (CONF.PARAMETROS.ENCRIPTACION) {

                    var decrypted = Decrypt(xhr.response, CONF.PARAMETROS.ENCRIPTACION_KEY);

                    if (isJSON(decrypted)) {
                        response = JSON.parse(decrypted);
                        var responseJson = JSON.parse(decrypted);
                    } else {
                        response = decrypted;
                    }

                };
                MessageAlert({ message: response.Message });
                Desbloquear();
            } else {
                var filename = "";
                var disposition = xhr.getResponseHeader('Content-Disposition');
                if (disposition && disposition.indexOf('attachment') !== -1) {
                    var filenameRegex = /filename[^;=\n]*=((['"]).*?\2|[^;\n]*)/;
                    var matches = filenameRegex.exec(disposition);
                    if (matches != null && matches[1]) filename = matches[1].replace(/['"]/g, '');
                }

                var a = document.createElement('a');
                a.href = window.URL.createObjectURL(xhr.response); // xhr.response is a blob
                a.download = filename; // Set the file name.
                a.style.display = 'none';
                document.body.appendChild(a);
                a.click();
                delete a;
                Desbloquear();
            }


        } else {
            Desbloquear();
            MessageAlert({ message: "Ocurrio un error al descargar el archivo, intente nuevamente." });
        }

    };
    xhr.onerror = function () {

        Desbloquear();
        MessageAlert({ message: "Ocurrio un error al descargar el archivo, intente nuevamente." });

    };

    //*******parameters*******//
    if (!isForm) {
        params = JSON.stringify(params);
        xhr.open('POST', CONF.PARAMETROS.APPLICATION_PATH + url, true);
        //xhr.setRequestHeader("Accept", "application/json, text/javascript, */*; q=0.01"); //probar esto para que acepte en el servidor IsRequestAjax
        //xhr.setRequestHeader("X-Requested-With", "XMLHttpRequest");//probar esto para que acepte en el servidor IsRequestAjax
        xhr.setRequestHeader("Content-Type", "application/json; charset=utf-8");
        //xhr.setRequestHeader("Content-length", params.length);
        //xhr.setRequestHeader("Connection", "close");
        xhr.send(params);


    } else {
        xhr.open('POST', CONF.PARAMETROS.APPLICATION_PATH + url, true);
        xhr.setRequestHeader("Content-type", "application/x-www-form-urlencoded");
        xhr.send(params);
    }

    //******************///

}

//TAMAÑO FILE

function ConvertSizeToSizeFile(size) {
    var resultSize = 0;
    var result = "";

    //Bytes
    if (size <= 1024) {
        result = size + "Bytes";
    } else {

        //kiloBytes
        size = size / 1024;
        resultSize = size.toFixed(2);

        if (size <= 1024) {
            result = resultSize + "Kb";
        } else {

            //MegaBytes
            size = size / 1024;
            resultSize = size.toFixed(2);

            if (size <= 1024) {
                result = resultSize + "Mb";
            } else {
                //GigaBytes
                size = size / 1024;
                resultSize = size.toFixed(2);

                if (size <= 1024) {
                    result = resultSize + "Gb";
                } else {
                    //TeraBytes
                    size = size / 1024;
                    resultSize = size.toFixed(2);
                    result = resultSize + "Tb";

                }
            }
        }
    }

    return result;
}

/************************REPORT PANEL***********************************/
//Aun no se utiliza, cuando se utilice implementar el retorno de sesion NULL
function ReportPanelShow(option) {


    Bloquear();
    //********************************************************
    var form = $('<form>', { action: CONF.PARAMETROS.APPLICATION_PATH + option.url, method: 'post' });
    if (option.data != undefined || option.data != null) {
        var args = option.data;
        if (CONF.PARAMETROS.ENCRIPTACION) {
            args = { filter: Encrypt(JSON.stringify(option.data), CONF.PARAMETROS.ENCRIPTACION_KEY) };
        }
        $.each(args, function (key, value) {
            $(form).append($('<input>', { type: 'hidden', name: key, value: value }));
        });
    }
    $(form).appendTo('body');

    if (window.File && window.FileReader && window.FileList && window.Blob) {


        //********************************************


        var xhr = new XMLHttpRequest();
        //xhr.responseType = "blob";
        xhr.onreadystatechange = function () {
            if (xhr.readyState == 2) {
                if (xhr.getResponseHeader("Content-Type") != null) {//No deberia retornar null, deberia retornar un tipo de error en JSON
                    if (xhr.getResponseHeader("Content-Type").indexOf("application/json") >= 0) {
                        xhr.responseType = "json";
                    }
                }

            }
        };
        xhr.onload = function (event) {

            if (xhr.status === 200) {
                var filename = "";
                var disposition = xhr.getResponseHeader('Content-Disposition');
                if (disposition && disposition.indexOf('attachment') !== -1) {
                    var filenameRegex = /filename[^;=\n]*=((['"]).*?\2|[^;\n]*)/;
                    var matches = filenameRegex.exec(disposition);
                    if (matches != null && matches[1]) filename = matches[1].replace(/['"]/g, '');
                }


                var urlReportResponse = window.URL.createObjectURL(xhr.response); // xhr.response is a blob
                /////////////////////////////////////////////////////////////////////////
                $("#divReportPanel iframe").ready(function () {
                    $("#divReportPanel div.progressReport").hide();
                });
                $("#divReportPanel iframe").attr('src', urlReportResponse);
                $("#divReportPanel div.progressReport").show();

                $("#divReportPanel").modal({
                    backdrop: 'static',
                    keyboard: false,
                    show: true
                });
                /////////////////////////////////////////////////////////////////////////
                Desbloquear();
            } if (xhr.status === CONF.CONSTANTE.HTTP_STATUS_CODE.SESSION_NO_FOUND) {
                MessageAlert({
                    icon: "warning",
                    title: "Advertencia de Sesion",
                    message: "Se ha terminado la sesión de usuario. Por favor vuelva a ingresar",
                    fnOk: function () {
                        //window.location.href = CONF.PARAMETROS.APPLICATION_PATH + "/Solicitud/Login";
                        $("#divLoginAgain").modal("show");
                    }
                });
            } else {
                Desbloquear();
                //PROYECTOMED.MostrarMensaje("Ocurrio un error al descargar el archivo, intente nuevamente.");
            }
        };
        xhr.onerror = function (event) {
            Desbloquear();
            //PROYECTOMED.MostrarMensaje("Ocurrio un error al descargar el archivo, intente nuevamente.");

        };

        //*******parameters*******//
        xhr.open('POST', CONF.PARAMETROS.APPLICATION_PATH + option.url, true);
        xhr.responseType = "blob";
        xhr.setRequestHeader("Content-type", "application/x-www-form-urlencoded");
        xhr.send($(form).serialize());
        //******************///
    }

    delete form;
};

function PrintComprobantes(url, params, msBloquear) {
    Desbloquear();
    Bloquear(msBloquear == null ? "Imprimiento Comprobante..." : msBloquear);
    var xhr = new XMLHttpRequest();
    //xhr.responseType = 'blob';
    xhr.onreadystatechange = function () {
        if (xhr.readyState == 2) {
            if (xhr.getResponseHeader("Content-Type") != null) {//No deberia retornar null, deberia retornar un tipo de error en JSON
                if (xhr.getResponseHeader("Content-Type").indexOf("application/json") >= 0) {
                    xhr.responseType = "json";
                }
            }

        }
    };
    xhr.onload = function () {

        if (xhr.status === 200) {  
            
            if (xhr.responseType == "json") {
                var response = xhr.response;
                if (CONF.PARAMETROS.ENCRIPTACION) {

                    var decrypted = Decrypt(xhr.response, CONF.PARAMETROS.ENCRIPTACION_KEY);

                    if (isJSON(decrypted)) {
                        response = JSON.parse(decrypted);
                        var responseJson = JSON.parse(decrypted);
                    } else {
                        response = decrypted;
                    }

                };
                if (response.StatusCode != undefined) {
                    if (response.StatusCode === CONF.CONSTANTE.HTTP_STATUS_CODE.SESSION_NO_FOUND) {
                        Desbloquear();
                        MessageAlert({
                            icon: "warning",
                            title: "Advertencia de Sesión",
                            message: "Se ha terminado la sesión de usuario. Por favor vuelva a ingresar",
                            fnOk: function () {
                                //window.location.href = "/App/Login";
                                $("#divLoginAgain").modal("show");
                            }
                        });
                    }
                } else {
                    MessageAlert({ message: response.Message });
                    Desbloquear();
                }
                
            } else {
                var filename = "";
                var disposition = xhr.getResponseHeader('Content-Disposition');
                if (disposition && disposition.indexOf('attachment') !== -1) {
                    var filenameRegex = /filename[^;=\n]*=((['"]).*?\2|[^;\n]*)/;
                    var matches = filenameRegex.exec(disposition);
                    if (matches != null && matches[1]) filename = matches[1].replace(/['"]/g, '');
                }


                var win = window.open();
                if (win != null) {
                    var iframe = document.createElement('iframe');
                    win.document.body.appendChild(iframe);

                    iframe.style.display = 'none';
                    iframe.onload = function () {
                        setTimeout(function () {
                            iframe.focus();
                            iframe.contentWindow.print();
                        }, 1);
                    };

                    iframe.src = window.URL.createObjectURL(xhr.response);
                } else {
                    var iframe = this._printIframe;
                    if (!this._printIframe) {
                        iframe = this._printIframe = document.createElement('iframe');
                        document.body.appendChild(iframe);

                        iframe.style.display = 'none';
                        iframe.onload = function () {
                            setTimeout(function () {
                                iframe.focus();
                                iframe.contentWindow.print();
                            }, 1);
                        };
                    }

                    iframe.src = window.URL.createObjectURL(xhr.response);
                }

                Desbloquear();
            }

        } else {
            Desbloquear();
            MessageAlert({ message: "Ocurrio un error al imprimir el comprobante, intente nuevamente." });
        }

    };
    xhr.onerror = function () {

        Desbloquear();
        MessageAlert({ message: "Ocurrio un error al imprimir el comprobante, intente nuevamente." });

    };

    //*******parameters*******//
    params = JSON.stringify(params);
    xhr.open('POST', CONF.PARAMETROS.APPLICATION_PATH + url, true);
    xhr.responseType = 'blob';
    xhr.setRequestHeader("Content-Type", "application/json; charset=utf-8");
    xhr.send(params);

    //******************///

}

function fnLoadPartialView() {
    $(".partial-view").each(function (index, item) {
        var url = CONF.PARAMETROS.APPLICATION_PATH + $(item).data("url");
        if (url && url.length > 0) {
            $(item).load(url);
        }
    });
}
/*************************************************/
function ConvertJsonDateToString(f) {
    if (f == null) {
        return '';
    }
    var fecha = moment(f).format('DD/MM/YYYY');
    return fecha;
}
function ConvertJsonTimeString(jsonTime) {
    var time = null;

    if (!Validar24Horas(jsonTime)) {
        time = jsonTime.Hours + ":" + jsonTime.Minutes;
    } else {
        time = jsonTime;
    }

    return time;
};
function Validar24Horas(hora) {

    return /^([0-1][0-9]|[2][0-3]):([0-5][0-9])$/.test(hora);
};
/**********************PROGRESS***************************/
function Desbloquear() {
    $("div.progressOverlay").hide();
    $("div.progressMessage").fadeOut(100);

}
//******METODOS INPUT TEXT*******
// onkeypress="return soloLetras(event);"
function soloLetras(e, keyBlocked, keyEnabled) {

    var key = e.keyCode || e.which;
    var tecla = String.fromCharCode(key).toLowerCase();
    var value = e.target.value + "" + tecla;



    var oneSpace = validarSoloEspaciosDobles(value);
    if (oneSpace) {

        var letras = " áéíóúabcdefghijklmnñopqrstuvwxyz";
        var especiales = [8, 37, 39, 46];//Backspace,Left Arrow,Right Arrow,Delete
        var keys = [];

        //keys bloqueadas
        var teclaBloqueada = false;
        if (keyBlocked != null && keyBlocked != undefined) {
            if (keyBlocked.length > 0) {
                keys = keyBlocked.split(",");
                for (var kb in keys) {
                    if (key == keys[kb]) {
                        teclaBloqueada = true;
                        break;
                    }
                }
            }
        }

        //keys bloqueadas
        var teclaHabilitada = false;
        if (keyEnabled != null && keyBlocked != undefined) {
            if (keyEnabled.length > 0) {
                keys = keyEnabled.split(",");
                for (var ke in keys) {
                    if (key == keys[ke]) {
                        teclaHabilitada = true;
                        break;
                    }
                }
            }
        }

        var teclaEspecial = false;
        for (var i in especiales) {
            if (key == especiales[i]) {
                teclaEspecial = true;
                break;
            }
        }

        //if ((letras.indexOf(tecla) == -1 && !teclaEspecial) || (teclaBloqueada && !teclaHabilitada))
        //    e.preventDefault();//return false;

        if (teclaHabilitada) {

        } else if (teclaBloqueada) {
            e.preventDefault();
        } else if (letras.indexOf(tecla) == -1 && !teclaEspecial) {
            e.preventDefault();
        }
    } else {
        e.preventDefault();
    }
}
//onkeypress="return soloNumeros(event);"
function fnSoloNumeros(event, charPermitidos) {
    var key = event.keyCode || event.which;
    var keyString = String.fromCharCode(key);

    var testing = new RegExp("^[0-9" + (charPermitidos == null || charPermitidos != undefined ? charPermitidos : '') + "]*$", 'g');
    var valido = testing.test(keyString);

    if (!valido)
        return false;
}
function fnNumerosEnteros(event) {
    var key = event.keyCode || event.which;
    var keyString = String.fromCharCode(key);

    var testing = new RegExp("^[0-9]*$", 'g');
    var valido = testing.test(keyString);

    if (!valido)
        return false;
}
function fnNumerosDecimales(event) {
    var key = event.keyCode || event.which;
    var keyString = String.fromCharCode(key);

    var testing = new RegExp("^[0-9.]*$", 'g');
    var valido = testing.test(keyString);;

    if (!valido)
        return false;
}
//onkeyup="txtFisica_keyup(this);" ctrl.value = FormatoNumeroMiles(ctrl.value, false);
function fnFormatoNumeroMiles(num, puntoDecimal, lenght) {
    //
    //si puntoDecimal es null o undefined tomar por default que si se admiten decimales separados por (.)
    puntoDecimal = (puntoDecimal == null || puntoDecimal == undefined) ? true : puntoDecimal;
    lenght = (lenght == null || lenght == undefined) ? 14 : lenght;

    var charValidos = [0, 1, 2, 3, 4, 5, 6, 7, 8, 9, ','];
    var inputVal = num.toString().replace(/\,/g, "");
    var charValido = false;

    if (puntoDecimal == true)
        charValidos.push(".");

    //1. recorremos el valor
    for (var i = inputVal.length - 1; i >= 0; i--) {

        var ch = inputVal.charAt(i);

        //2. valida caracter
        for (var j = 0; j < charValidos.length; j++) {
            if (ch == charValidos[j]) {
                charValido = true;
                break;
            }
        }

        //si es caracter invalido
        if (!charValido || ch == " ") {
            inputVal = inputVal.substring(0, i) + inputVal.substring(i + 1);
        }


    }

    //remueve . decimal extra
    var arrDecimal = inputVal.split(".");
    var indexDecimal = null;
    var enteros = "";
    var decimales = "";
    if (arrDecimal.length > 1 && puntoDecimal) {
        indexDecimal = inputVal.indexOf(".");
        enteros = inputVal.substring(0, indexDecimal >= lenght ? lenght : indexDecimal);
        decimales = inputVal.substr(indexDecimal + 1, 2).replace(/\./g, '');
        inputVal = enteros + "." + decimales;

        if (inputVal.substr(0, 1) == ".")
            inputVal = "0" + inputVal;
    } else {
        enteros = inputVal.substring(0, inputVal.length >= lenght ? lenght : inputVal.length);
    }

    //se formatea

    var enteroFormateado = "";
    var numMiles = enteros.length / 3;
    if (numMiles > 1) {
        numMiles = parseInt(enteros.length / 3);

        var numMilesRestante = enteros.length % 3 == 0 ? 3 : enteros.length % 3;
        enteroFormateado = enteros.substr(0, numMilesRestante);

        for (var index = 0; index < numMiles; index++) {
            var cifraMiles = enteros.substr(numMilesRestante + (index * 3), 3);
            enteroFormateado = enteroFormateado + (cifraMiles.length > 0 ? "," + enteros.substr(numMilesRestante + (index * 3), 3) : "");
        }

        inputVal = enteroFormateado + (indexDecimal != null ? "." : "") + decimales;
    }

    return inputVal;
}

/**********************************JQUERY EXTENSION************************************************/
$.fn.Alfanumerico = function (options) {
    options = options || {};
    return this.each(function () {

        $(this).on("paste", function (e) {

            var value = "";
            if (e.originalEvent.clipboardData != undefined) {
                value = e.originalEvent.clipboardData.getData('text');
            } else {
                value = window.clipboardData.getData("Text");
            }
            var testing = new RegExp("^[a-zA-Z0-9ñÑáéíóúÁÉÍÓÚ.,_ " + (options.charPermitidos != null && options.charPermitidos != undefined ? options.charPermitidos : '') + "\-]*$", 'g');
            var valido = testing.test(value);


            if (!valido)
                return false;
        });

        //keydown
        var keydownEnable;
        $(this).on("keydown", function (e) {
            keydownEnable = false;
            var key = e.keyCode || e.charCode || e.which;
            if (key === 8 || key === 9 || key === 39 || key === 46) {//backspace,tab,fin,ini,izq,der,sup
                keydownEnable = true;
            }

        });
        //keypress
        $(this).on("keypress", function (e) {

            if (keydownEnable)
                return true;

            var key = e.keyCode || e.which;

            var tecla = String.fromCharCode(key).toLowerCase();
            var value = e.target.value.substr(0, e.currentTarget.selectionStart) + tecla + e.target.value.substr(e.currentTarget.selectionStart);


            var valido = validarSoloEspaciosDobles(value);
            if (!valido) {
                return false;
            }

            var testing = new RegExp("^[a-zA-Z0-9ñÑáéíóúÁÉÍÓÚ.,_ " + (options.charPermitidos != null && options.charPermitidos != undefined ? options.charPermitidos : '') + "\-]*$", 'g');
            valido = testing.test(value);

            if (!valido)
                return false;
        });
        //keyup
        $(this).bind("keyup", function (e) {
            this.value = this.value.toUpperCase();

            if (options.elementContentLength != undefined && typeof options.elementContentLength == "string") {
                var element = $(options.elementContentLength);
                //element.text(this.value.length);
                var maxLength = $(this).attr("maxlength") || $(this).rules()["maxlength"];
                if (maxLength != undefined) {
                    var len = $(this).val().length;
                    if (len >= maxLength) {
                        element.text('Ha llegado al limite!!!!!');
                    }
                    else {
                        var ch = maxLength - len;
                        element.text(ch + ' caracteres');
                    }
                }
            }

        });
        //input
        $(this).bind("input", function (e) {
            this.value = this.value.toUpperCase();
            var maxLength = $(this).attr("maxlength") || $(this).rules()["maxlength"];
            if (options.elementContentLength != undefined && typeof options.elementContentLength == "string") {
                var element = $(options.elementContentLength);
                //element.text(this.value.length);
                if (maxLength != undefined) {
                    var len = $(this).val().length;
                    if (len >= maxLength) {
                        element.text('Ha llegado al limite!!!!!');
                    }
                    else {
                        var ch = maxLength - len;
                        element.text(ch + ' caracteres');
                    }
                }
            }
            //var maxLength = $(this).attr("maxlength") || $(this).rules()["maxlength"];
            if (maxLength != undefined) {
                this.value = this.value.substring(0, parseInt(maxLength));
            }


        });
    });
};
$.fn.SoloLetras = function (charPermitidos) {
    return this.each(function () {

        $(this).on("paste", function (e) {

            var value = "";
            if (e.originalEvent.clipboardData != undefined) {
                value = e.originalEvent.clipboardData.getData('text');
            } else {
                value = window.clipboardData.getData("Text");
            }


            var testing = new RegExp("^[a-zA-ZñÑáéíóúÁÉÍÓÚ " + (charPermitidos != null && charPermitidos != undefined ? charPermitidos : '') + "]*$", 'g');
            var valido = testing.test(value);

            if (!valido)
                return false;
        });

        //keydown
        var keydownEnable;
        $(this).on("keydown", function (e) {
            keydownEnable = false;
            var key = e.keyCode || e.charCode || e.which;
            if (key === 8 || key === 9 || key === 39 || key === 46) {//backspace,tab,fin,ini,izq,der,sup
                keydownEnable = true;
            }

        });
        //keypress
        $(this).on("keypress", function (e) {

            if (keydownEnable)
                return true;

            var key = e.keyCode || e.which;

            var tecla = String.fromCharCode(key).toLowerCase();
            var value = e.target.value.substr(0, e.currentTarget.selectionStart) + tecla + e.target.value.substr(e.currentTarget.selectionStart);

            var valido = validarSoloEspaciosDobles(value);
            if (!valido) {
                return false;
            }

            var testing = new RegExp("^[a-zA-ZñÑáéíóúÁÉÍÓÚ " + (charPermitidos != null && charPermitidos != undefined ? charPermitidos : '') + "]*$", 'g');
            valido = testing.test(value);

            if (!valido)
                return false;
        });
        //keyup
        $(this).bind("keyup", function (e) {
            this.value = this.value.toUpperCase();
        });
        //input
        $(this).bind("input", function (e) {
            var maxLength = $(this).attr("maxlength") || $(this).rules()["maxlength"];
            if (maxLength != undefined) {
                this.value = this.value.substring(0, parseInt(maxLength));
            }

            this.value = this.value.toUpperCase();
        });

    });
};
$.fn.NumeroEntero = function () {
    return this.each(function () {

        $(this).on("paste", function (e) {
            var value = "";
            if (e.originalEvent.clipboardData != undefined) {
                value = e.originalEvent.clipboardData.getData('text');
            } else {
                value = window.clipboardData.getData("Text");
            }

            return /^[0-9]*$/g.test(value);
        });

        //keydown
        var keydownEnable;
        $(this).on("keydown", function (e) {
            keydownEnable = false;
            var key = e.keyCode || e.charCode || e.which;
            if (key === 8 || key === 9 || key === 39) {//backspace,tab,fin,ini,izq,der,sup
                keydownEnable = true;
            }

        });
        //keypress
        $(this).on("keypress", function (e) {

            if (keydownEnable)
                return true;

            var key = e.keyCode || e.which;
            var tecla = String.fromCharCode(key).toLowerCase();
            var value = e.target.value + "" + tecla;

            return /^[0-9]*$/g.test(value);
        });

    });
};
$.fn.NumeroDecimal = function () {
    return this.each(function () {
        //Copy Page
        $(this).on("paste", function (e) {
            var value = "";
            if (e.originalEvent.clipboardData != undefined) {
                value = e.originalEvent.clipboardData.getData('text');
            } else {
                value = window.clipboardData.getData("Text");
            }

            return /^[0-9.]*$/g.test(value);
        });

        //keydown
        var keydownEnable;
        $(this).on("keydown", function (e) {
            keydownEnable = false;
            var key = e.keyCode || e.charCode || e.which;
            if (key === 8 || key === 9 || key === 39) {//backspace,tab,fin,ini,izq,der,sup
                keydownEnable = true;
            }

        });
        //keypress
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

    });
};

function DisableCopyPage(element) {

    $(element).bind("copy", function () {
        return false;
    });
    $(element).on("paste", function () {
        return false;
    });
    $(element).bind("cut", function () {
        return false;
    });
};

/********************************************************************************************/
/*************************FORMATO TEXTO*************************************/
function formatoMilesDecimal(value) {
    if (value == '' || value == undefined || value == null || isNaN(value)) {
        return '0.0';
    };
    
    value = parseFloat(value);
    var toks = value.toFixed(2).replace('-', '').split('.');
    var separados = $.map(toks[0].split('').reverse(), function (elm, i) {

        var p1 = (i % 3 === 0 && i > 0 ? ',' : '');
        var p2 = elm;
        var r = [p1, p2];
        return r;
    }).reverse();
    var unidos = separados.join('') + '.' + toks[1];

    var display = unidos;
    //return value < 0 ? '-' + display : display;
    return display;
};
function formatoMilesEntero(value) {
    if (value == '' || value == undefined || value == null || isNaN(value)) {
        return '0';
    };

    value = parseInt(value);
    var separados = $.map(value.toString().split('').reverse(), function (elm, i) {

        var p1 = (i % 3 === 0 && i > 0 ? ',' : '');
        var p2 = elm;
        var r = [p1, p2];
        return r;
    }).reverse();
    var unidos = separados.join('');

    var display = unidos;
    //return value < 0 ? '-' + display : display;
    return display;
};
/***ENCRYPT****/
function Encrypt(textValue, keyValue) {

    if (textValue === null) {
        return null;
    }
    if (textValue === undefined) {
        return undefined;
    }
    if (textValue.replace(/^\s+|\s+$/gm, '') === "") {
        return textValue;
    }
    var key = CryptoJS.enc.Utf8.parse(keyValue);
    var result = CryptoJS.AES.encrypt(CryptoJS.enc.Utf8.parse(textValue), key,
    {
        keySize: 128 / 8, iv: key,
        mode: CryptoJS.mode.CBC,
        padding: CryptoJS.pad.Pkcs7
    });

    var encrypted = result.toString();

    return encodeURIComponent(encrypted);
}
function Decrypt(encryptedText, pkey) {
    if (encryptedText === null) {
        return null;
    }
    if (encryptedText === undefined) {
        return undefined;
    }

    if (encryptedText.replace(/^\s+|\s+$/gm, '') === "") {
        return encryptedText;
    }
    var key = CryptoJS.enc.Utf8.parse(pkey);

    encryptedText = decodeURIComponent(encryptedText);

    var result = CryptoJS.AES.decrypt(encryptedText, key,
    {
        keySize: 128 / 8, iv: key,
        mode: CryptoJS.mode.CBC,
        padding: CryptoJS.pad.Pkcs7
    });

    var decrypted = result.toString(CryptoJS.enc.Utf8);
    return decrypted;
}

function isJSON(item) {
    item = typeof item !== "string"
        ? JSON.stringify(item)
        : item;

    try {
        item = JSON.parse(item);
    } catch (e) {
        return false;
    }

    if (typeof item === "object" && item !== null) {
        return true;
    }

    return false;
}

/**************VALIDACIONES Y REGLAS***********/
jQuery.validator.addMethod("fechaValida", function (value, element) {

    return /^(((0[1-9]|[12]\d|3[01])\/(0[13578]|1[02])\/((1[6-9]|[2-9]\d)\d{2}))|((0[1-9]|[12]\d|30)\/(0[13456789]|1[012])\/((1[6-9]|[2-9]\d)\d{2}))|((0[1-9]|1\d|2[0-8])\/02\/((1[6-9]|[2-9]\d)\d{2}))|(29\/02\/((1[6-9]|[2-9]\d)(0[48]|[2468][048]|[13579][26])|((16|[2468][048]|[3579][26])00))))$/.test(value);
}, "Debe ingresar una fecha válida");

jQuery.validator.addMethod("correoValido", function (value, element) {

    //return /^([a-zA-Z0-9_\-\.]+)@((\[[0-9]{1,3}\.[0-9]{1,3}\.[0-9]{1,3}\.)|(([a-zA-Z0-9\-]+\.)+))([a-zA-Z]{2,4}|[0-9]{1,3})(\]?)$/.test(value);
    if (value != "")
        return /^(([a-zA-Z]|[0-9])|([-]|[_]|[.]))+[@](([a-zA-Z0-9])|([-])){2,63}[.](([a-zA-Z0-9]){2,63})+([.](([a-zA-Z0-9]){2,63})+)?$/gi.test(value);

    return true;

}, "Debe ingresar un correo válido");

function ValidarFecha(fecha) {

    return /^(((0[1-9]|[12]\d|3[01])\/(0[13578]|1[02])\/((1[6-9]|[2-9]\d)\d{2}))|((0[1-9]|[12]\d|30)\/(0[13456789]|1[012])\/((1[6-9]|[2-9]\d)\d{2}))|((0[1-9]|1\d|2[0-8])\/02\/((1[6-9]|[2-9]\d)\d{2}))|(29\/02\/((1[6-9]|[2-9]\d)(0[48]|[2468][048]|[13579][26])|((16|[2468][048]|[3579][26])00))))$/.test(fecha);
};
function validarSoloEspaciosDobles(value) {
    return !/\s+\s+/g.test(value);
}

function GetRandonId(key) {
    var result = "";
    switch (key) {
        case "00010101000000A940D7BADB":
            result = moment().format("YYMMDDHHmmss") + (1000 + Math.floor((Math.random() * 1000) + 1));
            break;
        case "20180705222655AD68D43F72":
            result = moment().format("YYMMDDHHmmss") + (2000 + Math.floor((Math.random() * 1000) + 1));
            break;
        case "20180713125044BBF7BEE876":
            result = moment().format("YYMMDDHHmmss") + (3000 + Math.floor((Math.random() * 1000) + 1));
            break;
        case "201810122117329CD7543341":
            result = moment().format("YYMMDDHHmmss") + (4000 + Math.floor((Math.random() * 1000) + 1));
            break;
        default:
            result = moment().format("YYMMDDHHmmss") +Math.floor((Math.random() * 1000) + 1);
            break;
    }

    return result;
}