function PaginationGridViewModel(options) {


    var self = this;
    self.pageNumber = ko.observable(1);
    self.pageSize = options != undefined ? (options.pageSize != undefined ? options.pageSize : 15) : 15;
    self.TotalPages = ko.observable(0);
    self.TotalRows = ko.observable(0);
    self.Data = ko.observableArray([]);
    self.PaginationListar = function () {
    };
    self.Buscar = function () {
        self.pageNumber(1);
        self.PaginationListar();
    };
    self.firstPage = function () {
        if (self.pageNumber() != 1) {
            self.pageNumber(1);

            self.PaginationListar();
        }
    };
    self.lastPage = function () {
        if (self.pageNumber() != self.TotalPages()) {
            self.pageNumber(self.TotalPages());

            self.PaginationListar();
        }
    };
    self.previousPage = function () {

        if (self.pageNumber() != 1) {
            self.pageNumber(self.pageNumber() - 1);

            self.PaginationListar();
        }
    };
    self.nextPage = function () {

        if (self.pageNumber() != self.TotalPages()) {
            self.pageNumber(parseInt(self.pageNumber()) + 1);
            self.PaginationListar();
        }
    };

}

ko.bindingHandlers.ddlPaginationGrid = {
    init: function (element, valueAccessor, allBindings, viewModel, bindingContext) {

        ko.utils.registerEventHandler(element, 'change', function (event) {
            var observableGrid = valueAccessor();

            if (event.originalEvent != undefined) {
                observableGrid.pageNumber(parseInt(this.value));

                if (observableGrid.PaginationListar != undefined)
                    observableGrid.PaginationListar();
            }

        });

    },
    update: function (element, valueAccessor, allBindings, viewModel, bindingContext) {
        var observableGrid = valueAccessor();
        $(element).find("option").remove().end();

        for (var i = 1; i <= observableGrid.TotalPages() ; i++) {
            var $option = $("<option />");
            $option.attr("value", i).text("Página " + i);
            $(element).append($option);
        }

    }
};

ko.bindingHandlers.fechaCorta = {
    init: function (element, valueAccessor, allBindings, viewModel, bindingContext) {


        var fnOnBlur = function () {

            var observable = valueAccessor();
            var valid = /^(((0[1-9]|[12]\d|3[01])\/(0[13578]|1[02])\/((1[6-9]|[2-9]\d)\d{2}))|((0[1-9]|[12]\d|30)\/(0[13456789]|1[012])\/((1[6-9]|[2-9]\d)\d{2}))|((0[1-9]|1\d|2[0-8])\/02\/((1[6-9]|[2-9]\d)\d{2}))|(29\/02\/((1[6-9]|[2-9]\d)(0[48]|[2468][048]|[13579][26])|((16|[2468][048]|[3579][26])00))))$/.test(element.value);
            if (!valid)
                element.value = "";

            observable(element.value);
        };
        var fnOnKeyPress = function (event) {
            //
            if (event.keyCode != 8 && event.keyCode != 9 && event.keyCode != 35 && event.keyCode != 36 && event.keyCode != 37 && event.keyCode != 39) {
                soloNumeros(event);
            }

        };
        var fnOnKeyUp = function (event) {
            //
            //&& event.keyCode != 46 SUP
            //&& event.keyCode != 35 FIN
            //&& event.keyCode != 36 INICIO
            //&& event.keyCode != 37 <--
            //&& event.keyCode != 39 -->
            if (event.keyCode != 8 && event.keyCode != 9 && event.keyCode != 35 && event.keyCode != 36 && event.keyCode != 37 && event.keyCode != 39) {
                var valor = this.value.replace(/\//g, "");

                if (valor.length > 4) {
                    this.value = valor.substr(0, 2) + "/" + valor.substr(2, 2) + "/" + valor.substr(4, (valor.length <= 8 ? valor.length - 4 : 4));
                } else if (valor.length > 2) {

                    if (valor.length == 4)
                        this.value = valor.substr(0, 2) + "/" + valor.substr(2, valor.length - 2) + "/";
                    else
                        this.value = valor.substr(0, 2) + "/" + valor.substr(2, valor.length - 2);
                } else {
                    if (valor.length == 2)
                        this.value = valor + "/";
                    else
                        this.value = valor;
                }

            }

        };
        //ko.utils.registerEventHandler(element, 'change', fnOnChange);
        ko.utils.registerEventHandler(element, 'blur', fnOnBlur);
        ko.utils.registerEventHandler(element, 'keypress', fnOnKeyPress);
        ko.utils.registerEventHandler(element, 'keyup', fnOnKeyUp);

        $(element).attr("oncopy", "return false;");
        $(element).attr("onpaste", "return false;");
        $(element).attr("oncut", "return false;");
        $(element).attr("onDrag", "return false;");
        $(element).attr("onDrop", "return false;");

    },
    update: function (element, valueAccessor, allBindings, viewModel, bindingContext) {

        var date = ko.utils.unwrapObservable(valueAccessor());
        var observable = valueAccessor();
        if (date != null && date.length != undefined) {

            if (typeof date == "string" && ValidarFecha(date)) {
                $(element).val(date);
                observable(date);
                return true;
            }
            else if (date.substr(1, 4) != 'Date')
                return false;

            var d = new Date(parseInt(date.substr(6)));
            var dL = d.toLocaleDateString().split("/");//"en-GB"

            var day = (dL[0].length >= 2 ? dL[0] : "0" + dL[0]);
            var month = (dL[1].length >= 2 ? dL[1] : "0" + dL[1]);
            var year = dL[2];

            if (element.tagName == "INPUT") {
                $(element).val(day + "/" + month + "/" + year);
                observable($(element).val());
            }
            else {
                $(element).text(day + "/" + month + "/" + year);
                if (ko.isObservable(observable))
                    observable($(element).text());
            }

        }


    }

};


ko.components.register('datagrid-pagination', {
    viewModel: function (params) {
        // Data: value is either null, 'like', or 'dislike'
        this.observableGrid = params.observableGrid();

    },
    template:
        '<div class="paginacion">\
        <div style="width: 35%; text-align: left;">\
        <!-- ko if:observableGrid.TotalPages()>0 -->\
        <span data-bind="text:observableGrid.pageNumber"></span>- <span data-bind="text:observableGrid.TotalPages()"></span>de\
        <!-- /ko -->\
        <span data-bind="text:observableGrid.TotalRows"></span>Registros\
    </div>\
    <div style="width: 65%;">\
        <!-- ko if:observableGrid.TotalPages()>0 -->\
        <!--boton first-->\
        <a data-bind="click:observableGrid.firstPage  , css: { disabled:observableGrid.pageNumber() == 1 }" href="#" style="float: left">\
            <div>\
                <div class="icono-arrow-left" style="margin-bottom: -20px; margin-left: 12px"></div>\
                <div class="icono-arrow-left" style="margin-top: -5px; margin-left: 5px"></div>\
            </div>\
        </a>\
        <!--boton previous-->\
        <a data-bind="click:observableGrid.previousPage, css: { disabled:observableGrid.pageNumber() == 1 }" href="#" style="float: left">\
            <div class="icono-arrow-left"></div>\
        </a>\
        <!--combo select-->\
        <select data-bind="ddlPaginationGrid:observableGrid, value:observableGrid.pageNumber" style="float: left;height:26px !important;"></select>\
        <!--boton next-->\
        <a data-bind="click:observableGrid.nextPage, css: { disabled:observableGrid.pageNumber()>=observableGrid.TotalPages() }" href="#" style="float: left">\
            <div class="icono-arrow-right"></div>\
        </a>\
        <!--boton last-->\
        <a data-bind="click:observableGrid.lastPage, css: { disabled:observableGrid.pageNumber() >=observableGrid.TotalPages() }" href="#" style="float: left">\
            <div>\
                <div class="icono-arrow-right" style="margin-bottom: -12px; margin-left: 2px"></div>\
                <div class="icono-arrow-right" style="margin-top: -20px; margin-left: 8px"></div>\
            </div>\
        </a>\
        <!-- /ko -->\
    </div>\
</div>'
});
//Esto aun no se ha terminado
ko.components.register('datagrid-button', {
    viewModel: function (params) {
        // Data: value is either null, 'like', or 'dislike'
        this.observableGrid = params.observableGrid();

    },
    template:
        '<div class="paginacion">\
        <div style="width: 35%; text-align: left;">\
        <!-- ko if:observableGrid.TotalPages()>0 -->\
        <span data-bind="text:observableGrid.pageNumber"></span>- <span data-bind="text:observableGrid.TotalPages()"></span>de\
        <!-- /ko -->\
        <span data-bind="text:observableGrid.TotalRows"></span>Registros\
    </div>\
    <div style="width: 65%;">\
        <!-- ko if:observableGrid.TotalPages()>0 -->\
        <!--boton first-->\
        <a data-bind="click:observableGrid.firstPage  , css: { disabled:observableGrid.pageNumber() == 1 }" href="#" style="float: left">\
            <div>\
                <div class="icono-arrow-left" style="margin-bottom: -12px; margin-left: 2px"></div>\
                <div class="icono-arrow-left" style="margin-top: -5px; margin-left: 5px"></div>\
            </div>\
        </a>\
        <!--boton previous-->\
        <a data-bind="click:observableGrid.previousPage, css: { disabled:observableGrid.pageNumber() == 1 }" href="#" style="float: left">\
            <div class="icono-arrow-left"></div>\
        </a>\
        <!--combo select-->\
        <select data-bind="ddlPaginationGrid:observableGrid, value:observableGrid.pageNumber" style="float: left"></select>\
        <!--boton next-->\
        <a data-bind="click:observableGrid.nextPage, css: { disabled:observableGrid.pageNumber()>=observableGrid.TotalPages() }" href="#" style="float: left">\
            <div class="icono-arrow-right"></div>\
        </a>\
        <!--boton last-->\
        <a data-bind="click:observableGrid.lastPage, css: { disabled:observableGrid.pageNumber() >=observableGrid.TotalPages() }" href="#" style="float: left">\
            <div>\
                <div class="icono-arrow-right" style="margin-bottom: -12px; margin-left: 2px"></div>\
                <div class="icono-arrow-right" style="margin-top: -5px; margin-left: 5px"></div>\
            </div>\
        </a>\
        <!-- /ko -->\
    </div>\
</div>'
});

