var _ReporteVM = new ReporteVM();
$(document).ready(function () {

    ko.applyBindings(_ReporteVM, document.getElementById("divReporte"));


    $(".date").datetimepicker({
        viewMode: 'months',
        format: 'MM/YYYY',
        locale: "es"

    });
    $("#cboOrdenar").val("1");
    //$("#txtFechaInicioFiltro").val(moment().startOf('month').format('DD/MM/YYYY'));
    //$("#txtFechaFinFiltro").val(moment().endOf('month').format('DD/MM/YYYY'));
    //$("#txtFechaInicioFiltro").val(moment().startOf('month').format('DD/MM/YYYY'));
    //$("#txtFechaFinFiltro").val(moment().endOf('month').format('DD/MM/YYYY'));


});



function ReporteVM() {
    var self = this;
    self.Grilla = ko.observableArray([]);

    //ACCIONES
    self.Buscar = function () {
        self.Consolidado();
        self.Detalle();

    }
    self.Consolidado = function () {
        self.Grilla([]);

        AjaxRequest({
            url: '/Reportes/Reporte/ObtenerVentaArticulosTop',
            data: {
                ID_SUCURSAL: CONF.PARAMETROS.USUARIO_SUCURSAL_SELECTED.ID_SUCURSAL,
                TOP: $("#cboTop").val(),
                ORDENAR: 1,//$("#cboOrdenar").val(),
                FECHA_INICIO: "01/" + $("#txtFechaInicioFiltro").val(),
                FECHA_FIN: "01/" + $("#txtFechaFinFiltro").val()
            },
            success: function (response) {
                self.Grilla(response);
            }
        });
    }
    self.Detalle = function () {
        AjaxRequest({
            url: '/Reportes/Reporte/ObtenerVentaArticulosTopDetalle',
            data: {
                ID_SUCURSAL: CONF.PARAMETROS.USUARIO_SUCURSAL_SELECTED.ID_SUCURSAL,
                TOP: $("#cboTop").val(),
                ORDENAR: 1,//$("#cboOrdenar").val(),
                FECHA_INICIO: "01/" + $("#txtFechaInicioFiltro").val(),
                FECHA_FIN: "01/" + $("#txtFechaFinFiltro").val()
            },
            success: function (response) {
                self.DetalleRender(response);
            }
        });
    }
    self.DetalleRender = function (data) {

        var categorias = self.GetCategorias();
        var series = self.GetSeries(data);

        Highcharts.chart('divArticulosTopDetalle', {
            chart: {
                type: 'line'
            },
            title: {
                //text: 'Lista de Articulos más vendidos por ' + ($("#cboOrdenar").val() == "1" ? " Cantidades" : " Montos")
                text: 'Lista de Articulos más vendidos por  Cantidades'
            },
            subtitle: {
                text: 'de ' + $("#txtFechaInicioFiltro").val() + ' hasta ' + $("#txtFechaFinFiltro").val()
            },
            xAxis: {
                categories: categorias
            },
            yAxis: {
                title: {
                    text: 'Artículos'
                }
            },
            plotOptions: {
                line: {
                    dataLabels: {
                        enabled: true
                    },
                    enableMouseTracking: false
                }
            },
            series: series
        });
    }
    self.GetCategorias = function () {
        
        var result = [];
        var anioIni = parseInt($("#txtFechaInicioFiltro").val().split("/")[1]);
        var mesIni = parseInt($("#txtFechaInicioFiltro").val().split("/")[0]);
        var anioFin = parseInt($("#txtFechaFinFiltro").val().split("/")[1]);
        var mesFin = parseInt($("#txtFechaFinFiltro").val().split("/")[0]);

        for (var anio = anioIni; anio <= anioFin; anio++) {
            //anio<anioFin
            if (anio < anioFin) {
                for (var mes1 = mesIni; mes1 <= 12; mes1++) {
                    result.push(mes1.toString() + "-" + anio.toString());
                }
            } else {
                for (var mes2 = (anioIni === anioFin ? mesIni : 1) ; mes2 <= mesFin; mes2++) {
                    result.push(mes2.toString() + "-" + anio.toString());
                }
            }
        }

        return result;

    }
    self.GetSeries = function (data) {

        var codArticulos = [...new Set(data.map(item => item.CODIGO))];
        var result = [];
        codArticulos.forEach(function (cod) {

            var valores = [];
            //if ($("#cboOrdenar").val() == "1") {
            valores = data.filter(item => item.CODIGO == cod).map(item => item.CANTIDAD);
            //} else {
            //    valores = data.filter(item => item.CODIGO == cod).map(item => item.MONTO);
            //}

            result.push({
                name: cod,
                data: valores
            });

        });

        return result;
    }
    self.Imprimir = function () {


    };
}

