using BlazorExpress.ChartJS.Tests.Infrastructure;
using Microsoft.AspNetCore.Components;

namespace BlazorExpress.ChartJS.Tests.Events;

/// <summary>
/// Checks the annotation events of work item 26120801 (AC-09): click, enter and leave raise <c>OnAnnotationClick</c>, <c>OnAnnotationEnter</c>
/// and <c>OnAnnotationLeave</c> on bar, line, scatter, bubble and doughnut charts, the browser is told which are bound, and the payload deserializes.
/// </summary>
public class AnnotationEventTests : BunitContext
{
    #region Methods

    #region Public Methods

    [Theory]
    [MemberData(nameof(AnnotationChartTypes))]
    public async Task Handlers_InvokeTheirOwnCallback(string chartType)
    {
        var received = new List<string>();
        var chart = RenderWithCallbacks(chartType,
            click: e => received.Add($"click:{e.Name}"),
            enter: e => received.Add($"enter:{e.Name}"),
            leave: e => received.Add($"leave:{e.Name}"));

        await chart.HandleAnnotationEnterAsync(new ChartAnnotationEventArgs { Name = "target" });
        await chart.HandleAnnotationClickAsync(new ChartAnnotationEventArgs { Name = "target" });
        await chart.HandleAnnotationLeaveAsync(new ChartAnnotationEventArgs { Name = "target" });

        Assert.Equal(["enter:target", "click:target", "leave:target"], received);
    }

    [Theory]
    [MemberData(nameof(ChartTestData.ChartTypes), MemberType = typeof(ChartTestData))]
    public async Task Handlers_WithoutCallbacks_DoNotThrow(string chartType)
    {
        var chart = ChartTestData.RenderChart(this, chartType);

        await chart.HandleAnnotationClickAsync(new ChartAnnotationEventArgs());
        await chart.HandleAnnotationEnterAsync(new ChartAnnotationEventArgs());
        await chart.HandleAnnotationLeaveAsync(new ChartAnnotationEventArgs());
    }

    [Theory]
    [MemberData(nameof(AnnotationChartTypes))]
    public async Task InitializeAsync_SendsBoundAnnotationCallbacks(string chartType)
    {
        JSInterop.Mode = JSRuntimeMode.Loose;
        var chart = RenderWithCallbacks(chartType, click: _ => { }, enter: null, leave: _ => { });

        await chart.InitializeAsync(ChartTestData.CreateChartData(chartType), ChartTestData.CreateOptions(chartType));

        var invocation = JSInterop.Invocations.Last(i => i.Identifier.EndsWith(".initialize", StringComparison.Ordinal));
        var eventOptions = ChartTestData.Serialize(invocation.Arguments[^1]);
        Assert.True(eventOptions.GetProperty("hasAnnotationClick").GetBoolean());
        Assert.False(eventOptions.GetProperty("hasAnnotationEnter").GetBoolean());
        Assert.True(eventOptions.GetProperty("hasAnnotationLeave").GetBoolean());
    }

    [Theory]
    [MemberData(nameof(ChartTestData.ChartTypesAndBase), MemberType = typeof(ChartTestData))]
    public async Task InitializeAsync_WithoutAnnotationCallbacks_SendsFalse(string chartType)
    {
        JSInterop.Mode = JSRuntimeMode.Loose;
        var chart = ChartTestData.RenderChart(this, chartType);

        await chart.InitializeAsync(ChartTestData.CreateChartData(chartType), ChartTestData.CreateOptions(chartType));

        var invocation = JSInterop.Invocations.Last(i => i.Identifier.EndsWith(".initialize", StringComparison.Ordinal));
        var eventOptions = ChartTestData.Serialize(invocation.Arguments[^1]);
        Assert.False(eventOptions.GetProperty("hasAnnotationClick").GetBoolean());
        Assert.False(eventOptions.GetProperty("hasAnnotationEnter").GetBoolean());
        Assert.False(eventOptions.GetProperty("hasAnnotationLeave").GetBoolean());
    }

    [Fact]
    public void AnnotationEventArgs_DeserializesBrowserPayload()
    {
        var args = JsonSerializer.Deserialize<ChartAnnotationEventArgs>("""{"name":"deploy-2026-11-27"}""", new JsonSerializerOptions(JsonSerializerDefaults.Web))!;

        Assert.Equal("deploy-2026-11-27", args.Name);
    }

    [Theory]
    [InlineData(typeof(PieChart))]
    [InlineData(typeof(PolarAreaChart))]
    [InlineData(typeof(RadarChart))]
    public void OtherCharts_HaveNoAnnotationEvents(Type chartType) =>
        Assert.DoesNotContain(chartType.GetProperties(), p => p.Name.StartsWith("OnAnnotation", StringComparison.Ordinal));

    #endregion

    #region Private Methods

    private ChartComponentBase RenderWithCallbacks(string chartType, Action<ChartAnnotationEventArgs>? click, Action<ChartAnnotationEventArgs>? enter, Action<ChartAnnotationEventArgs>? leave)
    {
        var onClick = click is null ? default : EventCallback.Factory.Create(this, click);
        var onEnter = enter is null ? default : EventCallback.Factory.Create(this, enter);
        var onLeave = leave is null ? default : EventCallback.Factory.Create(this, leave);

        return chartType switch
        {
            "bar" => Render<BarChart>(p => p.Add(c => c.OnAnnotationClick, onClick).Add(c => c.OnAnnotationEnter, onEnter).Add(c => c.OnAnnotationLeave, onLeave)).Instance,
            "bubble" => Render<BubbleChart>(p => p.Add(c => c.OnAnnotationClick, onClick).Add(c => c.OnAnnotationEnter, onEnter).Add(c => c.OnAnnotationLeave, onLeave)).Instance,
            "doughnut" => Render<DoughnutChart>(p => p.Add(c => c.OnAnnotationClick, onClick).Add(c => c.OnAnnotationEnter, onEnter).Add(c => c.OnAnnotationLeave, onLeave)).Instance,
            "line" => Render<LineChart>(p => p.Add(c => c.OnAnnotationClick, onClick).Add(c => c.OnAnnotationEnter, onEnter).Add(c => c.OnAnnotationLeave, onLeave)).Instance,
            _ => Render<ScatterChart>(p => p.Add(c => c.OnAnnotationClick, onClick).Add(c => c.OnAnnotationEnter, onEnter).Add(c => c.OnAnnotationLeave, onLeave)).Instance
        };
    }

    #endregion

    #endregion

    #region Properties, Indexers

    public static TheoryData<string> AnnotationChartTypes => new("bar", "bubble", "doughnut", "line", "scatter");

    #endregion
}
