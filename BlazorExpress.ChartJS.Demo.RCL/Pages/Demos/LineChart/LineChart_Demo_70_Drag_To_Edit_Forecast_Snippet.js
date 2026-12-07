// In your own script file, loaded after Chart.js, chartjs-plugin-dragdata and blazorexpress.chartjs.js.

// chartjs-plugin-dragdata registers itself for every chart when its script loads, so the points of every chart could be
// dragged. Take it out, then register it by name: only charts that list "dragData" in their plugins use it.
Chart.unregister(ChartJSDragDataPlugin.default);
blazorexpress.chartjs.registerPlugin('dragData', ChartJSDragDataPlugin.default);

// onDragStart: only the forecast (dataset 1) from July (index 6) on can be dragged. Returning false cancels the drag.
blazorexpress.chartjs.registerFunction('demo.forecastCanDrag', (event, datasetIndex, index) => datasetIndex === 1 && index >= 6);

// The component calls connect with a function name of its own and a DotNetObjectReference. The drag-end function
// registered under that name sends the dragged point's new value to the component's OnPointDragged method.
window.demoForecastEditor = {
    connect: (functionName, dotNetRef) =>
        blazorexpress.chartjs.registerFunction(functionName, (event, datasetIndex, index, value) =>
            dotNetRef.invokeMethodAsync('OnPointDragged', datasetIndex, index, value)),
};
