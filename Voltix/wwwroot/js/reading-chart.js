/* Voltix: chart el readings (portal + owner).
   Lezem Chart.js ykoun mahmoul abel hal file.

   Tariqtayn:
   - yadawi:  VoltixChart.create('canvasId', data, { maxTicks, toggle })
   - automatic: <canvas id="x" data-vx-chart="single|multi" data-vx-chart-data="{json}"
                data-vx-max-ticks="7" data-vx-toggle="true">
     el canvas el tabi3i byetbanna ba3d el load w ba3d kell live refresh (vx:after-refresh). */
window.VoltixChart = (function () {
    var BLUE = '#2160E8';
    var PALETTE = ['#2160E8', '#12B5CB', '#7A5AF8', '#F79009', '#0B8A5E', '#D444F1'];

    // el metric elli ekhtarou el user (Used / Meter) la ma yerja3 la default ba3d kell refresh
    var chosenMetric = {};

    function setDefaults() {
        Chart.defaults.font.family = '"Manrope", system-ui, sans-serif';
        Chart.defaults.color = '#5B6B86';
    }

    // el zerein "Used / Meter" (iza el safha 3endha)
    function bindToggle(canvas, apply) {
        var scope = canvas.closest('.vx-panel') || document;
        var buttons = scope.querySelectorAll('[data-metric]');

        function select(metric) {
            chosenMetric[canvas.id] = metric;
            buttons.forEach(function (b) {
                b.classList.toggle('active', b.getAttribute('data-metric') === metric);
            });
            apply(metric);
        }

        buttons.forEach(function (btn) {
            btn.addEventListener('click', function () { select(btn.getAttribute('data-metric')); });
        });

        var saved = chosenMetric[canvas.id];
        if (saved && saved !== 'consumption') select(saved);
    }

    function create(canvasId, data, options) {
        options = options || {};
        var canvas = document.getElementById(canvasId);
        if (!canvas || !window.Chart || !data || !data.labels || !data.labels.length) {
            return null;
        }

        var existing = Chart.getChart(canvas);
        if (existing) existing.destroy();

        setDefaults();

        function datasetFor(metric) {
            var isBar = metric === 'consumption';
            return [{
                label: isBar ? 'Used (kWh)' : 'Meter reading (kWh)',
                data: data[metric],
                borderColor: BLUE,
                backgroundColor: isBar ? BLUE : 'rgba(33, 96, 232, .12)',
                borderWidth: 2,
                borderRadius: 6,
                tension: 0.35,
                fill: !isBar,
                pointRadius: 3,
                pointHoverRadius: 5
            }];
        }

        var chart = new Chart(canvas, {
            type: 'bar',
            data: { labels: data.labels, datasets: datasetFor('consumption') },
            options: {
                responsive: true,
                maintainAspectRatio: false,
                interaction: { mode: 'index', intersect: false },
                plugins: {
                    legend: { display: false },
                    tooltip: {
                        callbacks: { label: function (c) { return c.parsed.y + ' kWh'; } }
                    }
                },
                scales: {
                    x: { grid: { display: false }, ticks: { maxTicksLimit: options.maxTicks || 5, maxRotation: 0 } },
                    y: { beginAtZero: true, grid: { color: '#E2E8F3' }, ticks: { maxTicksLimit: 5 } }
                }
            }
        });

        if (options.toggle) {
            bindToggle(canvas, function (metric) {
                var isBar = metric === 'consumption';
                chart.config.type = isBar ? 'bar' : 'line';
                chart.options.scales.y.beginAtZero = isBar;   // el 3adad el taraakomi ma byebda men sifr
                chart.data.datasets = datasetFor(metric);
                chart.update();
            });
        }

        return chart;
    }

    // Owner: khat/bar la kell meter. data = { labels: [], series: [{ meter, name, consumption: [], reading: [] }] }
    function createMulti(canvasId, data, options) {
        options = options || {};
        var canvas = document.getElementById(canvasId);
        if (!canvas || !window.Chart || !data || !data.labels || !data.labels.length) {
            return null;
        }

        var existing = Chart.getChart(canvas);
        if (existing) existing.destroy();

        setDefaults();

        var series = data.series || [];

        function build(metric) {
            return series.map(function (s, i) {
                var color = PALETTE[i % PALETTE.length];
                return {
                    label: s.name ? s.name + ' (' + s.meter + ')' : 'Meter ' + s.meter,
                    data: s[metric],
                    borderColor: color,
                    backgroundColor: metric === 'consumption' ? color : color + '22',
                    borderWidth: 2,
                    borderRadius: 6,
                    tension: 0.35,
                    fill: metric === 'reading' && series.length === 1,
                    spanGaps: true,
                    pointRadius: 3,
                    pointHoverRadius: 5
                };
            });
        }

        var chart = new Chart(canvas, {
            type: 'bar',
            data: { labels: data.labels, datasets: build('consumption') },
            options: {
                responsive: true,
                maintainAspectRatio: false,
                interaction: { mode: 'index', intersect: false },
                plugins: {
                    legend: { display: series.length > 1, labels: { usePointStyle: true, boxWidth: 8 } },
                    tooltip: {
                        callbacks: {
                            label: function (c) { return c.dataset.label + ': ' + c.parsed.y + ' kWh'; }
                        }
                    }
                },
                scales: {
                    x: { stacked: true, grid: { display: false }, ticks: { maxTicksLimit: options.maxTicks || 8, maxRotation: 0 } },
                    y: { stacked: true, beginAtZero: true, title: { display: true, text: 'kWh' }, grid: { color: '#E2E8F3' } }
                }
            }
        });

        if (options.toggle) {
            bindToggle(canvas, function (metric) {
                var isBar = metric === 'consumption';
                chart.config.type = isBar ? 'bar' : 'line';
                chart.options.scales.x.stacked = isBar;
                chart.options.scales.y.stacked = isBar;
                chart.data.datasets = build(metric);
                chart.update();
            });
        }

        return chart;
    }

    // ---------- automatic: canvas[data-vx-chart] ----------
    function mountAll(root) {
        if (!window.Chart) return;
        root.querySelectorAll('canvas[data-vx-chart]').forEach(function (canvas) {
            var data;
            try {
                data = JSON.parse(canvas.getAttribute('data-vx-chart-data'));
            } catch (e) {
                console.warn('Chart data is invalid', e);
                return;
            }

            var options = {
                maxTicks: parseInt(canvas.getAttribute('data-vx-max-ticks'), 10) || undefined,
                toggle: canvas.getAttribute('data-vx-toggle') === 'true'
            };

            if (canvas.getAttribute('data-vx-chart') === 'multi') createMulti(canvas.id, data, options);
            else create(canvas.id, data, options);
        });
    }

    function destroyAll(root) {
        if (!window.Chart) return;
        root.querySelectorAll('canvas').forEach(function (canvas) {
            var chart = Chart.getChart(canvas);
            if (chart) chart.destroy();
        });
    }

    document.addEventListener('DOMContentLoaded', function () { mountAll(document); });
    document.addEventListener('vx:before-refresh', function (e) { destroyAll(e.detail.region); });
    document.addEventListener('vx:after-refresh', function (e) { mountAll(e.detail.region); });

    return { create: create, createMulti: createMulti };
})();
