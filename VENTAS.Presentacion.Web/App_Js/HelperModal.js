//File Upload
(function ($) {
    $.widget("jaca.ModalPopUp", {
        options: {
            title: "",
            show: false,
            url: null,
            modalSize: "",
            buttons: "",
            html: null,
            fnOK: null,
            fnCancel: null,
            fnReady: null,
            fnCreated:null
        },
        //propiedades
        //function publicas propias
        show: function () {
            this.element.modal("show");
        },
        hide: function () {

            this.element.modal("hide");
            //var backdrop = $("div.modal-backdrop");
            //backdrop[backdrop.length - 1].remove();

        },
        //createByUrl
        _createByUrl: function () {
            //loaded.bs.modal
        },
        //createByUrl
        _createByElemet: function () {
            this.element.addClass("modal fade");
            this.element.attr("role", "dialog");
            var contentTemp = this.element.html();
            if (this.options.buttons == "") {
                this.options.buttons = '<button name="btnOkPopUp" type="button" class="btn btn-success btn-sm"><i class="fa fa-save"></i>&ensp;Aceptar</button>\
                                        <button name="btnCancelPopUp" class="btn btn-danger btn-sm"><i class="fa fa-window-close"></i>&ensp; Cancelar</button>';
            } else {
                this.options.buttons = this.options.buttons();
            }
            this.element.html('<div>\
                                <div class="modal-dialog ' + (this.options.modalSize == "" ? "" : "modal-" + this.options.modalSize) + '" role="document">\
                                    <div class="modal-content">\
                                        <div class="modal-header" style="color: white; background: #337ab7;padding:5px">\
                                            <div style="font-size:20px">' + this.options.title + '</div>\
                                        </div>\
                                        <div class="modal-body">\
                                            ' + contentTemp + '\
                                        </div>\
                                        <div class="modal-footer">\
                                            ' + this.options.buttons + '\
                                        </div>\
                                    </div>\
                                </div>\
                            </div>');
            this._eventButtons();
            this._eventReady();
            this._eventCreated();
        },
        //createByUrl
        _createByHtml: function () {

        },
        //Event Buttons
        _eventReady: function () {
            var self = this;
            this.element.on("shown.bs.modal", function () {

                //Z-INDEX
                var backdrop = $("div.modal-backdrop");
                if (backdrop.length > 1) {
                    self.element.css("z-index", 1050 + 10 * backdrop.length);
                    $(backdrop[backdrop.length - 1]).css("z-index", 1040 + 10 * backdrop.length);
                }

                //FUNCTION ADITIONAL READY
                if ($.isFunction(self.options.fnReady)) {
                    self.options.fnReady();
                }
            });

            this.element.modal({
                backdrop: 'static',
                keyboard: false,
                show: self.options.show == undefined ? true : self.options.show
            });
        },
        _eventCreated: function () {
            var self = this;
            if ($.isFunction(self.options.fnCreated)) {
                self.options.fnCreated();
            }
        },
        _eventButtons: function () {
            var self = this;
            var btnOkPopUp = this.element.find("button[name='btnOkPopUp']");
            var btnCancelPopUp = this.element.find("button[name='btnCancelPopUp']");



            if ($.isFunction(self.options.fnOk)) {
                btnOkPopUp.unbind("click");
                btnOkPopUp.bind("click", function () {
                    self.options.fnOk();
                });
            }


            btnCancelPopUp.unbind("click");
            btnCancelPopUp.bind("click", function () {

                if ($.isFunction(self.options.fnCancel)) {
                    self.options.fnCancel();
                }

                self.element.modal("hide");
                var backdrop = $("div.modal-backdrop");
                backdrop[backdrop.length - 1].remove();

            });
        },
        //funciones por defecto del ciclo de vida del widget
        _create: function () {

            if (this.options.url) {
                this._createByUrl(this);
            } else if (this.options.html) {
                this._createByHtml(this);
            } else {
                this._createByElemet(this);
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







