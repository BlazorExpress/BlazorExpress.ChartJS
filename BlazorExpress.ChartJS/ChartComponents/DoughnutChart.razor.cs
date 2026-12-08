namespace BlazorExpress.ChartJS;

public partial class DoughnutChart : ChartComponentBase
{
    #region Constructors and Finalizers

    public DoughnutChart()
    {
        _chartType = ChartType.Doughnut;
    }

    #endregion

    #region Methods

    #region Public Methods

    /// <summary>
    /// Asynchronously adds a category label to the chart data and appends one value to the dataset named by the data's
    /// <see cref="ChartDatasetData.DatasetLabel" />, as the bar and line charts and Chart.js do. The label is added once; other
    /// datasets are left unchanged. On this chart the data's <c>BackgroundColor</c>, when set, is appended to that dataset's colours, so the new segment gets its colour.
    /// </summary>
    /// <param name="chartData">The chart data to which the label and the value will be added.</param>
    /// <param name="dataLabel">The new category label, for example the name of the new segment.</param>
    /// <param name="data">The value to add, with the label of the dataset it belongs to.</param>
    /// <returns>A task that represents the asynchronous operation. The task result contains the updated chart data.</returns>
    [AddedVersion("1.0.0")]
    [Description("Asynchronously adds a category label to the chart data and appends one value to the dataset named by the data's DatasetLabel.")]
    [MethodReturnTypeName($"Task<{nameof(ChartData)}>")]
    public override async Task<ChartData> AddDataAsync(ChartData chartData, string dataLabel, IChartDatasetData data)
    {
        CategoryChartSupport.Validate(chartData, dataLabel, data);

        if (data is not DoughnutChartDatasetData doughnutChartDatasetData)
            return chartData;

        CategoryChartSupport.AddLabel(chartData, dataLabel);

        foreach (var dataset in chartData.Datasets!.OfType<DoughnutChartDataset>().Where(dataset => dataset.Label == doughnutChartDatasetData.DatasetLabel))
        {
            (dataset.Data ??= new List<double?>()).Add(doughnutChartDatasetData.Data as double?);
            CategoryChartSupport.AppendColor(dataset.BackgroundColor, doughnutChartDatasetData.BackgroundColor);
        }

        await SafeInvokeVoidAsync(DoughnutChartInterop.AddDatasetData, Id, dataLabel, data);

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
            throw new ArgumentNullException(nameof(chartData.Datasets));

        if (chartData.Labels is null)
            throw new ArgumentNullException(nameof(chartData.Labels));

        if (dataLabel is null)
            throw new ArgumentNullException(nameof(dataLabel));

        if (string.IsNullOrWhiteSpace(dataLabel))
            throw new Exception($"{nameof(dataLabel)} cannot be empty.");

        if (data is null)
            throw new ArgumentNullException(nameof(data));

        if (!data.Any())
            throw new Exception($"{nameof(data)} cannot be empty.");

        if (chartData.Datasets.Count != data.Count)
            throw new InvalidDataException("The chart dataset count and the new data points count do not match.");

        if (chartData.Labels.Contains(dataLabel))
            throw new Exception($"{dataLabel} already exists.");

        chartData.Labels.Add(dataLabel);

        foreach (var dataset in chartData.Datasets)
            if (dataset is DoughnutChartDataset doughnutChartDataset)
            {
                var chartDatasetData = data.FirstOrDefault(x => x is DoughnutChartDatasetData doughnutChartDatasetData && doughnutChartDatasetData.DatasetLabel == doughnutChartDataset.Label);

                if (chartDatasetData is DoughnutChartDatasetData doughnutChartDatasetData)
                {
                    doughnutChartDataset.Data?.Add(doughnutChartDatasetData.Data as double?);
                    doughnutChartDataset.BackgroundColor?.Add(doughnutChartDatasetData.BackgroundColor!);
                }
            }

        await SafeInvokeVoidAsync(DoughnutChartInterop.AddDatasetsData, Id, dataLabel, data?.Select(x => (DoughnutChartDatasetData)x));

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

        if (chartDataset is DoughnutChartDataset doughnutChartDataset)
        {
            chartData.Datasets.Add(doughnutChartDataset);
            await SafeInvokeVoidAsync(DoughnutChartInterop.AddDataset, Id, doughnutChartDataset);
        }

        return chartData;
    }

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
    /// <exception cref="ArgumentException">A key of <see cref="ChartPlugins.Custom" /> is one a typed plugin property sends, such as <c>tooltip</c>. Thrown before anything is sent to the browser.</exception>
    [AddedVersion("1.0.0")]
    [Description("Asynchronously initializes the chart with the specified data and options.")]
    [MethodReturnTypeName(nameof(Task))]
    public override async Task InitializeAsync(ChartData chartData, IChartOptions chartOptions, string[]? plugins = null)
    {
        ChartOptionsValidator.ThrowIfInvalid(chartOptions);

        if (chartData is not null && chartData.Datasets is not null)
        {
            var datasets = chartData.Datasets.OfType<DoughnutChartDataset>();
            var data = new { chartData.Labels, Datasets = datasets };
            await SafeInvokeVoidAsync(DoughnutChartInterop.Initialize, Id, GetChartType(), data, (DoughnutChartOptions)chartOptions, plugins, DotNetObjectReference, EventOptions);
        }
    }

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
    /// <exception cref="ArgumentException">A key of <see cref="ChartPlugins.Custom" /> is one a typed plugin property sends, such as <c>tooltip</c>. Thrown before anything is sent to the browser.</exception>
    [AddedVersion("2.0.0")]
    [Description("Asynchronously updates the chart with the specified data and options, using a Chart.js update mode.")]
    [MethodReturnTypeName(nameof(Task))]
    public override async Task UpdateAsync(ChartData chartData, IChartOptions chartOptions, ChartUpdateMode mode)
    {
        ChartOptionsValidator.ThrowIfInvalid(chartOptions);

        if (chartData is not null && chartData.Datasets is not null)
        {
            var datasets = chartData.Datasets.OfType<DoughnutChartDataset>();
            var data = new { chartData.Labels, Datasets = datasets };
            await SafeInvokeVoidAsync(DoughnutChartInterop.Update, [Id, GetChartType(), data, (DoughnutChartOptions)chartOptions, .. GetUpdateModeArguments(mode)]);
        }
    }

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

    #endregion
}
