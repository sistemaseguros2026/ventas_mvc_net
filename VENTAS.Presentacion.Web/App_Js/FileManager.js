//File Upload
(function ($) {
    $.widget("jaca.fileUpload", {
        options: {
            IsDragable: false,
            //url: null,
            fileSize: 3,
            format: "",
            autoLoad: false,
            prepNameToSave: "",
            fnValidationExtend: null
        },
        //propiedades
        //function publicas propias
        getFile: function () {
            return this._fileInfo;
        },
        setBase64: function (base64) {
            
            
            var ofileUpload = this;

            ofileUpload._fileInfo.base64 = base64;

            var img = ofileUpload.element.find("img");
            var divMessage = ofileUpload.element.find("div.caption");

            //img[0].src = "data:image/jpeg;base64," + ofileUpload._fileInfo.base64;
            img[0].src = ofileUpload._fileInfo.base64;
            divMessage.html("");

            var fileUploadSearch = ofileUpload.element.find("div.fileUploadDragSearch");
            var thumbnail = ofileUpload.element.find("div.thumbnail");

            fileUploadSearch.hide();
            thumbnail.show();

            if (thumbnail.css("display") != "none") {
                ofileUpload._changeFileDrag();
            }

        },
        clear: function () {
            
            var ofileUpload = this;
            if (ofileUpload.options.IsDragable)
                ofileUpload._removeFileDrag();
            else {
                ofileUpload._removeFileSimple();
            }

        },
        //Simple
        _estiloSimple: function () {

            if (ofileUpload.options.format === "") {
                ofileUpload._setOption("format", ".jpg,.jpeg,.png,.bmp");
            }

            this.element.addClass("fileUpload");

            this.element.html("<div class='btn-group fileinput-button'>" +
                              "<input type='file' accept='" + ofileUpload.options.format + "'>" +
                              "<button type='button' name='btnSearch' class='btn btn-primary btn-sm'>" +
                              "<i class='fa fa-folder-open fileUploadIcon'></i>" +
                              "</button>" +
                              "<button type='button' name='btnUpload' style='display:none' class='btn btn-default btn-sm' ><i class='fa fa-upload'></i></button>" +
                              "<button type='button' name='btnRemove' style='display:none' class='btn btn-default btn-sm' ><i class='fa fa-trash'></i></button>" +
                              "</div>" +
                              "<div name='fileUploadDetalle'></div>" +
                             "</div>");
            this._eventSimple();

        },
        _eventSimple: function () {

            var ofileUpload = this;

            var input = this.element.find("input");
            var btnSearch = this.element.find("button[name='btnSearch']");
            var btnUpload = this.element.find("button[name='btnUpload']");
            var btnRemove = this.element.find("button[name='btnRemove']");

            //Eventos Button
            input.bind("change", function (e) {
                var files = e.target.files;
                if (ofileUpload._validarArchivo(files)) {
                    ofileUpload._fileValidoSimple();

                } else {
                    input.val("");
                }
            });


            btnUpload.bind("click", function () {
                ofileUpload._uploadFile(function () {
                    btnUpload.hide();
                    input.removeClass("searchToLoad");
                    btnSearch.removeClass("searchToLoad");

                    input.addClass("searchLoaded");
                    btnSearch.addClass("searchLoaded");
                });

            });

            btnRemove.bind("click", function () {
                ofileUpload._removeFileSimple();
            });
        },
        _fileValidoSimple: function () {

            var ofileUpload = this;

            var divMessage = ofileUpload.element.find("div[name='fileUploadDetalle']");

            divMessage.html("<p><strong>archivo:</strong>" + ofileUpload._fileInfo.NOMBRE_ARCHIVO_ORIGEN + "  <strong>tamaño:</strong>" + ofileUpload._getFileSizeString(ofileUpload._fileInfo.TAMANO_ARCHIVO_ORIGEN) + "</p>");

            var btnSearch = this.element.find("button[name='btnSearch']");
            var input = this.element.find("input");
            var btnUpload = this.element.find("button[name='btnUpload']");
            var btnRemove = this.element.find("button[name='btnRemove']");

            input.addClass("searchToLoad");
            btnSearch.addClass("searchToLoad");
            btnUpload.show();
            btnRemove.show();
        },
        _removeFileSimple: function () {
            var ofileUpload = this;

            var input = this.element.find("input");
            var btnSearch = this.element.find("button[name='btnSearch']");
            var btnRemove = this.element.find("button[name='btnRemove']");
            var divMessage = ofileUpload.element.find("div[name='fileUploadDetalle']");

            input.val("");
            input.removeClass("searchToLoad searchLoaded");
            btnSearch.removeClass("searchToLoad searchLoaded");
            divMessage.html("");
            btnRemove.hide();
            this._fileInfoDefault();
        },
        //Drag
        _estiloDragable: function () {
            var ofileUpload = this;

            if (ofileUpload.options.format === "") {
                ofileUpload._setOption("format", ".jpg,.jpeg,.png,.bmp");
            }

            this.element.addClass("fileUploadDrag");

            this.element.html(" <div class='thumbnail'>\
                                    <img src=''/ >\
                                    <div class='caption'></div>\
                                    <div class='botones'>\
                                        <button type='button' name='btnRemove' class='btn btn-danger btn-xs'><i class='ace-icon fa fa-trash'></i></button>\
                                    </div>\
                                </div>\
                                <div class='fileUploadDragSearch'>\
                                    <div class='fileUploadSearchContent'>\
                                        <input type='file' accept='" + ofileUpload.options.format + "'/>\
                                        <span class='fileUploadIcon fa fa-folder-open'></span>\
                                        <span class='fileUploadIconMsg'>Elige un archivo o arrastre hasta aquí</span>\
                                    </div>\
                               </div>");


            this._eventDragable();


        },
        _eventDragable: function () {

            var ofileUpload = this;
            var input = this.element.find("input");

            //Se ajusta el control
            var fileUploadSearch = this.element.find("div.fileUploadDragSearch");
            fileUploadSearch.css({ height: "100%" });
            //fileUploadSearch.css({ height: this.element.height() - 2 });

            //Eventos Drag and Drop
            this.element.bind('drag dragstart dragend dragover dragenter dragleave drop', function (e) {

                e.preventDefault();
                e.stopPropagation();

            }).on('dragover dragenter', function (e) {

                var dt = e.originalEvent.dataTransfer;
                dt.dropEffect = "copy";
                var fileUploadSearchContent = ofileUpload.element.find("div.fileUploadSearchContent");
                fileUploadSearchContent.addClass("dragOver");

            }).on('dragleave dragend drop', function (e) {

                var fileUploadSearchContent = ofileUpload.element.find("div.fileUploadSearchContent");
                fileUploadSearchContent.removeClass("dragOver");

            }).on('drop', function (e) {

                var files = e.originalEvent.dataTransfer.files;

                //Valida el archivo cuando suelta
                if (ofileUpload._validarArchivo(files)) {
                    ofileUpload._fileValidoDrag();

                } else {
                    input.val("");
                }

            });

            //Eventos Button/ trigger al seleccionar el archivo

            input.bind("change", function (e) {
                var files = e.target.files;

                if (ofileUpload._validarArchivo(files)) {
                    ofileUpload._fileValidoDrag();

                } else {
                    input.val("");
                }
            });


            //Eventos Button
            //var btnUpload = this.element.find("button[name='btnUpload']");
            //btnUpload.bind("click", function () {
            //    ofileUpload._uploadFile(function () {
            //        btnUpload.hide();
            //    });

            //});

            var btnRemove = this.element.find("button[name='btnRemove']");
            btnRemove.bind("click", function () {
                ofileUpload._removeFileDrag();
            });
        },
        _fileValidoDrag: function () {

            var ofileUpload = this;
            var img = ofileUpload.element.find("img");
            var divMessage = ofileUpload.element.find("div.caption");

            img[0].src = window.URL.createObjectURL(ofileUpload._fileInfo.file);
            divMessage.html("<p><strong>archivo:</strong>" + ofileUpload._fileInfo.NOMBRE_ARCHIVO_ORIGEN + "  <strong>tamaño:</strong>" + ofileUpload._getFileSizeString(ofileUpload._fileInfo.TAMANO_ARCHIVO_ORIGEN) + "</p>");

            var fileUploadSearch = ofileUpload.element.find("div.fileUploadDragSearch");
            var thumbnail = ofileUpload.element.find("div.thumbnail");

            fileUploadSearch.hide();
            thumbnail.show();

            if (thumbnail.css("display") != "none") {
                ofileUpload._changeFileDrag();
            }
        },
        _changeFileDrag: function () {

            var btnUpload = this.element.find("button[name='btnUpload']");
            btnUpload.show();


        },
        _removeFileDrag: function () {

            var input = this.element.find("input");
            var img = this.element.find("img");
            var fileUploadSearch = this.element.find("div.fileUploadDragSearch");
            var thumbnail = this.element.find("div.thumbnail");

            input.val("");
            img[0].src = "";

            thumbnail.hide();
            fileUploadSearch.show();

            this._fileInfoDefault();
        },
        //Funciones Privadas
        _uploadFile: function (fnCallBack) {


            var ofileUpload = this;
            if (ofileUpload._fileInfo.file) {
                if (window.FormData !== undefined) {

                    //1.obtenemos
                    var file = ofileUpload._fileInfo.file;
                    var fileName = ofileUpload.options.prepNameToSave == "" ? "@." + ofileUpload._fileInfo.EXTENSION_ARCHIVO_ORIGEN : ofileUpload.options.prepNameToSave;
                    var data = new FormData();
                    data.append(fileName, file);

                    $.ajax({
                        type: "POST",
                        url: PROYECTOMED.UrlActionMethod("FileUpload"),
                        contentType: false,
                        processData: false,
                        cache: false,
                        data: data,
                        success: function (result) {
                            result = PROYECTOMED.GetResult(result);
                            if (result.Success) {
                                ofileUpload._fileInfo.NOMBRE_ARCHIVO_ALMACENADO = result.Dato;
                                ofileUpload._fileInfo.isloaded = true;
                                if (typeof fnCallBack == "function") {
                                    fnCallBack();
                                }

                            } else {
                                PROYECTOMED.MostrarMensaje("No se pudo cargar el archivo", "error");
                            }
                        },
                        error: function (xhr, status) {
                            PROYECTOMED.MostrarMensaje("Error al cargar el archivo", "error");
                        }
                    });
                } else {
                    PROYECTOMED.MostrarMensaje("Este navegador no soporta HTML5 carga de archivos", "error");
                }
            }

        },
        _fileInfoDefault: function () {
            this._fileInfo = {
                file: null,
                base64: null,
                isloaded: false,
                //fileSizeMb:0,
                FORMATO_MIME: "",
                NOMBRE_ARCHIVO_ORIGEN: "",
                EXTENSION_ARCHIVO_ORIGEN: "",
                TAMANO_ARCHIVO_ORIGEN: "",
                NOMBRE_ARCHIVO_ALMACENADO: ""


            };
        },
        _validarArchivo: function (files) {
            var self = this;
            if (files.length > 0) {
                var formats = this._getArrayFromString(this.options.format, ",");
                var file = files[0];

                //1.SE EXTRAE LA EXTENSION DEL ARCHIVO 
                var indexPoint = file.name.lastIndexOf(".");
                var extension = file.name.substring(indexPoint, file.name.length).toUpperCase();

                //2. SE VERIFICA LA EXTENSION DEL ARCHIVO
                var extensionOk = false;
                $.each(formats, function (i, v) {
                    if (extension.toUpperCase() === v.toUpperCase()) {
                        extensionOk = true;
                        return false;
                    }
                });
                if (!extensionOk) {
                    MessageAlert({ message: "El archivo no tiene el formato permitido" });
                    return false;
                }

                //3. SE VERIFICA EL TAMAÑO DEL ARCHIVO
                var fileSize = this._getFileSizeInMb(file.size);
                if (fileSize > this.options.fileSize) {
                    MessageAlert({ message: "El archivo supera el tamaño permitido" });
                    return false;
                }

                self._fileInfo.file = file;
                self._fileInfo.FORMATO_MIME = file.type;
                self._fileInfo.NOMBRE_ARCHIVO_ORIGEN = file.name;
                self._fileInfo.EXTENSION_ARCHIVO_ORIGEN = extension;
                self._fileInfo.TAMANO_ARCHIVO_ORIGEN = file.size;


                var myReader = new FileReader();

                myReader.readAsDataURL(file)
                myReader.onload = function (e) {
                    //var indexBase64 = e.target.result.indexOf("base64,") + 7;
                    //self._fileInfo.base64 = e.target.result.substring(indexBase64, e.target.result.length);
                    
                    self._fileInfo.base64 = e.target.result;
                };

                if (typeof this.options.fnValidationExtend == "function") {
                    if (!fnValidationExtend()) {
                        return false;
                    }
                }

                return true;

            }
            return false;
        },
        _getFileSizeInMb: function (fileSize) {
            var kb = fileSize / 1024;
            var mb = kb / 1024;
            var result = mb.toFixed(2);
            return result;

        },
        _getFileSizeString: function (size) {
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

        },
        _getArrayFromString: function (cadena, delimiter) {
            var result = {};
            if (cadena.length > 0) {
                var cadenaSplit = cadena.split(delimiter);
                if (cadenaSplit.length > 0) {
                    result = $.map(cadenaSplit, function (value, index) {
                        return value.length > 0 ? value : null;
                    });
                }
            }
            return result;
        },
        //funciones por defecto del ciclo de vida del widget
        _create: function () {

            this._fileInfoDefault();
            if (this.options.IsDragable) {
                this._estiloDragable(this);
            } else {
                this._estiloSimple(this);
            }

            //return this;
        },
        _setOption: function (key, value) {
            this.options[key] = value;
            $.Widget.prototype._setOption.apply(this, arguments);
        },
        _destroy: function () {
            $.Widget.prototype.destroy.call(this);
        }
        //_trigger:function (){}
    });
}(jQuery));


//File Download

