$(document).ready(function () {
    
    GraficaVentasMensuales();
    GraficaTopProductos();
    GraficaMargenGanancia();
    GraficaVentasVendedor();
});

// 1
function GraficaVentasMensuales() {
    $.ajax({
        type: "GET",
        url: "/Inicio/Dashboard/VentasMes",
        contentType: "application/json; charset=utf-8",
        dataType: "json",
        success: function (data) {
            console.log("Datos de ventas mensuales:", data);

            
            const meses = [];
            const totalVentas = [];
            const numeroVentas = [];

            
            const datosProcesados = data.map(item => ({
                anio: parseInt(item.anio),
                mes: parseInt(item.mes),
                numeroVentas: parseInt(item.numeroVentas),
                totalVentas: parseFloat(item.totalVentas)
            }));

           
            datosProcesados.sort((a, b) => {
                if (a.anio !== b.anio) return a.anio - b.anio;
                return a.mes - b.mes;
            });

           
            const nombresMeses = [
                'Enero', 'Febrero', 'Marzo', 'Abril', 'Mayo', 'Junio',
                'Julio', 'Agosto', 'Septiembre', 'Octubre', 'Noviembre', 'Diciembre'
            ];

          
            datosProcesados.forEach(item => {
                meses.push(`${nombresMeses[item.mes - 1]} ${item.anio}`);
                totalVentas.push(item.totalVentas);
                numeroVentas.push(item.numeroVentas);
            });

          
            Highcharts.chart('chartVentasMensuales', {
                chart: {
                    type: 'line'
                },
                title: {
                    text: ''
                },
                xAxis: {
                    categories: meses,
                    crosshair: true
                },
                yAxis: [{
                    title: {
                        text: 'Total Ventas ($)'
                    }
                }, {
                    title: {
                        text: 'Número de Ventas'
                    },
                    opposite: true
                }],
                tooltip: {
                    shared: true
                },
                legend: {
                    align: 'center',
                    verticalAlign: 'bottom',
                    layout: 'horizontal'
                },
                series: [{
                    name: 'Total Ventas ($)',
                    type: 'column',
                    yAxis: 0,
                    data: totalVentas,
                    /*color: '#3c3d3d',*/
                    tooltip: {
                        valuePrefix: '$'
                    }
                }, {
                    name: 'Número de Ventas',
                    type: 'spline',
                    yAxis: 1,
                    data: numeroVentas,
                    marker: {
                        enabled: true
                    }
                }]
            });
        },
        error: function (error) {
            console.error("Error al cargar datos de ventas mensuales:", error);
            alert("Error al cargar datos de ventas mensuales");
        }
    });
}

// 2
function GraficaTopProductos() {
    $.ajax({
        type: "GET",
        url: "/Inicio/Dashboard/TopProductos",
        contentType: "application/json; charset=utf-8",
        dataType: "json",
        success: function (data) {
            console.log("Datos de top 10 productos:", data);

            
            const nombres = [];
            const unidades = [];
            const totales = [];

           
            data.sort((a, b) => b.unidadesVendidas - a.unidadesVendidas);

           
            const top10 = data.slice(0, 10);

          
            top10.forEach(item => {
                nombres.push(item.nombre);
                unidades.push(parseInt(item.unidadesVendidas));
                totales.push(parseFloat(item.totalVendido));
            });

         
            Highcharts.chart('chartTop10Productos', {
                chart: {
                    type: 'bar'
                },
                title: {
                    text: ''
                },
                xAxis: {
                    categories: nombres,
                    title: {
                        text: null
                    }
                },
                yAxis: {
                    title: {
                        text: 'Unidades Vendidas'
                    }
                },
                plotOptions: {
                    bar: {
                        dataLabels: {
                            enabled: true
                        }
                    }
                },
                legend: {
                    enabled: false
                },
                tooltip: {
                     
                    
                },
                series: [{
                    name: 'Unidades Vendidas',
                    data: unidades,
                   /* color: '#3c3d3d'*/
                }]
            });
          },
         error: function (error) {
            console.error("Error al cargar datos de top 10 productos:", error);
            alert("Error al cargar datos de top 10 productos");
        }
    });
}

// 3
function GraficaMargenGanancia() {
    $.ajax({
        type: "GET",
        url: "/Inicio/Dashboard/MargenGa_Producto",
        contentType: "application/json; charset=utf-8",
        dataType: "json",
        success: function (data) {
            console.log("Datos de margen de ganancia:", data);

            
            const productosTopMargen = data
                .sort((a, b) => parseFloat(b.margenPorcentaje) - parseFloat(a.margenPorcentaje))
                .slice(0, 10);

            const datosGrafica = productosTopMargen.map(item => ({
                name: item.nombre,
                y: parseFloat(item.margenPorcentaje)
            }));

            
            Highcharts.chart('chartMargenGanancia', {
                chart: {
                    plotBackgroundColor: null,
                    plotBorderWidth: null,
                    plotShadow: false,
                    type: 'pie'
                },
                title: {
                    text: ''
                },
                tooltip: {
                    pointFormat: '{series.name}: <b>{point.percentage:.1f}%</b>'
                },
                accessibility: {
                    point: {
                        valueSuffix: '%'
                    }
                },
                plotOptions: {
                    pie: {
                        allowPointSelect: true,
                        cursor: 'pointer',
                        dataLabels: {
                            enabled: true,
                            format: '<b>{point.name}</b>: {point.percentage:.1f} %'
                        }
                    }
                },
                series: [{
                    name: 'Margen',
                    colorByPoint: true,
                    data: datosGrafica,
                   /* color: '#3c3d3d'*/
                }]
            });
        },
        error: function (error) {
            console.error("Error al cargar datos de margen de ganancia:", error);
            alert("Error al cargar datos de margen de ganancia");
        }
    });
}

// 4
function GraficaVentasVendedor() {
    $.ajax({
        type: "GET",
        url: "/Inicio/Dashboard/Ventas_Vendedor",
        contentType: "application/json; charset=utf-8",
        dataType: "json",
        success: function (data) {
            console.log("Datos de ventas por vendedor:", data);

           
            const nombres = [];
            const totales = [];
            const cantidades = [];

            
            data.sort((a, b) => parseFloat(b.totalVendido) - parseFloat(a.totalVendido));

            
            data.forEach(item => {
                nombres.push(item.nombreVendedor);
                totales.push(parseFloat(item.totalVendido));
                cantidades.push(parseInt(item.numeroVentas));
            });

           
            Highcharts.chart('chartVentasVendedor', {
                chart: {
                    type: 'column'
                },
                title: {
                    text: 'Últimos 3 Meses'
                },
                xAxis: {
                    categories: nombres,
                    crosshair: true
                },
                yAxis: [{
                    min: 0,
                    title: {
                        text: 'Total Vendido ($)'
                    }
                }, {
                    title: {
                        text: 'Número de Ventas'
                    },
                    opposite: true
                }],
                tooltip: {
                    shared: true
                },
                plotOptions: {
                    column: {
                        pointPadding: 0.2,
                        borderWidth: 0
                    }
                },
                series: [{
                    name: 'Total Vendido ($)',
                    type: 'column',
                    yAxis: 0,
                    data: totales,
                   /* color: '#3c3d3d',*/
                    tooltip: {
                        valuePrefix: '$'
                    }
                }, {
                    name: 'Número de Ventas',
                    type: 'spline',
                    yAxis: 1,
                    data: cantidades,
                    tooltip: {
                        valueDecimals: 0
                    }
                }]
            });
        },
        error: function (error) {
            console.error("Error al cargar datos de ventas por vendedor:", error);
            alert("Error al cargar datos de ventas por vendedor");
        }
    });
}