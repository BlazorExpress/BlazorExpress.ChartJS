namespace BlazorExpress.ChartJS;

public partial class LineChart : ChartComponentBase
{
    #region Constructors and Finalizers

    public LineChart()
    {
        _chartType = ChartType.Line;
    }

    #endregion

    #region Methods

    #region Public Methods

    /// <summary>
    /// Asynchronously adds a new data entry to the specified chart data.
    /// <para>
    /// For a time point (<c>new LineChartDatasetData("Sensor A", new DateTime(2026, 1, 5, 9, 52, 0), 23.9)</c>), <paramref name="dataLabel" />
    /// is the label of the dataset, the same as in <paramref name="data" />, and the point is appended to that dataset's <see cref="LineChartDataset.TimeData" />.
    /// </para>
    /// </summary>
    /// <param name="chartData">The chart data to which the new entry will be added.</param>
    /// <param name="dataLabel">The label associated with the new data entry; for a time point, the label of the dataset.</param>
    /// <param name="data">The dataset containing the data to be added.</param>
    /// <returns>A task representing the asynchronous operation, with a result of the updated <see cref="ChartData"/>.</returns>
    /// <exception cref="ArgumentException">For a time point: the labels differ, no dataset has the label, or the dataset uses <c>Data</c>.</exception>
    [AddedVersion("1.0.0")]
    [Description("Asynchronously adds a new data entry to the specified chart data. For a time point, dataLabel is the label of the dataset whose TimeData it is appended to.")]
    [MethodReturnTypeName($"Task<{nameof(ChartData)}>")]
    public override async Task<ChartData> AddDataAsync(ChartData chartData, string dataLabel, IChartDatasetData data)
    {
        if (chartData is null)
            throw new ArgumentNullException(nameof(chartData));

        if (chartData.Datasets is null)
            throw new ArgumentNullException(nameof(chartData.Datasets));

        if (TimeDataSupport.IsTimePoint(data))
            return await AddTimePointAsync(chartData, dataLabel, data, BarLineChartSupport.IsSupportedDataset, LineChartInterop.AddDatasetPoint);

        if (chartData.Labels is null)
            throw new ArgumentNullException(nameof(chartData.Labels));

        if (dataLabel is null)
            throw new ArgumentNullException(nameof(dataLabel));

        if (string.IsNullOrWhiteSpace(dataLabel))
            throw new Exception($"{nameof(dataLabel)} cannot be empty.");

        if (data is null)
            throw new ArgumentNullException(nameof(data));

        var chartDatasetData = BarLineChartSupport.GetSupportedDatasetData(data);

        if (chartDatasetData is null || !BarLineChartSupport.CanAppend(chartData.Datasets, chartDatasetData))
            return chartData;

        if (!chartData.Labels.Contains(dataLabel))
            chartData.Labels.Add(dataLabel);

        foreach (var dataset in chartData.Datasets.Where(BarLineChartSupport.IsSupportedDataset))
            BarLineChartSupport.AppendDataPoint(dataset, chartDatasetData);

        await SafeInvokeVoidAsync(LineChartInterop.AddDatasetData, Id, dataLabel, chartDatasetData);

        return chartData;
    }

    /// <summary>
    /// Asynchronously adds a new data label to the specified chart data, with one value for each dataset.
    /// </summary>
    /// <param name="chartData">The chart data to which the label and values will be added.</param>
    /// <param name="dataLabel">The new data label.</param>
    /// <param name="data">One value per dataset, each naming the label of its dataset.</param>
    /// <returns>A task that represents the asynchronous operation. The task result contains the updated chart data.</returns>
    [AddedVersion("1.0.0")]
    [Description("Asynchronously adds a new data label to the specified chart data, with one value for each dataset.")]
    [MethodReturnTypeName($"Task<{nameof(ChartData)}>")]
    public override async Task<ChartData> AddDataAsync(ChartData chartData, string dataLabel, IReadOnlyCollection<IChartDatasetData> data)
    {
        if (chartData is null)
            throw new ArgumentNullException(nameof(chartData));

        if (chartData.Datasets is null)
            throw new ArgumentException("chartData.Datasets must not be null", nameof(chartData));

        if (chartData.Labels is null)
            throw new ArgumentException("chartData.Labels must not be null", nameof(chartData));

        if (dataLabel is null)
            throw new ArgumentNullException(nameof(dataLabel));

        if (string.IsNullOrWhiteSpace(dataLabel))
            throw new Exception($"{nameof(dataLabel)} cannot be empty.");

        if (data is null)
            throw new ArgumentNullException(nameof(data));

        if (!data.Any())
            throw new ArgumentException($"{nameof(data)} cannot be empty.", nameof(data));

        var supportedDatasets = chartData.Datasets.Where(BarLineChartSupport.IsSupportedDataset).ToList();
        var supportedData = BarLineChartSupport.GetSupportedDatasetData(data).Where(x => BarLineChartSupport.CanAppend(supportedDatasets, x)).ToList();

        if (!supportedDatasets.Any() || !supportedData.Any())
            return chartData;

        if (supportedDatasets.Count != supportedData.Count)
            throw new InvalidDataException("The chart dataset count and the new data points count do not match.");

        if (chartData.Labels.Contains(dataLabel))
            throw new Exception($"{dataLabel} already exists.");

        chartData.Labels.Add(dataLabel);

        foreach (var dataset in supportedDatasets)
        {
            var chartDataset = dataset switch
            {
                BarChartDataset barChartDataset => barChartDataset.Label,
                LineChartDataset lineChartDataset => lineChartDataset.Label,
                _ => null,
            };

            var chartDatasetData = supportedData.FirstOrDefault(x => x.DatasetLabel == chartDataset);

            if (chartDatasetData is not null)
                BarLineChartSupport.AppendDataPoint(dataset, chartDatasetData);
        }

        await SafeInvokeVoidAsync(LineChartInterop.AddDatasetsData, Id, dataLabel, supportedData);

        return chartData;
    }

    /// <summary>
    /// Asynchronously adds a dataset to the specified chart data.
    /// </summary>
    /// <param name="chartData">The chart data to which the dataset will be added.</param>
    /// <param name="chartDataset">The dataset to add to the chart data.</param>
    /// <param name="chartOptions">The options that configure the chart's appearance and behavior.</param>
    /// <returns>A task that represents the asynchronous operation. The task result contains the updated chart data with the new
    /// dataset added.</returns>
    [AddedVersion("1.0.0")]
    [Description("Asynchronously adds a dataset to the specified chart data.")]
    [MethodReturnTypeName($"Task<{nameof(ChartData)}>")]
    public override async Task<ChartData> AddDatasetAsync(ChartData chartData, IChartDataset chartDataset, IChartOptions chartOptions)
    {
        if (chartData is null)
            throw new ArgumentNullException(nameof(chartData));

        if (chartData.Datasets is null)
            throw new ArgumentNullException(nameof(chartData.Datasets));

        if (chartDataset is null)
            throw new ArgumentNullException(nameof(chartDataset));

        if (BarLineChartSupport.IsSupportedDataset(chartDataset))
        {
            chartData.Datasets.Add(chartDataset);
            await SafeInvokeVoidAsync(LineChartInterop.AddDataset, Id, chartDataset);
        }

        return chartData;
    }

    /// <summary>
    /// Asynchronously adds a date to <see cref="ChartData.TimeLabels" /> with one value for the matching dataset,
    /// for example <c>AddTimeDataAsync(chartData, new DateOnly(2026, 3, 1), new LineChartDatasetData("Coffee", 30))</c>.
    /// </summary>
    /// <param name="chartData">The chart data to which the date and value are added.</param>
    /// <param name="dataLabel">The date: a <see cref="DateOnly" />, <see cref="DateTime" /> or <see cref="DateTimeOffset" />.</param>
    /// <param name="data">The value for the dataset named in it.</param>
    /// <returns>A task representing the asynchronous operation, with a result of the updated <see cref="ChartData"/>.</returns>
    /// <exception cref="ArgumentException"><see cref="ChartData.TimeLabels" /> is <see langword="null" />.</exception>
    [AddedVersion("2.0.0")]
    [Description("Asynchronously adds a date to ChartData.TimeLabels with one value for the matching dataset.")]
    [MethodReturnTypeName($"Task<{nameof(ChartData)}>")]
    public override async Task<ChartData> AddTimeDataAsync(ChartData chartData, ChartTimeValue dataLabel, IChartDatasetData data) =>
        await AddTimeLabelDataAsync(chartData, dataLabel, data, LineChartInterop.AddDatasetData);

    /// <summary>
    /// Asynchronously adds a date to <see cref="ChartData.TimeLabels" /> with one value for each dataset,
    /// for example <c>AddTimeDataAsync(chartData, new DateOnly(2026, 3, 1), [new LineChartDatasetData("Coffee", 30), new LineChartDatasetData("Tea", 12)])</c>.
    /// </summary>
    /// <param name="chartData">The chart data to which the date and values are added.</param>
    /// <param name="dataLabel">The date: a <see cref="DateOnly" />, <see cref="DateTime" /> or <see cref="DateTimeOffset" />.</param>
    /// <param name="data">One value per dataset.</param>
    /// <returns>A task that represents the asynchronous operation. The task result contains the updated chart data.</returns>
    /// <exception cref="ArgumentException"><see cref="ChartData.TimeLabels" /> is <see langword="null" />, <paramref name="data" /> is empty, or the date already exists.</exception>
    /// <exception cref="InvalidDataException">The dataset count and the value count differ.</exception>
    [AddedVersion("2.0.0")]
    [Description("Asynchronously adds a date to ChartData.TimeLabels with one value for each dataset.")]
    [MethodReturnTypeName($"Task<{nameof(ChartData)}>")]
    public override async Task<ChartData> AddTimeDataAsync(ChartData chartData, ChartTimeValue dataLabel, IReadOnlyCollection<IChartDatasetData> data) =>
        await AddTimeLabelDataAsync(chartData, dataLabel, data, LineChartInterop.AddDatasetsData);

    /// <summary>
    /// Asynchronously gets the zoom level of the chart (chartjs-plugin-zoom <c>getZoomLevel</c>): 1 when not zoomed, above 1 when zoomed in.
    /// </summary>
    /// <returns>The zoom level, or 1 when there is no chart (not rendered, disposed, or the circuit is disconnected) or the zoom plugin is not registered.</returns>
    [AddedVersion("2.1.0")]
    [Description("Asynchronously gets the zoom level of the chart: 1 when not zoomed, above 1 when zoomed in.")]
    [MethodReturnTypeName("Task<double>")]
    public async Task<double> GetZoomLevelAsync() => await GetZoomLevelCoreAsync();

    /// <summary>
    /// Asynchronously initializes the chart with the specified data and options.
    /// </summary>
    /// <remarks>This method prepares the chart for rendering by invoking the necessary JavaScript functions
    /// to set up the chart with the provided data and options. Ensure that <paramref name="chartData"/> contains valid
    /// datasets before calling this method.</remarks>
    /// <param name="chartData">The data to be used for the chart. Must contain at least one dataset.</param>
    /// <param name="chartOptions">The options to configure the chart's appearance and behavior.</param>
    /// <param name="plugins">An optional array of plugin identifiers to enhance the chart's functionality.</param>
    /// <returns>A task that represents the asynchronous initialization operation.</returns>
    /// <exception cref="ArgumentException">An additional axis in <see cref="Scales.AdditionalAxes" /> has an empty ID, or uses the ID <c>x</c> or <c>y</c> while <see cref="Scales.X" /> or <see cref="Scales.Y" /> is set; or a key of <see cref="ChartPlugins.Custom" /> is one a typed plugin property sends, such as <c>tooltip</c>. Thrown before anything is sent to the browser.</exception>
    [AddedVersion("1.0.0")]
    [Description("Asynchronously initializes the chart with the specified data and options.")]
    [MethodReturnTypeName(nameof(Task))]
    public override async Task InitializeAsync(ChartData chartData, IChartOptions chartOptions, string[]? plugins = null)
    {
        ChartOptionsValidator.ThrowIfInvalid(chartOptions);

        if (chartData is null)
            throw new ArgumentNullException(nameof(chartData));

        if (chartData.Datasets is null)
            throw new ArgumentNullException(nameof(chartData.Datasets));

        if (chartOptions is null)
            throw new ArgumentNullException(nameof(chartOptions));

        var datasets = BarLineChartSupport.GetSupportedDatasets(chartData);
        var data = new { Labels = chartData.LabelsValue, Datasets = datasets };
        await SafeInvokeVoidAsync(LineChartInterop.Initialize, Id, GetChartType(), data, (LineChartOptions)chartOptions, plugins, DotNetObjectReference, EventOptions);
    }

    /// <summary>
    /// Asynchronously gets whether the chart is zoomed or panned (chartjs-plugin-zoom <c>isZoomedOrPanned</c>).
    /// </summary>
    /// <returns>
    /// <see langword="true" /> when the chart is zoomed or panned; <see langword="false" /> when it is not, or there is no chart
    /// (not rendered, disposed, or the circuit is disconnected) or the zoom plugin is not registered.
    /// </returns>
    [AddedVersion("2.1.0")]
    [Description("Asynchronously gets whether the chart is zoomed or panned.")]
    [MethodReturnTypeName("Task<bool>")]
    public async Task<bool> IsZoomedOrPannedAsync() => await IsZoomedOrPannedCoreAsync();

    /// <summary>
    /// Asynchronously pans the chart by a number of pixels (chartjs-plugin-zoom <c>pan</c>), within the pan limits.
    /// A positive <paramref name="deltaX" /> moves the view to earlier values on the x axis, as dragging to the right does.
    /// </summary>
    /// <remarks>Does nothing when the chart is not rendered, is disposed, the circuit is disconnected, or the zoom plugin is not registered.</remarks>
    /// <param name="deltaX">The horizontal distance, in pixels.</param>
    /// <param name="deltaY">The vertical distance, in pixels. Default is 0.</param>
    /// <returns>A task that represents the asynchronous operation.</returns>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="deltaX" /> or <paramref name="deltaY" /> is not a finite number.</exception>
    [AddedVersion("2.1.0")]
    [Description("Asynchronously pans the chart by a number of pixels, within the pan limits.")]
    [MethodReturnTypeName(nameof(Task))]
    public async Task PanAsync(double deltaX, double deltaY = 0) => await PanCoreAsync(deltaX, deltaY);

    /// <summary>
    /// Asynchronously resets the zoom and pan of the chart (chartjs-plugin-zoom <c>resetZoom</c>), back to the range of the options the app last sent.
    /// </summary>
    /// <remarks>Does nothing when the chart is not rendered, is disposed, the circuit is disconnected, or the zoom plugin is not registered.</remarks>
    /// <returns>A task that represents the asynchronous operation.</returns>
    [AddedVersion("2.1.0")]
    [Description("Asynchronously resets the zoom and pan of the chart, back to the range of the options the app last sent.")]
    [MethodReturnTypeName(nameof(Task))]
    public async Task ResetZoomAsync() => await ResetZoomCoreAsync();

    /// <summary>
    /// Asynchronously updates the chart with the specified data and options.
    /// </summary>
    /// <remarks>This method updates the chart by invoking a JavaScript function to render the new data and
    /// options. Ensure that <paramref name="chartData"/> contains valid datasets to avoid no operation.</remarks>
    /// <param name="chartData">The data to be displayed on the chart. Must not be null and must contain at least one dataset.</param>
    /// <param name="chartOptions">The options to configure the chart's appearance and behavior.</param>
    /// <returns>A task that represents the asynchronous operation.</returns>
    [AddedVersion("1.0.0")]
    [Description("Asynchronously updates the chart with the specified data and options.")]
    [MethodReturnTypeName(nameof(Task))]
    public override async Task UpdateAsync(ChartData chartData, IChartOptions chartOptions) =>
        await UpdateAsync(chartData, chartOptions, ChartUpdateMode.Default);

    /// <summary>
    /// Asynchronously updates the chart with the specified data and options, using a Chart.js update mode.
    /// For example, <see cref="ChartUpdateMode.None" /> applies the changes without animation.
    /// </summary>
    /// <remarks>With animation on, a dataset that matches one already on the chart animates from its current values to the new ones, and any other dataset grows in from its base. Datasets are matched by <see cref="ChartDataset{TData}.Key" /> when set, otherwise by label; datasets that share a label, or have none, pair in order of occurrence. A matched dataset keeps the visibility changed at runtime, and slices, bars and points keep theirs while their label is still present. To replay the initial animation instead, call <see cref="ResetAsync" /> and then update.</remarks>
    /// <param name="chartData">The data to be displayed on the chart. Must not be null and must contain at least one dataset.</param>
    /// <param name="chartOptions">The options to configure the chart's appearance and behavior.</param>
    /// <param name="mode">The Chart.js update mode.</param>
    /// <returns>A task that represents the asynchronous operation.</returns>
    /// <exception cref="ArgumentException">An additional axis in <see cref="Scales.AdditionalAxes" /> has an empty ID, or uses the ID <c>x</c> or <c>y</c> while <see cref="Scales.X" /> or <see cref="Scales.Y" /> is set; or a key of <see cref="ChartPlugins.Custom" /> is one a typed plugin property sends, such as <c>tooltip</c>. Thrown before anything is sent to the browser.</exception>
    [AddedVersion("2.0.0")]
    [Description("Asynchronously updates the chart with the specified data and options, using a Chart.js update mode.")]
    [MethodReturnTypeName(nameof(Task))]
    public override async Task UpdateAsync(ChartData chartData, IChartOptions chartOptions, ChartUpdateMode mode)
    {
        ChartOptionsValidator.ThrowIfInvalid(chartOptions);

        if (chartData is null)
            throw new ArgumentNullException(nameof(chartData));

        if (chartData.Datasets is null)
            throw new ArgumentNullException(nameof(chartData.Datasets));

        if (chartOptions is null)
            throw new ArgumentNullException(nameof(chartOptions));

        var datasets = BarLineChartSupport.GetSupportedDatasets(chartData);
        var data = new { Labels = chartData.LabelsValue, Datasets = datasets };
        await SafeInvokeVoidAsync(LineChartInterop.Update, [Id, GetChartType(), data, (LineChartOptions)chartOptions, .. GetUpdateModeArguments(mode)]);
    }

    /// <summary>
    /// Asynchronously multiplies the chart's zoom level by a factor (chartjs-plugin-zoom <c>zoom</c>), in the directions of the zoom mode and within the zoom limits.
    /// A factor of 2 shows half the current range and 0.5 twice the range, so a factor followed by its inverse (1.5, then 1 / 1.5) returns to the same range.
    /// </summary>
    /// <remarks>Does nothing when the chart is not rendered, is disposed, the circuit is disconnected, or the zoom plugin is not registered.</remarks>
    /// <param name="factor">The zoom factor, above 0.</param>
    /// <returns>A task that represents the asynchronous operation.</returns>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="factor" /> is 0 or less, or not a finite number.</exception>
    [AddedVersion("2.1.0")]
    [Description("Asynchronously multiplies the zoom level by a factor: 2 shows half the range, 0.5 twice the range.")]
    [MethodReturnTypeName(nameof(Task))]
    public async Task ZoomAsync(double factor) => await ZoomCoreAsync(factor);

    /// <summary>
    /// Asynchronously zooms one scale to a range (chartjs-plugin-zoom <c>zoomScale</c>), for example the last 7 days of a time axis.
    /// Give numbers, category labels or dates, as the scale holds them; dates follow the wall-clock and instant rule of <see cref="ChartTimeValue" />.
    /// The scale shows the range as given: like the plugin's <c>zoomScale</c>, it does not apply the zoom limits, which hold for gestures, <c>ZoomAsync</c> and <c>PanAsync</c>.
    /// </summary>
    /// <remarks>Does nothing when the chart is not rendered, is disposed, the circuit is disconnected, the zoom plugin is not registered, or the chart has no scale <paramref name="scaleId" />.</remarks>
    /// <param name="scaleId">The scale id, such as <c>x</c> or <c>y</c>.</param>
    /// <param name="min">The start of the range.</param>
    /// <param name="max">The end of the range.</param>
    /// <returns>A task that represents the asynchronous operation.</returns>
    /// <exception cref="ArgumentException"><paramref name="scaleId" /> is <see langword="null" />, empty or white space.</exception>
    /// <exception cref="ArgumentNullException"><paramref name="min" /> or <paramref name="max" /> is <see langword="null" />.</exception>
    [AddedVersion("2.1.0")]
    [Description("Asynchronously zooms one scale to a range of numbers, category labels or dates.")]
    [MethodReturnTypeName(nameof(Task))]
    public async Task ZoomScaleAsync(string scaleId, ChartAxisValue min, ChartAxisValue max) => await ZoomScaleCoreAsync(scaleId, min, max);

    #endregion

    #endregion

    #region Properties, Indexers

    internal override EventCallback<ChartAnnotationEventArgs> AnnotationClickCallback => OnAnnotationClick;

    internal override EventCallback<ChartAnnotationEventArgs> AnnotationEnterCallback => OnAnnotationEnter;

    internal override EventCallback<ChartAnnotationEventArgs> AnnotationLeaveCallback => OnAnnotationLeave;

    /// <summary>
    /// Gets or sets the callback that is invoked when an annotation is clicked (chartjs-plugin-annotation <c>click</c>), with the annotation's name.
    /// A registered <c>Click</c> function in the annotation options still runs.
    /// <para>
    /// Default value is <see langword="null" />.
    /// </para>
    /// </summary>
    [AddedVersion("2.1.0")]
    [DefaultValue(null)]
    [Description("Gets or sets the callback that is invoked when an annotation is clicked, with the annotation's name.")]
    [Parameter]
    public EventCallback<ChartAnnotationEventArgs> OnAnnotationClick { get; set; }

    /// <summary>
    /// Gets or sets the callback that is invoked when the pointer enters an annotation (chartjs-plugin-annotation <c>enter</c>), with the annotation's name.
    /// A registered <c>Enter</c> function in the annotation options still runs.
    /// <para>
    /// Default value is <see langword="null" />.
    /// </para>
    /// </summary>
    [AddedVersion("2.1.0")]
    [DefaultValue(null)]
    [Description("Gets or sets the callback that is invoked when the pointer enters an annotation, with the annotation's name.")]
    [Parameter]
    public EventCallback<ChartAnnotationEventArgs> OnAnnotationEnter { get; set; }

    /// <summary>
    /// Gets or sets the callback that is invoked when the pointer leaves an annotation (chartjs-plugin-annotation <c>leave</c>), with the annotation's name.
    /// A registered <c>Leave</c> function in the annotation options still runs.
    /// <para>
    /// Default value is <see langword="null" />.
    /// </para>
    /// </summary>
    [AddedVersion("2.1.0")]
    [DefaultValue(null)]
    [Description("Gets or sets the callback that is invoked when the pointer leaves an annotation, with the annotation's name.")]
    [Parameter]
    public EventCallback<ChartAnnotationEventArgs> OnAnnotationLeave { get; set; }

    /// <summary>
    /// Gets or sets the callback that is invoked when a pan of the chart finishes (chartjs-plugin-zoom <c>onPanComplete</c>), by dragging or by <see cref="PanAsync" />,
    /// with the visible range of every scale. A registered <c>OnPanComplete</c> function in the zoom options still runs.
    /// <para>
    /// Default value is <see langword="null" />.
    /// </para>
    /// </summary>
    [AddedVersion("2.1.0")]
    [DefaultValue(null)]
    [Description("Gets or sets the callback that is invoked when the user finishes panning the chart, with the visible range of every scale.")]
    [Parameter]
    public EventCallback<ChartZoomEventArgs> OnPanComplete { get; set; }

    /// <summary>
    /// Gets or sets the callback that is invoked when a zoom of the chart finishes (chartjs-plugin-zoom <c>onZoomComplete</c>): after a wheel, drag or pinch zoom,
    /// and after <see cref="ZoomAsync" />, <see cref="ZoomScaleAsync" /> and <see cref="ResetZoomAsync" />, with the visible range of every scale.
    /// A registered <c>OnZoomComplete</c> function in the zoom options still runs.
    /// <para>
    /// Default value is <see langword="null" />.
    /// </para>
    /// </summary>
    [AddedVersion("2.1.0")]
    [DefaultValue(null)]
    [Description("Gets or sets the callback that is invoked when a zoom of the chart finishes, with the visible range of every scale.")]
    [Parameter]
    public EventCallback<ChartZoomEventArgs> OnZoomComplete { get; set; }

    internal override EventCallback<ChartZoomEventArgs> PanCompleteCallback => OnPanComplete;

    internal override EventCallback<ChartZoomEventArgs> ZoomCompleteCallback => OnZoomComplete;

    #endregion
}
