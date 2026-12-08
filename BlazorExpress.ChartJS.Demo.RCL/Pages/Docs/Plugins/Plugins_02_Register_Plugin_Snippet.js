// In your own script file, loaded after Chart.js and blazorexpress.chartjs.js, before any chart is created.

// 1. A plugin of your own: an object with an id and Chart.js plugin hooks.
blazorexpress.chartjs.registerPlugin('demo.canvasBackground', {
    id: 'canvasBackground',
    beforeDraw: (chart, args, options) => {
        const { ctx } = chart;
        ctx.save();
        ctx.globalCompositeOperation = 'destination-over';
        ctx.fillStyle = options.color ?? '#ffffff';
        ctx.fillRect(0, 0, chart.width, chart.height);
        ctx.restore();
    },
});

// 2. A plugin from its own script tag. Some plugins, chartjs-plugin-dragdata among them, register themselves with Chart.js
//    for every chart when they load. Take such a plugin out first, so only the charts that list its name use it.
Chart.unregister(ChartJSDragDataPlugin.default);
blazorexpress.chartjs.registerPlugin('dragData', ChartJSDragDataPlugin.default);
