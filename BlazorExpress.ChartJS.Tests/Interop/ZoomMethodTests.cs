using BlazorExpress.ChartJS.Tests.Infrastructure;

namespace BlazorExpress.ChartJS.Tests.Interop;

/// <summary>
/// Checks the zoom methods of work item 26120801 (AC-02, AC-03): bar, line, scatter and bubble charts call the shared JavaScript zoom
/// functions with the chart id and arguments; with no chart the actions are skipped and the queries return 1 and <see langword="false" />;
/// caller bugs throw before interop; radial charts have no zoom methods.
/// </summary>
public class ZoomMethodTests : BunitContext
{
    #region Fields and Constants

    private static readonly Dictionary<string, (Func<dynamic, Task> Run, string Identifier, object?[] Arguments)> actions = new()
    {
        ["PanAsync(x)"] = (c => c.PanAsync(25d), ChartInterop.Pan, [25d, 0d]),
        ["PanAsync(x, y)"] = (c => c.PanAsync(-10d, 5d), ChartInterop.Pan, [-10d, 5d]),
        ["ResetZoomAsync"] = (c => c.ResetZoomAsync(), ChartInterop.ResetZoom, []),
        ["ZoomAsync"] = (c => c.ZoomAsync(1.2), ChartInterop.Zoom, [1.2]),
        ["ZoomScaleAsync(numbers)"] = (c => c.ZoomScaleAsync("x", (ChartAxisValue)2, (ChartAxisValue)8), ChartInterop.ZoomScale, ["x", (ChartAxisValue)2, (ChartAxisValue)8]),
        ["ZoomScaleAsync(dates)"] = (c => c.ZoomScaleAsync("x", (ChartAxisValue)new DateOnly(2026, 11, 1), (ChartAxisValue)new DateOnly(2026, 11, 8)), ChartInterop.ZoomScale,
            ["x", (ChartAxisValue)new DateOnly(2026, 11, 1), (ChartAxisValue)new DateOnly(2026, 11, 8)])
    };

    #endregion

    #region Methods

    #region Public Methods

    [Theory]
    [MemberData(nameof(ZoomChartTypesAndActions))]
    public async Task Action_InvokesSharedFunctionWithArguments(string chartType, string action)
    {
        JSInterop.Mode = JSRuntimeMode.Loose;
        var chart = ChartTestData.RenderChart(this, chartType);
        var (run, identifier, arguments) = actions[action];

        await run(chart);

        var invocation = Assert.Single(JSInterop.Invocations, i => i.Identifier == identifier);
        Assert.Equal([chart.Id, .. arguments], invocation.Arguments);
    }

    [Theory]
    [MemberData(nameof(ZoomChartTypes))]
    public async Task GetZoomLevelAsync_ReturnsBrowserValue(string chartType)
    {
        var chart = ChartTestData.RenderChart(this, chartType);
        JSInterop.Setup<double>(ChartInterop.GetZoomLevel, i => i.Arguments.SequenceEqual(new object?[] { chart.Id })).SetResult(2.5);

        Assert.Equal(2.5, (double)await ((dynamic)chart).GetZoomLevelAsync());
    }

    [Theory]
    [MemberData(nameof(ZoomChartTypes))]
    public async Task IsZoomedOrPannedAsync_ReturnsBrowserValue(string chartType)
    {
        var chart = ChartTestData.RenderChart(this, chartType);
        JSInterop.Setup<bool>(ChartInterop.IsZoomedOrPanned, i => i.Arguments.SequenceEqual(new object?[] { chart.Id })).SetResult(true);

        Assert.True((bool)await ((dynamic)chart).IsZoomedOrPannedAsync());
    }

    [Theory]
    [MemberData(nameof(ZoomChartTypes))]
    public async Task BeforeFirstRender_ReturnsDefaultsWithoutJsCall(string chartType)
    {
        dynamic chart = chartType switch
        {
            "bar" => new BarChart(),
            "bubble" => new BubbleChart(),
            "line" => new LineChart(),
            _ => new ScatterChart()
        };

        Assert.Equal(1d, (double)await chart.GetZoomLevelAsync());
        Assert.False((bool)await chart.IsZoomedOrPannedAsync());

        foreach (var (run, _, _) in actions.Values)
            await run(chart);

        Assert.Empty(JSInterop.Invocations);
    }

    [Theory]
    [MemberData(nameof(ZoomChartTypes))]
    public async Task AfterDispose_ReturnsDefaultsWithoutJsCall(string chartType)
    {
        JSInterop.Mode = JSRuntimeMode.Loose;
        var chart = ChartTestData.RenderChart(this, chartType);
        await chart.DisposeAsync();
        var invocationsAfterDispose = JSInterop.Invocations.Count;

        Assert.Equal(1d, (double)await ((dynamic)chart).GetZoomLevelAsync());
        Assert.False((bool)await ((dynamic)chart).IsZoomedOrPannedAsync());

        foreach (var (run, _, _) in actions.Values)
            await run(chart);

        Assert.Equal(invocationsAfterDispose, JSInterop.Invocations.Count);
    }

    [Fact]
    public async Task WhenCallCancelled_ReturnsDefaults()
    {
        var chart = ChartTestData.RenderChart(this, "line");
        JSInterop.Setup<double>(_ => true).SetCanceled();
        JSInterop.Setup<bool>(_ => true).SetCanceled();

        Assert.Equal(1d, await ((LineChart)chart).GetZoomLevelAsync());
        Assert.False(await ((LineChart)chart).IsZoomedOrPannedAsync());
    }

    [Theory]
    [InlineData(0d)]
    [InlineData(-1d)]
    [InlineData(double.NaN)]
    [InlineData(double.PositiveInfinity)]
    public async Task ZoomAsync_InvalidFactor_Throws(double factor)
    {
        var chart = new LineChart();

        await Assert.ThrowsAsync<ArgumentOutOfRangeException>(() => chart.ZoomAsync(factor));
    }

    [Theory]
    [InlineData(double.NaN, 0d)]
    [InlineData(0d, double.NegativeInfinity)]
    public async Task PanAsync_InvalidDistance_Throws(double deltaX, double deltaY)
    {
        var chart = new BarChart();

        await Assert.ThrowsAsync<ArgumentOutOfRangeException>(() => chart.PanAsync(deltaX, deltaY));
    }

    // A non-finite number cannot be written as JSON, so it is refused where the position or limit is made.
    [Theory]
    [InlineData(double.NaN)]
    [InlineData(double.PositiveInfinity)]
    [InlineData(double.NegativeInfinity)]
    public void NonFiniteNumber_ToAxisValueOrZoomLimit_Throws(double number)
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => (ChartAxisValue)number);
        Assert.Throws<ArgumentOutOfRangeException>(() => (ChartZoomLimitValue)number);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("  ")]
    public async Task ZoomScaleAsync_EmptyScaleId_Throws(string? scaleId)
    {
        var chart = new ScatterChart();

        await Assert.ThrowsAnyAsync<ArgumentException>(() => chart.ZoomScaleAsync(scaleId!, 1, 2));
    }

    [Fact]
    public async Task ZoomScaleAsync_NullBound_Throws()
    {
        var chart = new BubbleChart();

        await Assert.ThrowsAsync<ArgumentNullException>(() => chart.ZoomScaleAsync("x", null!, 2));
        await Assert.ThrowsAsync<ArgumentNullException>(() => chart.ZoomScaleAsync("x", 1, null!));
    }

    [Theory]
    [InlineData(typeof(DoughnutChart))]
    [InlineData(typeof(PieChart))]
    [InlineData(typeof(PolarAreaChart))]
    [InlineData(typeof(RadarChart))]
    public void RadialCharts_HaveNoZoomMethods(Type chartType) =>
        Assert.DoesNotContain(chartType.GetMethods(), m => m.Name is "ResetZoomAsync" or "ZoomAsync" or "PanAsync" or "ZoomScaleAsync" or "GetZoomLevelAsync" or "IsZoomedOrPannedAsync");

    #endregion

    #endregion

    #region Properties, Indexers

    public static TheoryData<string> ZoomChartTypes => new("bar", "bubble", "line", "scatter");

    public static TheoryData<string, string> ZoomChartTypesAndActions
    {
        get
        {
            var data = new TheoryData<string, string>();

            foreach (var chartType in new[] { "bar", "bubble", "line", "scatter" })
                foreach (var action in actions.Keys)
                    data.Add(chartType, action);

            return data;
        }
    }

    #endregion
}
