using BlazorExpress.ChartJS.Tests.Infrastructure;

namespace BlazorExpress.ChartJS.Tests.Interop;

/// <summary>
/// An additional axis that reuses the ID of a set default axis, or has an empty ID, is a caller mistake:
/// <c>InitializeAsync</c> and <c>UpdateAsync</c> reject it before anything is sent to the browser.
/// </summary>
public class OptionsValidationTests : BunitContext
{
    #region Methods

    #region Public Methods

    [Theory]
    [MemberData(nameof(CasesWithOperations))]
    public async Task DuplicateOrEmptyAxisId_ThrowsBeforeInterop(string chartType, string operation, string id, string message)
    {
        JSInterop.Mode = JSRuntimeMode.Loose;
        var chart = ChartTestData.RenderChart(this, chartType);
        var options = CreateOptions(chartType, id);
        var invocationsBefore = JSInterop.Invocations.Count;

        var exception = await Assert.ThrowsAsync<ArgumentException>(() => RunAsync(chart, chartType, operation, options));

        Assert.StartsWith(message, exception.Message, StringComparison.Ordinal);
        Assert.Equal(invocationsBefore, JSInterop.Invocations.Count);
    }

    [Theory]
    [MemberData(nameof(ChartTypes))]
    public async Task DefaultAxisIdWithNullDefaultAxis_IsSent(string chartType)
    {
        JSInterop.Mode = JSRuntimeMode.Loose;
        var chart = ChartTestData.RenderChart(this, chartType);
        var options = CreateOptions(chartType, "y");
        GetScales(options).Y = null;

        await chart.InitializeAsync(ChartTestData.CreateChartData(chartType), options);

        var sent = ChartTestData.Serialize(JSInterop.Invocations.Last(i => i.Identifier.EndsWith(".initialize", StringComparison.Ordinal)).Arguments[3]);
        Assert.Equal("right", sent.GetProperty("scales").GetProperty("y").GetProperty("position").GetString());
    }

    // Plugins.Custom is written after the typed plugin properties, so a key they already write would be sent twice and the
    // browser would keep only the last copy. It is refused before anything is sent.
    [Theory]
    [MemberData(nameof(TypedPluginKeys))]
    public async Task CustomKeyOfTypedPlugin_ThrowsBeforeInterop(string chartType, string operation, string key)
    {
        JSInterop.Mode = JSRuntimeMode.Loose;
        var chart = ChartTestData.RenderChart(this, chartType);
        var options = ChartTestData.CreateOptions(chartType);
        GetPlugins(options).Custom = new() { [key] = new { Enabled = false } };
        var invocationsBefore = JSInterop.Invocations.Count;

        var exception = await Assert.ThrowsAsync<ArgumentException>(() => RunAsync(chart, chartType, operation, options));

        Assert.StartsWith($"Plugins.Custom cannot set \"{key}\"", exception.Message, StringComparison.Ordinal);
        Assert.Equal(invocationsBefore, JSInterop.Invocations.Count);
    }

    // A key that no typed property writes is sent, such as zoom on a doughnut chart, which has no typed zoom options.
    [Theory]
    [InlineData("bar", "canvasBackground")]
    [InlineData("doughnut", "zoom")]
    [InlineData("pie", "annotation")]
    [InlineData("radar", "canvasBackground")]
    public async Task CustomKeyOfOtherPlugin_IsSent(string chartType, string key)
    {
        JSInterop.Mode = JSRuntimeMode.Loose;
        var chart = ChartTestData.RenderChart(this, chartType);
        var options = ChartTestData.CreateOptions(chartType);
        GetPlugins(options).Custom = new() { [key] = new { Color = "#ffffff" } };

        await chart.InitializeAsync(ChartTestData.CreateChartData(chartType), options);

        var sent = ChartTestData.Serialize(JSInterop.Invocations.Last(i => i.Identifier.EndsWith(".initialize", StringComparison.Ordinal)).Arguments[3]);
        Assert.Equal("#ffffff", sent.GetProperty("plugins").GetProperty(key).GetProperty("color").GetString());
    }

    #endregion

    #region Private Methods

    private static IChartOptions CreateOptions(string chartType, string id)
    {
        var options = ChartTestData.CreateOptions(chartType);
        GetScales(options).AdditionalAxes = new() { [id] = new ChartAxes { Position = "right" } };

        return options;
    }

    private static ChartPlugins GetPlugins(IChartOptions options) =>
        options switch
        {
            BarChartOptions o => o.Plugins,
            BubbleChartOptions o => o.Plugins,
            DoughnutChartOptions o => o.Plugins,
            LineChartOptions o => o.Plugins,
            PieChartOptions o => o.Plugins,
            PolarAreaChartOptions o => o.Plugins,
            RadarChartOptions o => o.Plugins,
            ScatterChartOptions o => o.Plugins,
            _ => throw new ArgumentOutOfRangeException(nameof(options))
        };

    private static Scales GetScales(IChartOptions options) =>
        options switch
        {
            BarChartOptions o => o.Scales,
            BubbleChartOptions o => o.Scales,
            LineChartOptions o => o.Scales,
            ScatterChartOptions o => o.Scales,
            _ => throw new ArgumentOutOfRangeException(nameof(options))
        };

    private static Task RunAsync(ChartComponentBase chart, string chartType, string operation, IChartOptions options) =>
        operation == "InitializeAsync"
            ? chart.InitializeAsync(ChartTestData.CreateChartData(chartType), options)
            : chart.UpdateAsync(ChartTestData.CreateChartData(chartType), options, ChartUpdateMode.None);

    #endregion

    #endregion

    #region Properties, Indexers

    public static TheoryData<string, string, string, string> CasesWithOperations
    {
        get
        {
            var data = new TheoryData<string, string, string, string>();

            foreach (var chartType in new[] { "base", "bar", "bubble", "line", "scatter" })
                foreach (var operation in new[] { "InitializeAsync", "UpdateAsync" })
                {
                    data.Add(chartType, operation, "x", "Axis ID 'x' is already set by Scales.X.");
                    data.Add(chartType, operation, "y", "Axis ID 'y' is already set by Scales.Y.");
                    data.Add(chartType, operation, "", "An additional axis ID cannot be empty.");
                    data.Add(chartType, operation, " ", "An additional axis ID cannot be empty.");
                }

            return data;
        }
    }

    public static TheoryData<string> ChartTypes => new() { "base", "bar", "bubble", "line", "scatter" };

    public static TheoryData<string, string, string> TypedPluginKeys
    {
        get
        {
            var data = new TheoryData<string, string, string>();

            foreach (var operation in new[] { "InitializeAsync", "UpdateAsync" })
            {
                foreach (var chartType in new[] { "bar", "bubble", "doughnut", "line", "pie", "polarArea", "radar", "scatter" })
                {
                    data.Add(chartType, operation, "tooltip");
                    data.Add(chartType, operation, "legend");
                    data.Add(chartType, operation, "datalabels");
                    data.Add(chartType, operation, chartType is "pie" or "polarArea" or "radar" ? "title" : "annotation");
                }

                foreach (var chartType in new[] { "bar", "bubble", "line", "scatter" })
                    data.Add(chartType, operation, "zoom");

                data.Add("line", operation, "tooltipLine");
            }

            return data;
        }
    }

    #endregion
}
