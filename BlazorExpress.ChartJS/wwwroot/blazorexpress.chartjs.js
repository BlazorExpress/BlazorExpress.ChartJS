if (!window.blazorexpress) {
    window.blazorexpress = {};
}

if (!window.blazorexpress.chartjs) {
    window.blazorexpress.chartjs = {};
}

(() => {
    const minimumChartJsVersion = '4.6.0';
    let isChartJsVersionChecked = false;

    // Image export waits for a running animation, but never longer than this (a looping animation never ends).
    const maxAnimationWaitMs = 5000;

    // Per-chart state the library keeps beside Chart.js: event options, the .NET reference, and the
    // visibility changed at runtime, which `update` re-applies after it hands Chart.js the matched and new datasets.
    const chartStates = new WeakMap();

    // Functions the app registered by name (rule "consumer JS function references"). C# sends a reference as
    // { "$chartFunction": "<name>" }. Only this map is consulted: names are never looked up on `window` or evaluated as code.
    const registeredFunctions = new Map();
    const functionMarkerKey = '$chartFunction';

    const isFunctionMarker = value =>
        value !== null && typeof value === 'object' && !Array.isArray(value)
        && typeof value[functionMarkerKey] === 'string' && Object.keys(value).length === 1;

    const getRegisteredFunction = (name, path) => {
        const fn = registeredFunctions.get(name);
        if (!fn)
            console.error(`BlazorExpress.ChartJS: no function is registered as "${name}" for ${path}. `
                + 'Register it with blazorexpress.chartjs.registerFunction before the chart is created or updated. The option keeps its Chart.js default.');

        return fn;
    };

    // Swaps every reference in `target` for its registered function, in place. A reference that is not registered is
    // removed, so Chart.js uses its default. `skipKey` leaves one top-level key alone (a dataset's `data`: points never hold functions).
    const resolveFunctionReferences = (target, path, skipKey) => {
        if (target === null || typeof target !== 'object')
            return;

        const isArray = Array.isArray(target);
        for (const key of Object.keys(target)) {
            if (key === skipKey)
                continue;

            const value = target[key];
            const childPath = isArray ? `${path}[${key}]` : `${path}.${key}`;

            if (isFunctionMarker(value)) {
                const fn = getRegisteredFunction(value[functionMarkerKey], childPath);
                if (fn)
                    target[key] = fn;
                else if (isArray)
                    target[key] = undefined;
                else
                    delete target[key];
            }
            else if (value !== null && typeof value === 'object') {
                resolveFunctionReferences(value, childPath);
            }
        }
    };

    const resolveDatasetFunctions = (dataset, path) => resolveFunctionReferences(dataset, path, 'data');

    // Runs once per create, update or added dataset, never per draw.
    const resolveChartFunctions = (data, options) => {
        resolveFunctionReferences(options, 'options');
        (data?.datasets ?? []).forEach((dataset, index) => resolveDatasetFunctions(dataset, `data.datasets[${index}]`));
    };

    const registerFunction = (name, fn) => {
        if (typeof name !== 'string' || name.trim() === '') {
            console.error('BlazorExpress.ChartJS: registerFunction needs a non-empty name.');
            return false;
        }

        if (typeof fn !== 'function') {
            console.error(`BlazorExpress.ChartJS: registerFunction("${name}") needs a function.`);
            return false;
        }

        registeredFunctions.set(name, guardRegisteredFunction(name, fn));
        return true;
    };

    // Chart.js calls tick and label functions synchronously while the library creates or updates a chart, so a throw would
    // reach .NET through interop. The guard logs the first error per registration to the console and returns `undefined`,
    // which Chart.js treats as an unset value, so the chart keeps drawing.
    const guardRegisteredFunction = (name, fn) => {
        let hasLoggedError = false;

        return function (...args) {
            try {
                return fn.apply(this, args);
            }
            catch (error) {
                if (!hasLoggedError) {
                    hasLoggedError = true;
                    console.error(`BlazorExpress.ChartJS: the function registered as "${name}" threw an error.`, error);
                }

                return undefined;
            }
        };
    };

    // Plugins the app registered by name (rule PLUGIN-001). A chart lists the name in its plugin names, and only this map is
    // consulted: names are never looked up on `window` or evaluated as code.
    const registeredPlugins = new Map();

    // Official plugins the library types in C#. Their script-tag builds register themselves with Chart.js when they load.
    const typedPluginScripts = { annotation: 'chartjs-plugin-annotation', zoom: 'chartjs-plugin-zoom' };
    const warnedMissingPlugins = new Set();

    const registerPlugin = (name, plugin) => {
        if (typeof name !== 'string' || name.trim() === '') {
            console.error('BlazorExpress.ChartJS: registerPlugin needs a non-empty name.');
            return false;
        }

        if (plugin === null || typeof plugin !== 'object' || typeof plugin.id !== 'string' || plugin.id.trim() === '') {
            console.error(`BlazorExpress.ChartJS: registerPlugin("${name}") needs a Chart.js plugin object with an id.`);
            return false;
        }

        registeredPlugins.set(name, plugin);
        return true;
    };

    // The plugins one chart adds to its config: `ChartDataLabels` as before, and every other name from the registry.
    const resolveChartPlugins = (plugins) => {
        const resolved = [];

        for (const name of plugins ?? []) {
            if (name === 'ChartDataLabels')
                continue;

            const plugin = registeredPlugins.get(name);
            if (!plugin) {
                console.error(`BlazorExpress.ChartJS: no plugin is registered as "${name}". `
                    + 'Register it with blazorexpress.chartjs.registerPlugin before the chart is created. The chart is drawn without it.');
                continue;
            }

            if (!resolved.includes(plugin))
                resolved.push(plugin);
        }

        return resolved;
    };

    const applyDataLabelsBackgroundColor = (options) => {
        options.plugins ??= {};
        options.plugins.datalabels ??= {};
        options.plugins.datalabels.backgroundColor = function (context) {
            // A function colour (C# BackgroundColorFunction) is called with the label's context, because the
            // datalabels plugin resolves a scriptable option only one level deep.
            const backgroundColor = context.dataset.backgroundColor;
            return typeof backgroundColor === 'function' ? backgroundColor.call(this, context) : backgroundColor;
        };
    };

    // Options are replaced on every update, so the legend handler is set again each time. A registered `onClick`
    // (C# ChartFunction) replaces Chart.js's default toggle, as in Chart.js (rule "consumer JS function references").
    const applyEventHandlers = (options) => {
        if (!options)
            return;

        options.plugins ??= {};
        options.plugins.legend ??= {};

        const current = options.plugins.legend.onClick;
        const consumerOnClick = typeof current === 'function' && !current.isLibraryLegendHandler ? current : null;

        const onClick = function (e, legendItem, legend) {
            return handleLegendClick.call(this, e, legendItem, legend, consumerOnClick);
        };
        onClick.isLibraryLegendHandler = true;

        options.plugins.legend.onClick = onClick;

        applyZoomEventHandlers(options.plugins.zoom);
        applyAnnotationOptions(options.plugins.annotation);
    };

    const annotationEvents = [
        ['click', 'HandleAnnotationClickAsync', 'hasAnnotationClick'],
        ['enter', 'HandleAnnotationEnterAsync', 'hasAnnotationEnter'],
        ['leave', 'HandleAnnotationLeaveAsync', 'hasAnnotationLeave'],
    ];

    // chartjs-plugin-annotation events reach .NET (OnAnnotationClick, OnAnnotationEnter, OnAnnotationLeave) with the annotation's name.
    // The plugin calls an annotation's own handler instead of the plugin-level one, so both levels are wrapped; a registered consumer
    // function (C# ChartFunction) still runs first (rule "consumer JS function references").
    const applyAnnotationOptions = (annotationOptions) => {
        if (!isObject(annotationOptions))
            return;

        annotationEvents.forEach(([key, method, flag]) => wrapAnnotationHandler(annotationOptions, key, method, flag));

        const annotations = annotationOptions.annotations;
        const list = Array.isArray(annotations) ? annotations : isObject(annotations) ? Object.values(annotations) : [];
        list.filter(isObject).forEach(annotation => {
            annotationEvents
                .filter(([key]) => typeof annotation[key] === 'function')
                .forEach(([key, method, flag]) => wrapAnnotationHandler(annotation, key, method, flag));

            guardAnnotationDisplay(annotation);
        });
    };

    const wrapAnnotationHandler = (target, key, method, flag) => {
        const current = target[key];
        if (current?.isLibraryAnnotationHandler)
            return;

        const consumer = typeof current === 'function' ? current : null;

        const handler = function (context) {
            const result = consumer?.apply(this, arguments);

            const chart = context?.chart;
            const state = chart ? chartStates.get(chart) : undefined;
            if (state?.eventOptions[flag] && state.dotNetObjectReference) {
                const name = context.id ?? context.element?.options?.id;
                state.dotNetObjectReference.invokeMethodAsync(method, { name: isMissing(name) ? null : String(name) }).catch(() => { });
            }

            return result;
        };
        handler.isLibraryAnnotationHandler = true;

        target[key] = handler;
    };

    // An annotation is hidden while the chart area has no size, such as in a hidden or collapsed container (chartjs-plugin-annotation
    // #986); the app's own display value or function applies otherwise. The chart redraws with its annotations once it has a size.
    const guardAnnotationDisplay = (annotation) => {
        const current = annotation.display;
        // The plugin also reads a raw display value when it fits scale ranges, so a hidden annotation stays false.
        if (current === false || current?.isLibraryDisplayGuard)
            return;

        const guard = function (context) {
            const area = context?.chart?.chartArea;
            if (!area || !(area.width > 0) || !(area.height > 0))
                return false;

            return typeof current === 'function' ? current.apply(this, arguments) : current ?? true;
        };
        guard.isLibraryDisplayGuard = true;

        annotation.display = guard;
    };

    // Wraps chartjs-plugin-zoom's onZoomComplete and onPanComplete so the .NET events (OnZoomComplete, OnPanComplete) are raised.
    // A registered consumer function (C# ChartFunction) still runs first (rule "consumer JS function references").
    const applyZoomEventHandlers = (zoomOptions) => {
        if (!isObject(zoomOptions))
            return;

        zoomOptions.zoom ??= {};
        zoomOptions.pan ??= {};
        wrapZoomCallback(zoomOptions.zoom, 'zoom');
        wrapZoomCallback(zoomOptions.pan, 'pan');
    };

    // Where each zoom callback lives in the chartjs-plugin-zoom options, and the .NET method and event flag it raises.
    const zoomEvents = {
        pan: { flag: 'hasPanComplete', key: 'onPanComplete', method: 'HandlePanCompleteAsync' },
        zoom: { flag: 'hasZoomComplete', key: 'onZoomComplete', method: 'HandleZoomCompleteAsync' },
    };

    const raiseZoomEvent = (chart, kind) => {
        const { flag, method } = zoomEvents[kind];
        const state = chart ? chartStates.get(chart) : undefined;
        if (state?.eventOptions[flag] && state.dotNetObjectReference)
            state.dotNetObjectReference.invokeMethodAsync(method, getZoomPayload(chart)).catch(() => { });
    };

    // The library's wrapper of onZoomComplete or onPanComplete; none when the chart has no zoom options.
    const getLibraryZoomCallback = (chart, kind) => {
        const callback = chart.config?.options?.plugins?.zoom?.[kind]?.[zoomEvents[kind].key];
        return callback?.isLibraryZoomHandler ? callback : null;
    };

    // chartjs-plugin-zoom calls onZoomComplete and onPanComplete after gestures and resetZoom, but not after its zoom, zoomScale
    // and pan methods. The library's operations call them, so a range readout updates the same way after a button as after a gesture.
    // The plugin's methods also work on a chart with no zoom options; there is no callback to call then, so the .NET event is raised directly.
    const notifyZoomComplete = (chart, kind) => {
        const callback = getLibraryZoomCallback(chart, kind);
        if (callback)
            callback({ chart });
        else
            raiseZoomEvent(chart, kind);
    };

    const wrapZoomCallback = (target, kind) => {
        const key = zoomEvents[kind].key;
        const current = target[key];
        const consumer = typeof current === 'function' && !current.isLibraryZoomHandler ? current : null;

        const handler = function (context) {
            const result = consumer?.apply(this, arguments);
            raiseZoomEvent(context?.chart, kind);
            return result;
        };
        handler.isLibraryZoomHandler = true;

        target[key] = handler;
    };

    // Options come from `options.plugins.tooltipLine` (C# `LineChartPlugins.TooltipLine`). Chart.js falls back to these
    // defaults for an inline plugin, so an unset option draws the original grey 2 px dashed line.
    const createTooltipLinePlugin = () => ({
        id: 'tooltipLine',
        defaults: { color: 'grey', dash: [5, 5], display: true, width: 2 },
        beforeDraw: (chart, args, options) => {
            if (!options.display || !chart.tooltip?._active?.length)
                return;

            const ctx = chart.ctx;
            const activePoint = chart.tooltip._active[0];

            ctx.save();
            ctx.setLineDash(Array.isArray(options.dash) ? options.dash : []);
            ctx.lineWidth = options.width;
            ctx.strokeStyle = options.color;

            // Two strokes, so the dash pattern restarts at the hovered point, as it always has.
            ctx.beginPath();
            ctx.moveTo(activePoint.element.x, chart.chartArea.top);
            ctx.lineTo(activePoint.element.x, activePoint.element.y);
            ctx.stroke();

            ctx.beginPath();
            ctx.moveTo(activePoint.element.x, activePoint.element.y);
            ctx.lineTo(activePoint.element.x, chart.chartArea.bottom);
            ctx.stroke();

            ctx.restore();
        },
    });

    // The axis min and max the app sent, read before Chart.js or chartjs-plugin-zoom writes into the options.
    const getAppScaleLimits = (options) => {
        const limits = {};
        Object.entries(options?.scales ?? {}).forEach(([id, scale]) => {
            if (isObject(scale))
                limits[id] = { min: scale.min ?? null, max: scale.max ?? null };
        });

        return limits;
    };

    const isSameScaleLimit = (a, b) => (a?.min ?? null) === (b?.min ?? null) && (a?.max ?? null) === (b?.max ?? null);

    // Rule "zoom and pan across updates": the zoomed or panned range of each axis is written into the new options, unless the app
    // changed that axis's min or max. chartjs-plugin-zoom then still sees the axis as zoomed, so resetZoom returns to the app's range.
    const keepZoomOnUpdate = (chart, options, previousLimits, nextLimits) => {
        if (!chart.isZoomedOrPanned?.())
            return;

        Object.entries(chart.getZoomedScaleBounds?.() ?? {}).forEach(([id, range]) => {
            if (!range || !Number.isFinite(range.min) || !Number.isFinite(range.max) || !isSameScaleLimit(previousLimits?.[id], nextLimits[id]))
                return;

            // An axis the app listed before and left out of this update is removed, not kept with its zoomed range.
            if (previousLimits && id in previousLimits && !(id in nextLimits))
                return;

            options.scales ??= {};
            options.scales[id] ??= {};
            options.scales[id].min = range.min;
            options.scales[id].max = range.max;
        });
    };

    const getDataCount = (chart, datasetIndex) =>
        chart.data.labels?.length || chart.data.datasets?.[datasetIndex]?.data?.length || 0;

    const getDatasetCount = (chart) => chart.data.datasets?.length ?? 0;

    const getDataItemCount = (chart) =>
        Math.max(chart.data.labels?.length ?? 0, ...(chart.data.datasets ?? []).map(dataset => dataset?.data?.length ?? 0));

    // A data item is matched across updates by its entry in `labels`. Missing or duplicate labels fall back
    // to the position. Runs in O(n).
    const getKeys = (values) => {
        const counts = new Map();

        for (const value of values)
            if (!isMissing(value))
                counts.set(String(value), (counts.get(String(value)) ?? 0) + 1);

        return values.map((value, i) => !isMissing(value) && counts.get(String(value)) === 1 ? `label:${String(value)}` : `#${i}`);
    };

    // Chart dataset identity across updates (foundation rules): the base is a non-empty `key`, else a non-empty
    // label, else none, followed by the occurrence of that base in array order. A unique label is `label:Sales#0`
    // wherever it sits, and duplicate or missing labels pair in order of occurrence. Runs in O(n).
    const getDatasetIdentityKeys = (datasets) => {
        const counts = new Map();

        return (datasets ?? []).map(dataset => {
            const base = !isMissing(dataset?.key) ? `key:${String(dataset.key)}`
                : !isMissing(dataset?.label) ? `label:${String(dataset.label)}`
                    : 'none';
            const occurrence = counts.get(base) ?? 0;
            counts.set(base, occurrence + 1);

            return `${base}#${occurrence}`;
        });
    };

    const getDatasetKeys = (chart) => getDatasetIdentityKeys(chart.data.datasets);

    const getDataKeys = (chart) => {
        const labels = chart.data.labels ?? [];
        return getKeys(Array.from({ length: getDataItemCount(chart) }, (_, i) => labels[i]));
    };

    const getDefaultLegendClickHandler = (chart) =>
        Chart.overrides?.[chart.config.type]?.plugins?.legend?.onClick ?? Chart.defaults.plugins.legend.onClick;

    const getItemPayload = (chart, element) => {
        const dataset = chart.data.datasets?.[element.datasetIndex];

        return {
            datasetIndex: element.datasetIndex,
            datasetLabel: dataset?.label ?? null,
            index: element.index,
            label: chart.data.labels?.[element.index] ?? null,
            value: dataset?.data?.[element.index] ?? null
        };
    };

    const getState = (chart) => {
        let state = chartStates.get(chart);
        if (!state) {
            state = {
                appScaleLimits: {},
                dataOverrides: new Map(),
                datasetOverrides: new Map(),
                dotNetObjectReference: null,
                eventOptions: {
                    hasAnnotationClick: false,
                    hasAnnotationEnter: false,
                    hasAnnotationLeave: false,
                    hasHover: false,
                    hasLegendClick: false,
                    hasPanComplete: false,
                    hasZoomComplete: false,
                    legendClickToggles: true,
                },
                isArcChart: false,
                isHoverHandlerAdded: false,
                lastHoverKey: '',
                pointOverrides: new Map(),
            };
            chartStates.set(chart, state);
        }

        return state;
    };

    // Visibility of every legend item: slices for arc charts, datasets otherwise.
    const getLegendVisibilities = (chart, isArcChart) => isArcChart
        ? Array.from({ length: getDataCount(chart, 0) }, (_, index) => chart.getDataVisibility(index))
        : (chart.data.datasets ?? []).map((_, datasetIndex) => chart.isDatasetVisible(datasetIndex));

    const handleLegendClick = function (e, legendItem, legend, consumerOnClick) {
        const chart = legend.chart;
        const state = getState(chart);

        if (consumerOnClick) {
            // The consumer decides what the click does; afterwards the library keeps whatever visibility it changed,
            // so it survives updates. Items it left alone are not recorded, so they stay under C# control.
            const before = getLegendVisibilities(chart, state.isArcChart);
            consumerOnClick.call(this, e, legendItem, legend);

            getLegendVisibilities(chart, state.isArcChart).forEach((visible, index) => {
                if (visible === before[index])
                    return;

                if (state.isArcChart)
                    recordDataVisibility(chart, index);
                else
                    recordDatasetVisibility(chart, index);
            });
        }
        else if (state.eventOptions.legendClickToggles !== false) {
            getDefaultLegendClickHandler(chart).call(this, e, legendItem, legend);

            if (state.isArcChart)
                recordDataVisibility(chart, legendItem.index);
            else
                recordDatasetVisibility(chart, legendItem.datasetIndex);
        }

        if (!state.eventOptions.hasLegendClick || !state.dotNetObjectReference)
            return;

        state.dotNetObjectReference.invokeMethodAsync('HandleLegendClickAsync', {
            datasetIndex: state.isArcChart ? null : legendItem.datasetIndex,
            index: state.isArcChart ? legendItem.index : null,
            text: legendItem.text ?? null,
            hidden: state.isArcChart ? !chart.getDataVisibility(legendItem.index) : !chart.isDatasetVisible(legendItem.datasetIndex)
        }).catch(() => { });
    };

    const isDirectUpdateMode = mode => mode === 'none' || mode === 'reset';

    const isInRange = (index, count) => Number.isInteger(index) && index >= 0 && index < count;

    const isMissing = value => value === undefined || value === null || value === '';

    const isObject = value => value !== null && typeof value === 'object';

    const isVersionBelow = (version, minimum) => {
        const actualParts = String(version).split('.').map(part => parseInt(part, 10) || 0);
        const minimumParts = minimum.split('.').map(part => parseInt(part, 10) || 0);

        for (let i = 0; i < minimumParts.length; i++) {
            const actual = actualParts[i] ?? 0;
            if (actual !== minimumParts[i])
                return actual < minimumParts[i];
        }

        return false;
    };

    // Reuses the current dataset object for each new dataset with the same identity key and the same `type`.
    // Chart.js matches metadata by object identity, so it keeps the controller and elements and animates from the
    // current values. Any other dataset goes in as the new object and grows in from its base.
    const matchDatasets = (chart, nextDatasets) => {
        const currentDatasets = chart.data.datasets ?? [];
        const currentKeys = getDatasetIdentityKeys(currentDatasets);
        const currentByKey = new Map(currentKeys.map((key, i) => [key, currentDatasets[i]]));

        return getDatasetIdentityKeys(nextDatasets).map((key, i) => {
            const next = nextDatasets[i];
            const current = currentByKey.get(key);

            if (!isObject(current) || !isObject(next) || current.type !== next.type)
                return next;

            replaceDatasetProperties(current, next);
            return current;
        });
    };

    const recordDataVisibility = (chart, index) =>
        getState(chart).dataOverrides.set(getDataKeys(chart)[index], !chart.getDataVisibility(index));

    const recordDatasetVisibility = (chart, datasetIndex) =>
        getState(chart).datasetOverrides.set(getDatasetKeys(chart)[datasetIndex], !chart.isDatasetVisible(datasetIndex));

    const recordPointVisibility = (chart, datasetIndex, index, hidden) => {
        const datasetKey = getDatasetKeys(chart)[datasetIndex];
        const dataKey = getDataKeys(chart)[index];
        getState(chart).pointOverrides.set(JSON.stringify([datasetKey, dataKey]), { datasetKey, dataKey, hidden });
    };

    // Runs after `chart.data` is replaced and before `chart.update`: unmatched dataset objects get new metadata,
    // so runtime dataset and slice visibility has to be set again (a matched dataset keeps its metadata, so setting
    // it again changes nothing). Overrides whose item is gone are dropped.
    const reapplyVisibilityBeforeUpdate = (chart, previousDataCount) => {
        const state = getState(chart);

        if (state.datasetOverrides.size > 0) {
            const datasetKeys = getDatasetKeys(chart);

            for (const [key, hidden] of [...state.datasetOverrides]) {
                const datasetIndex = datasetKeys.indexOf(key);
                if (datasetIndex < 0)
                    state.datasetOverrides.delete(key);
                else
                    chart.setDatasetVisibility(datasetIndex, !hidden);
            }
        }

        // With no recorded slice change there is no runtime slice flag to keep or clear.
        if (!state.isArcChart || state.dataOverrides.size === 0)
            return;

        const dataKeys = getDataKeys(chart);
        const hiddenIndexes = new Set();

        for (const [key, hidden] of [...state.dataOverrides]) {
            const index = dataKeys.indexOf(key);
            if (index < 0)
                state.dataOverrides.delete(key);
            else if (hidden)
                hiddenIndexes.add(index);
        }

        // Chart.js keeps slice visibility by position, so clear every stale flag too.
        for (let i = 0; i < Math.max(previousDataCount, dataKeys.length); i++) {
            const visible = !hiddenIndexes.has(i);
            if (chart.getDataVisibility(i) !== visible)
                chart.toggleDataVisibility(i);
        }
    };

    // Runs after `chart.update`, once the new bar and point elements exist.
    const reapplyPointVisibilityAfterUpdate = (chart) => {
        const state = getState(chart);
        if (state.isArcChart || state.pointOverrides.size === 0)
            return;

        const datasetKeys = getDatasetKeys(chart);
        const dataKeys = getDataKeys(chart);
        const hiddenByPosition = new Map();

        for (const [key, override] of [...state.pointOverrides]) {
            const datasetIndex = datasetKeys.indexOf(override.datasetKey);
            const index = dataKeys.indexOf(override.dataKey);
            const element = datasetIndex < 0 || index < 0 ? undefined : chart.getDatasetMeta(datasetIndex).data[index];

            if (!element)
                state.pointOverrides.delete(key);
            else
                hiddenByPosition.set(`${datasetIndex}:${index}`, override.hidden);
        }

        // A matched dataset keeps its bar and point elements, and their `hidden` flag stays with the position.
        // So every element is set, to its override or to visible, which also clears a flag whose item has moved or gone.
        let isChanged = false;

        for (let datasetIndex = 0; datasetIndex < datasetKeys.length; datasetIndex++) {
            const elements = chart.getDatasetMeta(datasetIndex).data;

            for (let index = 0; index < elements.length; index++) {
                const hidden = hiddenByPosition.get(`${datasetIndex}:${index}`) ?? false;

                if (elements[index] && !!elements[index].hidden !== hidden) {
                    elements[index].hidden = hidden;
                    isChanged = true;
                }
            }
        }

        if (isChanged)
            chart.render();
    };

    // Makes `target` hold exactly the own properties of `source`, so the result equals a fresh render of the new
    // dataset and a property removed in C# no longer applies (foundation rules: chart dataset identity across
    // updates). `__proto__` is skipped, so a payload property cannot change the object's prototype.
    const replaceDatasetProperties = (target, source) => {
        for (const name of Object.keys(target))
            if (!Object.prototype.hasOwnProperty.call(source, name))
                delete target[name];

        for (const name of Object.keys(source))
            if (name !== '__proto__')
                target[name] = source[name];
    };

    // ResizeAsync sends CSS declarations such as "width:300px"; a style property needs only the value ("300px").
    const toCssValue = (declaration) => {
        const text = String(declaration ?? '');
        const separator = text.indexOf(':');

        return (separator > -1 ? text.slice(separator + 1) : text).replace(/;\s*$/, '').trim();
    };

    // Rule "chart size follows its container": a resize that arrives while an animation runs is stored by Chart.js and
    // applied only by the next drawing, and the animation can end without one (for example a hidden tab shown at its
    // last frame), leaving the chart blank. Runs when each animation completes; with an unchanged size it does nothing.
    // `responsive` is read here, not at creation, because UpdateAsync can change it and Chart.js follows the new value.
    const completePendingResize = (chart) => {
        if (!chart.canvas || !chart.attached || !chart.options.responsive || chartStates.get(chart)?.isDestroying)
            return;

        chart.resize();
    };

    const waitForAnimation = async (chart) => {
        const animator = Chart.animator;
        if (!animator?.running)
            return;

        const deadline = performance.now() + maxAnimationWaitMs;
        while (animator.running(chart) && performance.now() < deadline)
            await new Promise(resolve => setTimeout(resolve, 16));
    };

    // Typed plugin options for an official plugin whose script is missing draw nothing, so say so once per page (rule PLUGIN-001).
    const warnIfTypedPluginIsMissing = (options, chartPlugins) => {
        for (const [id, script] of Object.entries(typedPluginScripts)) {
            if (options?.plugins?.[id] == null || warnedMissingPlugins.has(id))
                continue;

            if (Chart.registry?.plugins?.get?.(id) || (chartPlugins ?? []).some(plugin => plugin?.id === id))
                continue;

            warnedMissingPlugins.add(id);
            console.warn(`BlazorExpress.ChartJS: the chart sets "${id}" plugin options, but ${script} is not loaded. `
                + `Add its script tag after Chart.js. The chart is drawn without it.`);
        }
    };

    const warnIfChartJsIsOutdated = () => {
        if (isChartJsVersionChecked)
            return;

        isChartJsVersionChecked = true;

        if (typeof Chart !== 'undefined' && isVersionBelow(Chart.version, minimumChartJsVersion))
            console.warn(`BlazorExpress.ChartJS: Chart.js ${Chart.version} is loaded; ${minimumChartJsVersion} or later is required.`);
    };

    const updateVisibility = (elementId, datasetIndex, dataIndex, visible) => {
        const chart = core.get(elementId);
        if (!chart || !isInRange(datasetIndex, getDatasetCount(chart)))
            return;

        if (dataIndex === undefined || dataIndex === null) {
            if (visible)
                chart.show(datasetIndex);
            else
                chart.hide(datasetIndex);

            recordDatasetVisibility(chart, datasetIndex);
            return;
        }

        const isArcChart = getState(chart).isArcChart;

        // A bar or point exists only for the dataset's own values, which can be fewer than the labels.
        const dataCount = isArcChart ? getDataCount(chart, datasetIndex) : chart.data.datasets[datasetIndex]?.data?.length ?? 0;
        if (!isInRange(dataIndex, dataCount))
            return;

        if (isArcChart) {
            if (chart.getDataVisibility(dataIndex) !== visible) {
                chart.toggleDataVisibility(dataIndex);
                chart.update();
            }

            recordDataVisibility(chart, dataIndex);
            return;
        }

        if (visible)
            chart.show(datasetIndex, dataIndex);
        else
            chart.hide(datasetIndex, dataIndex);

        recordPointVisibility(chart, datasetIndex, dataIndex, !visible);
    };

    // Chart.js resolves options.events to an array; a library event fires only for an event the chart listens to.
    const isChartEvent = (chart, eventName) => {
        const events = chart.options?.events;
        return !Array.isArray(events) || events.includes(eventName);
    };

    // ---------------------------------------------------------------------------------------------------------------
    // Built-in Chart.js date adapter for time and timeseries axes (rule "built-in date adapter and .NET date formats").
    // Dates arrive as the ISO 8601 strings C# `ChartTimeValue` writes (rule "date values and time zones"): without an
    // offset they are wall-clock values in the browser's zone, with `Z` or an offset they are instants. Formats are .NET
    // date format strings; names come from `Intl` for the chart's locale. Nothing here evaluates or injects markup.
    // ---------------------------------------------------------------------------------------------------------------

    const dateUnitMs = { millisecond: 1, second: 1000, minute: 60000, hour: 3600000 };

    const defaultDateFormats = {
        datetime: 'G',
        millisecond: 'HH:mm:ss.fff',
        second: 'T',
        minute: 't',
        hour: 't',
        day: 'd MMM',
        week: 'd MMM',
        month: 'MMM yyyy',
        quarter: 'MMM yyyy',
        year: 'yyyy',
    };

    const isoDatePattern = /^(\d{4})-(\d{2})-(\d{2})(?:T(\d{2}):(\d{2})(?::(\d{2})(?:\.(\d{1,3}))?)?)?(Z|[+-]\d{2}:\d{2})?$/;

    const dateFormatters = new Map();
    const warnedLocales = new Set();

    const getDateFormatter = (locale, options) => {
        const key = `${locale ?? ''}|${JSON.stringify(options)}`;
        let formatter = dateFormatters.get(key);

        if (!formatter) {
            try {
                formatter = new Intl.DateTimeFormat(locale, options);
            } catch {
                if (!warnedLocales.has(locale)) {
                    warnedLocales.add(locale);
                    console.warn(`BlazorExpress.ChartJS: the locale '${locale}' is not valid; the browser's locale is used for dates.`);
                }
                formatter = new Intl.DateTimeFormat(undefined, options);
            }
            dateFormatters.set(key, formatter);
        }

        return formatter;
    };

    const getDatePart = (time, locale, options, type) =>
        getDateFormatter(locale, options).formatToParts(time).find(part => part.type === type)?.value ?? '';

    const padNumber = (value, length) => String(Math.abs(value)).padStart(length, '0');

    const daysInMonth = (year, month) => new Date(year, month + 1, 0).getDate();

    const parseDateValue = (value) => {
        if (value === null || value === undefined)
            return null;

        if (typeof value === 'number')
            return Number.isFinite(value) ? value : null;

        if (value instanceof Date) {
            const time = value.getTime();
            return Number.isNaN(time) ? null : time;
        }

        if (typeof value !== 'string')
            return null;

        const match = isoDatePattern.exec(value.trim());
        if (!match)
            return null;

        const [, y, mo, d, h = '0', mi = '0', s = '0', ms = '0', zone] = match;
        const year = +y, month = +mo - 1, day = +d;

        if (month > 11 || day < 1 || day > daysInMonth(year, month) || +h > 23 || +mi > 59 || +s > 59)
            return null;

        const milliseconds = +ms.padEnd(3, '0');

        if (!zone) {
            // Built from local parts, never Date.parse, which reads a date-only string as UTC.
            const date = new Date(2000, 0, 1);
            date.setFullYear(year, month, day);
            date.setHours(+h, +mi, +s, milliseconds);
            return date.getTime();
        }

        let time = Date.UTC(2000, 0, 1);
        const date = new Date(time);
        date.setUTCFullYear(year, month, day);
        date.setUTCHours(+h, +mi, +s, milliseconds);
        time = date.getTime();

        if (zone !== 'Z') {
            const sign = zone[0] === '-' ? -1 : 1;
            const [offsetHours, offsetMinutes] = zone.slice(1).split(':').map(Number);
            time -= sign * (offsetHours * 60 + offsetMinutes) * 60000;
        }

        return time;
    };

    const addMonths = (time, amount) => {
        const date = new Date(time);
        const day = date.getDate();
        date.setDate(1);
        date.setMonth(date.getMonth() + amount);
        date.setDate(Math.min(day, daysInMonth(date.getFullYear(), date.getMonth())));
        return date.getTime();
    };

    const addDateUnits = (time, amount, unit) => {
        if (unit in dateUnitMs)
            return time + amount * dateUnitMs[unit];

        // Calendar units keep the wall-clock time, so a 23- or 25-hour DST day still counts as one day.
        const date = new Date(time);
        switch (unit) {
            case 'day':
                date.setDate(date.getDate() + amount);
                return date.getTime();
            case 'week':
            case 'isoWeek':
                date.setDate(date.getDate() + amount * 7);
                return date.getTime();
            case 'month':
                return addMonths(time, amount);
            case 'quarter':
                return addMonths(time, amount * 3);
            case 'year':
                return addMonths(time, amount * 12);
            default:
                return time;
        }
    };

    const timeOfDay = (date) => ((date.getHours() * 60 + date.getMinutes()) * 60 + date.getSeconds()) * 1000 + date.getMilliseconds();

    // Whole units between two times, truncated toward zero.
    const diffDateUnits = (max, min, unit) => {
        if (unit in dateUnitMs)
            return Math.trunc((max - min) / dateUnitMs[unit]);

        const a = new Date(max), b = new Date(min);
        const sign = max >= min ? 1 : -1;

        if (unit === 'day' || unit === 'week' || unit === 'isoWeek') {
            let days = Math.round((Date.UTC(a.getFullYear(), a.getMonth(), a.getDate()) - Date.UTC(b.getFullYear(), b.getMonth(), b.getDate())) / 86400000);
            if (sign > 0 && days > 0 && timeOfDay(a) < timeOfDay(b))
                days--;
            else if (sign < 0 && days < 0 && timeOfDay(a) > timeOfDay(b))
                days++;
            return unit === 'day' ? days : Math.trunc(days / 7);
        }

        let months = (a.getFullYear() - b.getFullYear()) * 12 + a.getMonth() - b.getMonth();
        const aRest = a.getDate() * 86400000 + timeOfDay(a), bRest = b.getDate() * 86400000 + timeOfDay(b);
        if (sign > 0 && months > 0 && aRest < bRest)
            months--;
        else if (sign < 0 && months < 0 && aRest > bRest)
            months++;

        switch (unit) {
            case 'month':
                return months;
            case 'quarter':
                return Math.trunc(months / 3);
            case 'year':
                return Math.trunc(months / 12);
            default:
                return 0;
        }
    };

    const startOfDateUnit = (time, unit, weekday) => {
        const date = new Date(time);

        switch (unit) {
            case 'millisecond':
                return time;
            case 'second':
                date.setMilliseconds(0);
                return date.getTime();
            case 'minute':
                date.setSeconds(0, 0);
                return date.getTime();
            case 'hour':
                date.setMinutes(0, 0, 0);
                return date.getTime();
            case 'day':
                date.setHours(0, 0, 0, 0);
                return date.getTime();
            case 'week':
            case 'isoWeek': {
                // Chart.js passes isoWeekday: true means Monday, a number is the first day (0 is Sunday).
                const firstDay = unit === 'week' ? 0 : (weekday === true ? 1 : (Number(weekday) || 0) % 7);
                date.setHours(0, 0, 0, 0);
                date.setDate(date.getDate() - ((date.getDay() - firstDay + 7) % 7));
                return date.getTime();
            }
            case 'month':
                date.setHours(0, 0, 0, 0);
                date.setDate(1);
                return date.getTime();
            case 'quarter':
                date.setHours(0, 0, 0, 0);
                date.setMonth(date.getMonth() - (date.getMonth() % 3), 1);
                return date.getTime();
            case 'year':
                date.setHours(0, 0, 0, 0);
                date.setMonth(0, 1);
                return date.getTime();
            default:
                return time;
        }
    };

    const endOfDateUnit = (time, unit) => {
        const calendarUnit = unit === 'isoWeek' ? 'week' : unit;
        return addDateUnits(startOfDateUnit(time, unit, 1), 1, calendarUnit) - 1;
    };

    // .NET standard date formats, mapped to the locale's own Intl patterns.
    const standardDateFormats = {
        d: { year: 'numeric', month: 'numeric', day: 'numeric' },
        D: { weekday: 'long', year: 'numeric', month: 'long', day: 'numeric' },
        f: { weekday: 'long', year: 'numeric', month: 'long', day: 'numeric', hour: 'numeric', minute: '2-digit' },
        F: { weekday: 'long', year: 'numeric', month: 'long', day: 'numeric', hour: 'numeric', minute: '2-digit', second: '2-digit' },
        g: { year: 'numeric', month: 'numeric', day: 'numeric', hour: 'numeric', minute: '2-digit' },
        G: { year: 'numeric', month: 'numeric', day: 'numeric', hour: 'numeric', minute: '2-digit', second: '2-digit' },
        M: { month: 'long', day: 'numeric' },
        m: { month: 'long', day: 'numeric' },
        t: { hour: 'numeric', minute: '2-digit' },
        T: { hour: 'numeric', minute: '2-digit', second: '2-digit' },
        Y: { year: 'numeric', month: 'long' },
        y: { year: 'numeric', month: 'long' },
    };

    const sortableDateFormat = "yyyy'-'MM'-'dd'T'HH':'mm':'ss";

    const customDateSpecifiers = 'dfFghHKmMstyz';

    const formatOffset = (time, length) => {
        const offset = -new Date(time).getTimezoneOffset();
        const sign = offset < 0 ? '-' : '+';
        const hours = Math.trunc(Math.abs(offset) / 60), minutes = Math.abs(offset) % 60;
        if (length === 1)
            return `${sign}${hours}`;
        if (length === 2)
            return `${sign}${padNumber(hours, 2)}`;
        return `${sign}${padNumber(hours, 2)}:${padNumber(minutes, 2)}`;
    };

    const formatDateToken = (time, date, letter, length, locale) => {
        switch (letter) {
            case 'd':
                if (length === 1) return String(date.getDate());
                if (length === 2) return padNumber(date.getDate(), 2);
                return getDatePart(time, locale, { weekday: length === 3 ? 'short' : 'long' }, 'weekday');
            case 'f':
            case 'F': {
                const digits = (padNumber(date.getMilliseconds(), 3) + '0000').slice(0, Math.min(length, 7));
                return letter === 'f' ? digits : digits.replace(/0+$/, '');
            }
            case 'g':
                return getDatePart(time, locale, { era: 'short' }, 'era');
            case 'h':
                return length === 1 ? String(date.getHours() % 12 || 12) : padNumber(date.getHours() % 12 || 12, 2);
            case 'H':
                return length === 1 ? String(date.getHours()) : padNumber(date.getHours(), 2);
            case 'K':
                return formatOffset(time, 3);
            case 'm':
                return length === 1 ? String(date.getMinutes()) : padNumber(date.getMinutes(), 2);
            case 'M':
                if (length === 1) return String(date.getMonth() + 1);
                if (length === 2) return padNumber(date.getMonth() + 1, 2);
                return getDatePart(time, locale, { month: length === 3 ? 'short' : 'long' }, 'month');
            case 's':
                return length === 1 ? String(date.getSeconds()) : padNumber(date.getSeconds(), 2);
            case 't': {
                const designator = getDatePart(time, locale, { hour: 'numeric', hour12: true }, 'dayPeriod');
                return length === 1 ? designator.slice(0, 1) : designator;
            }
            case 'y': {
                const year = date.getFullYear();
                if (length === 1) return String(year % 100);
                if (length === 2) return padNumber(year % 100, 2);
                return (year < 0 ? '-' : '') + padNumber(year, length);
            }
            case 'z':
                return formatOffset(time, Math.min(length, 3));
            default:
                return letter.repeat(length);
        }
    };

    // Formats `time` with a .NET date format string: a single letter is a standard format, anything else a custom one.
    const formatDateValue = (time, format, locale) => {
        if (typeof format !== 'string' || format.trim() === '')
            format = defaultDateFormats.datetime;

        if (format.length === 1) {
            if (format === 's')
                format = sortableDateFormat;
            else if (standardDateFormats[format])
                return getDateFormatter(locale, standardDateFormats[format]).format(time);
        }

        const date = new Date(time);
        let result = '';

        for (let i = 0; i < format.length;) {
            const char = format[i];

            if (char === "'" || char === '"') {
                const end = format.indexOf(char, i + 1);
                result += end < 0 ? format.slice(i + 1) : format.slice(i + 1, end);
                i = end < 0 ? format.length : end + 1;
            } else if (char === '\\') {
                result += format[i + 1] ?? '';
                i += 2;
            } else if (char === '%') {
                i++;
            } else if (customDateSpecifiers.includes(char)) {
                let length = 1;
                while (format[i + length] === char)
                    length++;

                const token = formatDateToken(time, date, char, length, locale);
                // As in .NET, an all-zero F fraction is dropped together with the separator in front of it.
                result = token === '' && char === 'F' && result.endsWith('.') ? result.slice(0, -1) : result + token;
                i += length;
            } else {
                result += char;
                i++;
            }
        }

        return result;
    };

    const dateAdapter = {
        formats: () => ({ ...defaultDateFormats }),
        parse(value) {
            return parseDateValue(value);
        },
        format(time, format) {
            return formatDateValue(time, format, this.options?.locale);
        },
        add: (time, amount, unit) => addDateUnits(time, amount, unit),
        diff: (max, min, unit) => diffDateUnits(max, min, unit),
        startOf: (time, unit, weekday) => startOfDateUnit(time, unit, weekday),
        endOf: (time, unit) => endOfDateUnit(time, unit),
    };

    // Chart.js has one date adapter per page. Registered on load and before each chart is created, so it is the one in use.
    const registerDateAdapter = () => {
        if (typeof Chart !== 'undefined' && Chart._adapters?._date)
            Chart._adapters._date.override(dateAdapter);
    };

    const isTimeScale = scale => scale && (scale.type === 'time' || scale.type === 'timeseries');

    // The browser's wall-clock date and time of `time` (ms), without an offset, so .NET reads the date the chart shows.
    const toWallClockString = (time) => {
        const date = new Date(time);
        return `${padNumber(date.getFullYear(), 4)}-${padNumber(date.getMonth() + 1, 2)}-${padNumber(date.getDate(), 2)}`
            + `T${padNumber(date.getHours(), 2)}:${padNumber(date.getMinutes(), 2)}:${padNumber(date.getSeconds(), 2)}.${padNumber(date.getMilliseconds(), 3)}`;
    };

    const getScaleLabel = (scale, value) => {
        if (!Number.isFinite(value))
            return null;

        try {
            const label = scale.getLabelForValue(value);
            return label === undefined || label === null ? null : String(label);
        }
        catch {
            return null;
        }
    };

    // The visible range of every scale, sent with the .NET zoom and pan events (C# ChartZoomEventArgs).
    const getZoomPayload = (chart) => {
        const scales = {};
        Object.values(chart.scales ?? {}).forEach(scale => {
            const min = Number.isFinite(scale.min) ? scale.min : null;
            const max = Number.isFinite(scale.max) ? scale.max : null;
            const isTime = isTimeScale(scale);

            scales[scale.id] = {
                min,
                max,
                minLabel: getScaleLabel(scale, min),
                maxLabel: getScaleLabel(scale, max),
                minTime: isTime && min !== null ? toWallClockString(min) : null,
                maxTime: isTime && max !== null ? toWallClockString(max) : null,
            };
        });

        const zoomLevel = chart.getZoomLevel?.();
        return { scales, zoomLevel: Number.isFinite(zoomLevel) ? zoomLevel : 1 };
    };

    // Passes the chart locale to the adapter of each time scale, and drops empty formats so the unit default applies.
    const applyTimeScaleOptions = (options) => {
        if (!options?.scales)
            return;

        Object.values(options.scales).filter(isTimeScale).forEach(scale => {
            scale.adapters ??= {};
            scale.adapters.date = { ...(scale.adapters.date ?? {}), locale: options.locale };

            const time = scale.time;
            if (!time)
                return;

            if (typeof time.tooltipFormat === 'string' && time.tooltipFormat.trim() === '')
                delete time.tooltipFormat;

            if (time.displayFormats)
                Object.keys(time.displayFormats)
                    .filter(unit => typeof time.displayFormats[unit] !== 'string' || time.displayFormats[unit].trim() === '')
                    .forEach(unit => delete time.displayFormats[unit]);
        });
    };

    // chartjs-plugin-zoom reads limit values as numbers (only "original" is parsed), so a date limit sent by C#
    // (ChartZoomLimitValue) becomes milliseconds here, by the same wall-clock and instant rule as the axes.
    const applyZoomLimitDates = (options) => {
        const limits = options?.plugins?.zoom?.limits;
        if (!isObject(limits))
            return;

        Object.values(limits).filter(isObject).forEach(limit => {
            ['min', 'max'].forEach(key => {
                const value = limit[key];
                if (typeof value !== 'string' || value === 'original')
                    return;

                const time = parseDateValue(value);
                if (time === null)
                    console.error(`BlazorExpress.ChartJS: the zoom limit "${value}" is not a date; use a number, a date or "original".`);
                else
                    limit[key] = time;
            });
        });
    };

    // Shared implementation for every chart type. A per-type module passes hooks for the behavior that differs.
    const core = {
        addClickHandler: (chart, dotNetObjectReference) => {
            if (!chart || !chart.canvas || !dotNetObjectReference || chart.blazorExpressClickHandler) return;

            chart.blazorExpressClickHandler = true;
            chart.canvas.addEventListener('click', (event) => {
                if (!isChartEvent(chart, 'click')) return;

                // The click that ends a drag zoom or a pan is not a click on a data item (work item 26120801 AC-06). chartjs-plugin-zoom
                // keeps isZoomingOrPanning() true until its own click filter runs, which Chart.js does on the next animation frame.
                if (chart.isZoomingOrPanning?.()) return;

                const activeElements = chart.getElementsAtEventForMode(event, 'nearest', { intersect: true }, true);
                if (!activeElements || activeElements.length === 0) return;

                dotNetObjectReference.invokeMethodAsync('HandleClickAsync', getItemPayload(chart, activeElements[0])).catch(() => { });
            });
        },
        // Calls .NET only when the hovered element changes, and once when the pointer leaves all elements.
        addHoverHandler: (chart) => {
            if (!chart || !chart.canvas) return;

            const state = getState(chart);
            if (state.isHoverHandlerAdded) return;

            state.isHoverHandlerAdded = true;

            const isListening = () => state.eventOptions.hasHover && !!state.dotNetObjectReference;

            const notify = (element) => {
                const key = element ? `${element.datasetIndex}:${element.index}` : '';
                if (key === state.lastHoverKey) return;

                state.lastHoverKey = key;

                const payload = element
                    ? getItemPayload(chart, element)
                    : { datasetIndex: null, datasetLabel: null, index: null, label: null, value: null };

                state.dotNetObjectReference.invokeMethodAsync('HandleHoverAsync', payload).catch(() => { });
            };

            // No hit-test unless an OnHover callback is bound.
            chart.canvas.addEventListener('mousemove', (event) => {
                if (!isListening() || !isChartEvent(chart, 'mousemove')) return;

                const activeElements = chart.getElementsAtEventForMode(event, 'nearest', { intersect: true }, true);
                notify(activeElements?.[0]);
            });
            chart.canvas.addEventListener('mouseout', () => {
                if (isListening() && isChartEvent(chart, 'mouseout')) notify(undefined);
            });
        },
        addDatasetData: (elementId, dataLabel, data) => {
            let chart = core.get(elementId);
            if (chart) {
                const chartData = chart.data;
                const chartDatasetData = data;

                if (!chartData.labels.includes(dataLabel))
                    chartData.labels.push(dataLabel);

                const chartDatasets = chartData.datasets;

                if (chartDatasets.length > 0) {
                    let datasetIndex = chartDatasets.findIndex(dataset => dataset.label === chartDatasetData.datasetLabel);
                    if (datasetIndex > -1) {
                        const dataset = chartDatasets[datasetIndex];
                        dataset.data.push(chartDatasetData.data);
                        // A slice colour (doughnut, pie, polar area) is appended when the dataset keeps one colour per slice.
                        if (chartDatasetData.backgroundColor && Array.isArray(dataset.backgroundColor))
                            dataset.backgroundColor.push(chartDatasetData.backgroundColor);
                        chart.update();
                    }
                }
            }
        },
        // Appends a time point ({ x, y } or { x, y, r }) to the dataset with that label; no label is added.
        addDatasetPoint: (elementId, datasetLabel, point) => {
            const chart = core.get(elementId);
            const dataset = chart?.data.datasets?.find(d => d.label === datasetLabel);
            if (!dataset || !point)
                return;

            (dataset.data ??= []).push(point);
            chart.update();
        },
        addDatasetsData: (elementId, dataLabel, data, hooks = {}) => {
            let chart = core.get(elementId);
            if (chart && data) {
                const chartData = chart.data;

                if (!chartData.labels.includes(dataLabel)) {
                    chartData.labels.push(dataLabel);

                    if (chartData.datasets.length > 0 && chartData.datasets.length === data.length) {
                        data.forEach(chartDatasetData => {
                            let datasetIndex = chartData.datasets.findIndex(dataset => dataset.label === chartDatasetData.datasetLabel);
                            chartData.datasets[datasetIndex].data.push(chartDatasetData.data);
                            hooks.afterAddDatasetData?.(chartData.datasets[datasetIndex], chartDatasetData);
                        });
                        chart.update();
                    }
                }
            }
        },
        addDataset: (elementId, newDataset) => {
            let chart = core.get(elementId);
            if (chart) {
                resolveDatasetFunctions(newDataset, `data.datasets[${chart.data.datasets.length}]`);
                chart.data.datasets.push(newDataset);
                chart.update();
            }
        },
        clear: (elementId) => core.get(elementId)?.clear(),
        create: (elementId, type, data, options, plugins, hooks = {}) => {
            let chartEl = document.getElementById(elementId);
            let _plugins = [];
            const appScaleLimits = getAppScaleLimits(options);

            resolveChartFunctions(data, options);

            if (plugins && plugins.length > 0) {
                // register `ChartDataLabels` plugin
                if (plugins.includes('ChartDataLabels')) {
                    _plugins.push(ChartDataLabels);

                    if (hooks.applyDataLabelsBackgroundColorOnCreate)
                        applyDataLabelsBackgroundColor(options);
                }

                _plugins.push(...resolveChartPlugins(plugins));
            }

            warnIfTypedPluginIsMissing(options, _plugins);
            applyEventHandlers(options);
            applyTimeScaleOptions(options);
            applyZoomLimitDates(options);
            registerDateAdapter();

            // https://www.chartjs.org/docs/latest/configuration/#configuration-object-structure
            const config = {
                type: type,
                data: data,
                options: options,
                plugins: _plugins
            };

            hooks.beforeCreate?.(config);

            const chart = new Chart(
                chartEl,
                config
            );

            getState(chart).appScaleLimits = appScaleLimits;

            if (typeof Chart.animator?.listen === 'function')
                Chart.animator.listen(chart, 'complete', () => completePendingResize(chart));
        },
        destroy: (elementId) => {
            let chart = core.get(elementId);
            if (chart) {
                // destroy() stops the animation, which notifies 'complete'; a chart being destroyed is not resized.
                getState(chart).isDestroying = true;
                chart.destroy();
            }
        },
        downloadImage: async (elementId, fileName, type, quality) => {
            const chart = core.get(elementId);
            if (!chart) return;

            await waitForAnimation(chart);
            if (!chart.canvas) return; // destroyed while waiting

            const link = document.createElement('a');
            link.href = chart.toBase64Image(type ?? 'image/png', quality ?? undefined);
            link.download = fileName;
            link.click();
        },
        // Walks every instance rather than using Chart.getChart(elementId): Blazor removes the canvas from the DOM
        // before disposing the component, so a lookup through document.getElementById would miss it.
        get: (elementId) => {
            let chart;
            Chart.helpers.each(Chart.instances, function (instance) {
                if (instance.canvas.id === elementId) {
                    chart = instance;
                }
            });

            return chart;
        },
        getDataVisibility: (elementId, index) => {
            const chart = core.get(elementId);
            return !!chart && isInRange(index, getDataCount(chart, 0)) && chart.getDataVisibility(index);
        },
        getVisibleDatasetCount: (elementId) => core.get(elementId)?.getVisibleDatasetCount() ?? 0,
        // chartjs-plugin-zoom adds these chart methods when it is registered; without it (or a chart) the zoom
        // operations do nothing and the queries return the plugin's own values for an unzoomed chart.
        getZoomLevel: (elementId) => {
            const level = core.get(elementId)?.getZoomLevel?.();
            return Number.isFinite(level) ? level : 1;
        },
        hide: (elementId, datasetIndex, dataIndex) => updateVisibility(elementId, datasetIndex, dataIndex, false),
        initialize: (elementId, type, data, options, plugins, dotNetObjectReference, eventOptions, hooks = {}) => {
            warnIfChartJsIsOutdated();

            let chart = core.get(elementId);
            if (!chart) {
                core.create(elementId, type, data, options, plugins, hooks);
                chart = core.get(elementId);
            }

            if (!chart) return;

            const state = getState(chart);
            state.dotNetObjectReference = dotNetObjectReference ?? null;
            state.isArcChart = !!hooks.isArcChart;
            if (eventOptions)
                state.eventOptions = { ...state.eventOptions, ...eventOptions };

            core.addClickHandler(chart, dotNetObjectReference);
            core.addHoverHandler(chart);
        },
        isDatasetVisible: (elementId, datasetIndex) => {
            const chart = core.get(elementId);
            return !!chart && isInRange(datasetIndex, getDatasetCount(chart)) && chart.isDatasetVisible(datasetIndex);
        },
        isZoomedOrPanned: (elementId) => core.get(elementId)?.isZoomedOrPanned?.() === true,
        pan: (elementId, x, y) => {
            const chart = core.get(elementId);
            if (!chart?.pan)
                return;

            chart.pan({ x: x ?? 0, y: y ?? 0 }, undefined, 'default');
            notifyZoomComplete(chart, 'pan');
        },
        render: (elementId) => core.get(elementId)?.render(),
        reset: (elementId) => core.get(elementId)?.reset(),
        resetZoom: (elementId) => {
            const chart = core.get(elementId);
            if (!chart?.resetZoom)
                return;

            chart.resetZoom('default');

            // The plugin calls the library's onZoomComplete wrapper itself after resetZoom; a chart with no zoom options has none.
            if (!getLibraryZoomCallback(chart, 'zoom'))
                raiseZoomEvent(chart, 'zoom');
        },
        resize: (elementId, width, height) => {
            let chart = core.get(elementId);
            if (chart) {
                chart.canvas.parentNode.style.height = toCssValue(height);
                chart.canvas.parentNode.style.width = toCssValue(width);
                chart.resize();
            }
        },
        // Highlights the given elements and shows their tooltip. An empty list clears both;
        // out-of-range elements are ignored, and a list with none in range changes nothing.
        setActiveElements: (elementId, elements) => {
            const chart = core.get(elementId);
            if (!chart || !Array.isArray(elements)) return;

            const activeElements = elements
                .filter(element => isInRange(element?.datasetIndex, getDatasetCount(chart))
                    && isInRange(element?.index, chart.data.datasets[element.datasetIndex]?.data?.length ?? 0))
                .map(element => ({ datasetIndex: element.datasetIndex, index: element.index }));

            if (elements.length > 0 && activeElements.length === 0) return;

            const area = chart.chartArea;
            chart.setActiveElements(activeElements);
            chart.tooltip?.setActiveElements(activeElements, { x: (area.left + area.right) / 2, y: (area.top + area.bottom) / 2 });
            chart.update();
        },
        setDatasetVisibility: (elementId, datasetIndex, visible) => {
            const chart = core.get(elementId);
            if (!chart || !isInRange(datasetIndex, getDatasetCount(chart))) return;

            chart.setDatasetVisibility(datasetIndex, visible);
            recordDatasetVisibility(chart, datasetIndex);
            chart.update();
        },
        setEventOptions: (elementId, eventOptions) => {
            const chart = core.get(elementId);
            if (!chart || !eventOptions) return;

            const state = getState(chart);
            state.eventOptions = { ...state.eventOptions, ...eventOptions };
        },
        show: (elementId, datasetIndex, dataIndex) => updateVisibility(elementId, datasetIndex, dataIndex, true),
        stop: (elementId) => core.get(elementId)?.stop(),
        // Returns the data URL as UTF-8 bytes so .NET can read it as a stream, which on Blazor Server is not
        // limited by the SignalR message size. An empty array means there is no chart.
        toBase64Image: async (elementId, type, quality) => {
            const chart = core.get(elementId);
            if (!chart) return new Uint8Array(0);

            await waitForAnimation(chart);
            if (!chart.canvas) return new Uint8Array(0); // destroyed while waiting

            return new TextEncoder().encode(chart.toBase64Image(type ?? 'image/png', quality ?? undefined));
        },
        toggleDataVisibility: (elementId, index) => {
            const chart = core.get(elementId);
            if (!chart || !isInRange(index, getDataCount(chart, 0))) return;

            chart.toggleDataVisibility(index);
            chart.update();

            if (getState(chart).isArcChart)
                recordDataVisibility(chart, index);
        },
        update: (elementId, type, data, options, mode) => {
            let chart = core.get(elementId);
            if (chart) {
                const state = getState(chart);
                const appScaleLimits = getAppScaleLimits(options);

                // Before dataset matching, so matched datasets take the resolved functions from the new payload.
                resolveChartFunctions(data, options);

                if (chart.config.plugins && chart.config.plugins.findIndex(x => x.id == 'datalabels') > -1) {
                    // set datalabel background color
                    applyDataLabelsBackgroundColor(options);
                }

                warnIfTypedPluginIsMissing(options, chart.config.plugins);
                applyEventHandlers(options);
                applyTimeScaleOptions(options);
                applyZoomLimitDates(options);

                const previousDataCount = getDataItemCount(chart);

                // Matched datasets keep their object, so Chart.js animates them from their current values.
                // The direct modes ('none', 'reset') have no animation to keep, and Chart.js applies a reused
                // controller's cached shared element options in them without refreshing it, so they get the new objects.
                if (data && !isDirectUpdateMode(mode))
                    data.datasets = matchDatasets(chart, data.datasets ?? []);

                keepZoomOnUpdate(chart, options, state.appScaleLimits, appScaleLimits);
                state.appScaleLimits = appScaleLimits;

                chart.data = data;
                state.lastHoverKey = '';
                chart.options = options;

                reapplyVisibilityBeforeUpdate(chart, previousDataCount);

                if (mode)
                    chart.update(mode);
                else
                    chart.update();

                reapplyPointVisibilityAfterUpdate(chart);
            }
            else {
                console.warn(`The chart is not initialized. Initialize it and then call update.`);
            }
        },
        zoom: (elementId, factor) => {
            const chart = core.get(elementId);
            if (!chart?.zoom)
                return;

            // The plugin's amount takes (amount - 1) of the range away, so 2 would shrink the range to a point. The C# factor
            // multiplies the zoom level instead: 2 shows half the range, 0.5 twice the range, and f then 1 / f returns to the start.
            chart.zoom(2 - 1 / factor, 'default');
            notifyZoomComplete(chart, 'zoom');
        },
        // The plugin parses min and max with the scale, so a category label or a date string (wall-clock or instant,
        // read by the library's date adapter) works as well as a number. An unknown scale id does nothing.
        zoomScale: (elementId, scaleId, min, max) => {
            const chart = core.get(elementId);
            if (!chart?.zoomScale || !chart.scales?.[scaleId])
                return;

            chart.zoomScale(scaleId, { min, max }, 'default');
            notifyZoomComplete(chart, 'zoom');
        },
    };

    const createChartTypeModule = (hooks = {}) => ({
        ...core,
        addDatasetsData: (elementId, dataLabel, data) => core.addDatasetsData(elementId, dataLabel, data, hooks),
        create: (elementId, type, data, options, plugins) => core.create(elementId, type, data, options, plugins, hooks),
        initialize: (elementId, type, data, options, plugins, dotNetObjectReference, eventOptions) => core.initialize(elementId, type, data, options, plugins, dotNetObjectReference, eventOptions, hooks),
    });

    const arcChartHooks = {
        // A function colour (ChartFunction) colours every slice, so there is no per-slice list to extend.
        afterAddDatasetData: (dataset, chartDatasetData) => {
            if (Array.isArray(dataset.backgroundColor))
                dataset.backgroundColor.push(chartDatasetData.backgroundColor);
        },
        applyDataLabelsBackgroundColorOnCreate: true,
        isArcChart: true,
    };

    Object.assign(window.blazorexpress.chartjs, core);

    registerDateAdapter();

    // Public: the app registers each function it references from C# (`new ChartFunction("<name>")`).
    window.blazorexpress.chartjs.registerFunction = registerFunction;

    // Public: the app registers each Chart.js plugin it loaded under a name, then lists that name in the chart's plugin names.
    window.blazorexpress.chartjs.registerPlugin = registerPlugin;

    window.blazorexpress.chartjs.bar = createChartTypeModule({ applyDataLabelsBackgroundColorOnCreate: true });
    window.blazorexpress.chartjs.bubble = createChartTypeModule();
    window.blazorexpress.chartjs.doughnut = createChartTypeModule(arcChartHooks);
    window.blazorexpress.chartjs.line = createChartTypeModule({
        applyDataLabelsBackgroundColorOnCreate: true,
        beforeCreate: config => {
            if (config.type === 'line')
                config.plugins.push(createTooltipLinePlugin());
        },
    });
    window.blazorexpress.chartjs.pie = createChartTypeModule(arcChartHooks);
    window.blazorexpress.chartjs.polarArea = createChartTypeModule(arcChartHooks);
    window.blazorexpress.chartjs.radar = createChartTypeModule({ applyDataLabelsBackgroundColorOnCreate: true });
    window.blazorexpress.chartjs.scatter = createChartTypeModule({ applyDataLabelsBackgroundColorOnCreate: true });
})();
