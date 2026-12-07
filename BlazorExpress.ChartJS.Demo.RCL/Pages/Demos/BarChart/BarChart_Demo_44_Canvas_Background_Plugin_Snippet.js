// In your own script file, loaded after Chart.js and blazorexpress.chartjs.js.
// A Chart.js plugin of your own, registered by name. It fills the whole canvas behind the chart, so an exported image
// gets this background instead of a transparent one. Chart.js passes it options.plugins.canvasBackground (its id) as `options`.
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
