using BlazorExpress.ChartJS.Tests.Infrastructure;
using Microsoft.AspNetCore.Components;

namespace BlazorExpress.ChartJS.Tests.Events;

/// <summary>
/// Checks the zoom and pan events of work item 26120801 (AC-04): the handlers raise <c>OnZoomComplete</c> and <c>OnPanComplete</c>
/// on bar, line, scatter and bubble charts, the browser is told which are bound, and the browser payload deserializes.
/// </summary>
public class ZoomEventTests : BunitContext
{
    #region Fields and Constants

    // Blazor JS interop uses the web defaults (camelCase, case-insensitive).
    private static readonly JsonSerializerOptions webOptions = new(JsonSerializerDefaults.Web);

    #endregion

    #region Methods

    #region Public Methods

    [Theory]
    [MemberData(nameof(ZoomChartTypes))]
    public async Task HandleZoomCompleteAsync_InvokesOnZoomComplete(string chartType)
    {
        var received = new List<ChartZoomEventArgs>();
        var chart = RenderWithCallbacks(chartType, zoom: received.Add, pan: null);

        await chart.HandleZoomCompleteAsync(new ChartZoomEventArgs { ZoomLevel = 2 });
        await chart.HandlePanCompleteAsync(new ChartZoomEventArgs());

        Assert.Equal(2, Assert.Single(received).ZoomLevel);
    }

    [Theory]
    [MemberData(nameof(ZoomChartTypes))]
    public async Task HandlePanCompleteAsync_InvokesOnPanComplete(string chartType)
    {
        var received = new List<ChartZoomEventArgs>();
        var chart = RenderWithCallbacks(chartType, zoom: null, pan: received.Add);

        await chart.HandlePanCompleteAsync(new ChartZoomEventArgs { ZoomLevel = 3 });
        await chart.HandleZoomCompleteAsync(new ChartZoomEventArgs());

        Assert.Equal(3, Assert.Single(received).ZoomLevel);
    }

    [Theory]
    [MemberData(nameof(ChartTestData.ChartTypes), MemberType = typeof(ChartTestData))]
    public async Task Handlers_WithoutCallbacks_DoNotThrow(string chartType)
    {
        var chart = ChartTestData.RenderChart(this, chartType);

        await chart.HandleZoomCompleteAsync(new ChartZoomEventArgs());
        await chart.HandlePanCompleteAsync(new ChartZoomEventArgs());
    }

    [Theory]
    [MemberData(nameof(ZoomChartTypes))]
    public async Task InitializeAsync_SendsBoundZoomCallbacks(string chartType)
    {
        JSInterop.Mode = JSRuntimeMode.Loose;
        var chart = RenderWithCallbacks(chartType, zoom: _ => { }, pan: _ => { });

        await chart.InitializeAsync(ChartTestData.CreateChartData(chartType), ChartTestData.CreateOptions(chartType));

        var invocation = JSInterop.Invocations.Last(i => i.Identifier.EndsWith(".initialize", StringComparison.Ordinal));
        var eventOptions = ChartTestData.Serialize(invocation.Arguments[^1]);
        Assert.True(eventOptions.GetProperty("hasZoomComplete").GetBoolean());
        Assert.True(eventOptions.GetProperty("hasPanComplete").GetBoolean());
    }

    [Theory]
    [MemberData(nameof(ChartTestData.ChartTypesAndBase), MemberType = typeof(ChartTestData))]
    public async Task InitializeAsync_WithoutZoomCallbacks_SendsFalse(string chartType)
    {
        JSInterop.Mode = JSRuntimeMode.Loose;
        var chart = ChartTestData.RenderChart(this, chartType);

        await chart.InitializeAsync(ChartTestData.CreateChartData(chartType), ChartTestData.CreateOptions(chartType));

        var invocation = JSInterop.Invocations.Last(i => i.Identifier.EndsWith(".initialize", StringComparison.Ordinal));
        var eventOptions = ChartTestData.Serialize(invocation.Arguments[^1]);
        Assert.False(eventOptions.GetProperty("hasZoomComplete").GetBoolean());
        Assert.False(eventOptions.GetProperty("hasPanComplete").GetBoolean());
    }

    [Fact]
    public void BindingOnZoomComplete_AfterFirstRender_SendsEventOptions()
    {
        JSInterop.Mode = JSRuntimeMode.Loose;
        var cut = Render<LineChart>();

        cut.Render(parameters => parameters.Add(p => p.OnZoomComplete, (ChartZoomEventArgs _) => { }));

        var invocation = Assert.Single(JSInterop.Invocations, i => i.Identifier == ChartInterop.SetEventOptions);
        Assert.True(ChartTestData.Serialize(invocation.Arguments[1]).GetProperty("hasZoomComplete").GetBoolean());
    }

    [Fact]
    public void ZoomEventArgs_DeserializesBrowserPayload()
    {
        var args = JsonSerializer.Deserialize<ChartZoomEventArgs>(
            """
            {"scales":{
              "x":{"min":1764547200000,"max":1765152000000,"minLabel":"Dec 1, 2025","maxLabel":"Dec 8, 2025","minTime":"2025-12-01T00:00:00.000","maxTime":"2025-12-08T00:00:00.000"},
              "y":{"min":0,"max":120.5,"minLabel":"0","maxLabel":"120.5","minTime":null,"maxTime":null}},
             "zoomLevel":4.2}
            """, webOptions)!;

        Assert.Equal(4.2, args.ZoomLevel);
        Assert.Equal(new DateTime(2025, 12, 1), args.Scales["x"].MinTime);
        Assert.Equal(DateTimeKind.Unspecified, args.Scales["x"].MinTime!.Value.Kind);
        Assert.Equal("Dec 8, 2025", args.Scales["x"].MaxLabel);
        Assert.Equal(120.5, args.Scales["y"].Max);
        Assert.Null(args.Scales["y"].MinTime);
    }

    [Fact]
    public void ZoomEventArgs_DeserializesCategoryScaleWithoutDates()
    {
        var args = JsonSerializer.Deserialize<ChartZoomEventArgs>(
            """{"scales":{"x":{"min":2,"max":5,"minLabel":"Mar","maxLabel":"Jun","minTime":null,"maxTime":null}},"zoomLevel":1}""", webOptions)!;

        Assert.Equal(2, args.Scales["x"].Min);
        Assert.Equal("Mar", args.Scales["x"].MinLabel);
        Assert.Equal("Jun", args.Scales["x"].MaxLabel);
    }

    [Theory]
    [InlineData(typeof(DoughnutChart))]
    [InlineData(typeof(PieChart))]
    [InlineData(typeof(PolarAreaChart))]
    [InlineData(typeof(RadarChart))]
    public void RadialCharts_HaveNoZoomEvents(Type chartType) =>
        Assert.DoesNotContain(chartType.GetProperties(), p => p.Name is "OnZoomComplete" or "OnPanComplete");

    #endregion

    #region Private Methods

    private ChartComponentBase RenderWithCallbacks(string chartType, Action<ChartZoomEventArgs>? zoom, Action<ChartZoomEventArgs>? pan)
    {
        var onZoom = zoom is null ? default : EventCallback.Factory.Create(this, zoom);
        var onPan = pan is null ? default : EventCallback.Factory.Create(this, pan);

        return chartType switch
        {
            "bar" => Render<BarChart>(p => p.Add(c => c.OnZoomComplete, onZoom).Add(c => c.OnPanComplete, onPan)).Instance,
            "bubble" => Render<BubbleChart>(p => p.Add(c => c.OnZoomComplete, onZoom).Add(c => c.OnPanComplete, onPan)).Instance,
            "line" => Render<LineChart>(p => p.Add(c => c.OnZoomComplete, onZoom).Add(c => c.OnPanComplete, onPan)).Instance,
            _ => Render<ScatterChart>(p => p.Add(c => c.OnZoomComplete, onZoom).Add(c => c.OnPanComplete, onPan)).Instance
        };
    }

    #endregion

    #endregion

    #region Properties, Indexers

    public static TheoryData<string> ZoomChartTypes => new("bar", "bubble", "line", "scatter");

    #endregion
}
