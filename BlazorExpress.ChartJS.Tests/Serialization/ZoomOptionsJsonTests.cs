using System.Reflection;
using BlazorExpress.ChartJS.Tests.Infrastructure;

namespace BlazorExpress.ChartJS.Tests.Serialization;

/// <summary>
/// Locks the JSON of the chartjs-plugin-zoom options (work item 26120801 AC-01, AC-02, AC-12): every option is sent under the plugin's own name
/// and shape, limits accept numbers, <c>"original"</c> and dates by the wall-clock and instant rule, and unset options send nothing.
/// </summary>
public class ZoomOptionsJsonTests
{
    #region Methods

    #region Public Methods

    [Fact]
    public void Zoom_EveryOption_IsSentUnderThePluginName()
    {
        var zoom = new ChartPluginsZoom
        {
            Limits = new()
            {
                ["x"] = new ChartPluginsZoomLimit { Min = ChartZoomLimitValue.Original, Max = 100, MinRange = 5 }
            },
            Pan = new ChartPluginsZoomPan
            {
                Enabled = true,
                Mode = ChartZoomMode.X,
                ModifierKey = ChartModifierKey.Ctrl,
                OnPan = new ChartFunction("pan"),
                OnPanComplete = new ChartFunction("panComplete"),
                OnPanRejected = new ChartFunction("panRejected"),
                OnPanStart = new ChartFunction("panStart"),
                OverScaleMode = ChartZoomMode.Y,
                ScaleMode = ChartZoomMode.XY,
                Threshold = 12
            },
            Zoom = new ChartPluginsZoomZoom
            {
                Drag = new ChartPluginsZoomDrag
                {
                    BackgroundColor = "rgba(0,0,255,0.2)",
                    BorderColor = "blue",
                    BorderWidth = 1,
                    DrawTime = ChartDrawTime.AfterDatasetsDraw,
                    Enabled = true,
                    MaintainAspectRatio = true,
                    ModifierKey = ChartModifierKey.Shift,
                    Threshold = 4
                },
                Mode = ChartZoomMode.XY,
                OnZoom = new ChartFunction("zoom"),
                OnZoomComplete = new ChartFunction("zoomComplete"),
                OnZoomRejected = new ChartFunction("zoomRejected"),
                OnZoomStart = new ChartFunction("zoomStart"),
                OverScaleMode = ChartZoomMode.X,
                Pinch = new ChartPluginsZoomPinch { Enabled = true },
                ScaleMode = ChartZoomMode.Y,
                Wheel = new ChartPluginsZoomWheel { Enabled = true, ModifierKey = ChartModifierKey.Meta, Speed = 0.2 }
            }
        };

        var expected =
            "{\"limits\":{\"x\":{\"max\":100,\"min\":\"original\",\"minRange\":5}}," +
            "\"pan\":{\"enabled\":true,\"mode\":\"x\",\"modifierKey\":\"ctrl\"," +
            "\"onPan\":{\"$chartFunction\":\"pan\"},\"onPanComplete\":{\"$chartFunction\":\"panComplete\"}," +
            "\"onPanRejected\":{\"$chartFunction\":\"panRejected\"},\"onPanStart\":{\"$chartFunction\":\"panStart\"}," +
            "\"overScaleMode\":\"y\",\"scaleMode\":\"xy\",\"threshold\":12}," +
            "\"zoom\":{\"drag\":{\"backgroundColor\":\"rgba(0,0,255,0.2)\",\"borderColor\":\"blue\",\"borderWidth\":1," +
            "\"drawTime\":\"afterDatasetsDraw\",\"enabled\":true,\"maintainAspectRatio\":true,\"modifierKey\":\"shift\",\"threshold\":4}," +
            "\"mode\":\"xy\",\"onZoom\":{\"$chartFunction\":\"zoom\"},\"onZoomComplete\":{\"$chartFunction\":\"zoomComplete\"}," +
            "\"onZoomRejected\":{\"$chartFunction\":\"zoomRejected\"},\"onZoomStart\":{\"$chartFunction\":\"zoomStart\"}," +
            "\"overScaleMode\":\"x\",\"pinch\":{\"enabled\":true},\"scaleMode\":\"y\"," +
            "\"wheel\":{\"enabled\":true,\"modifierKey\":\"meta\",\"speed\":0.2}}}";

        Assert.Equal(expected, ChartTestData.Serialize(zoom).GetRawText());
    }

    [Fact]
    public void Zoom_IsSentUnderPlugins() =>
        Assert.True(ChartTestData.Serialize(new LineChartPlugins { Zoom = new() { Pan = new() { Enabled = true } } })
            .GetProperty("zoom").GetProperty("pan").GetProperty("enabled").GetBoolean());

    [Theory]
    [MemberData(nameof(ZoomPluginTypes))]
    public void Zoom_WhenUnset_IsNotSent(Type pluginsType) =>
        Assert.False(ChartTestData.Serialize(Activator.CreateInstance(pluginsType)).TryGetProperty("zoom", out _));

    [Fact]
    public void Zoom_EmptyOptions_SendEmptyObjects() =>
        Assert.Equal("{\"pan\":{},\"zoom\":{\"wheel\":{}}}", ChartTestData.Serialize(new ChartPluginsZoom { Pan = new(), Zoom = new() { Wheel = new() } }).GetRawText());

    [Theory]
    [MemberData(nameof(LimitCases))]
    public void Limit_IsSentAsNumberOriginalOrDate(string name, string expected)
    {
        var value = Limits[name];

        Assert.Equal(expected, ChartTestData.Serialize(new ChartPluginsZoomLimit { Min = value }).GetProperty("min").GetRawText());
    }

    [Fact]
    public void Limit_Equality_ComparesTheSentValue()
    {
        Assert.Equal((ChartZoomLimitValue)5, (ChartZoomLimitValue)5.0);
        Assert.Equal((ChartZoomLimitValue)new DateOnly(2026, 1, 5), (ChartZoomLimitValue)new DateOnly(2026, 1, 5));
        Assert.NotEqual((ChartZoomLimitValue)5, ChartZoomLimitValue.Original);
        Assert.Equal("original", ChartZoomLimitValue.Original.ToString());
        Assert.Equal("1.5", ((ChartZoomLimitValue)1.5).ToString());
    }

    [Theory]
    [InlineData(typeof(RadarChartPlugins))]
    [InlineData(typeof(PolarAreaChartPlugins))]
    [InlineData(typeof(PieChartPlugins))]
    [InlineData(typeof(DoughnutChartPlugins))]
    public void Zoom_IsNotOfferedOnRadialCharts(Type pluginsType) =>
        Assert.Null(pluginsType.GetProperty("Zoom", BindingFlags.Public | BindingFlags.Instance));

    [Theory]
    [MemberData(nameof(ZoomPluginTypes))]
    public void Zoom_IsOfferedOnCartesianCharts(Type pluginsType) =>
        Assert.Equal(typeof(ChartPluginsZoom), pluginsType.GetProperty("Zoom")?.PropertyType);

    #endregion

    #endregion

    #region Properties, Indexers

    private static Dictionary<string, ChartZoomLimitValue> Limits => new()
    {
        ["number"] = 12.5,
        ["integer"] = 3,
        ["original"] = ChartZoomLimitValue.Original,
        ["dateOnly"] = new DateOnly(2026, 1, 5),
        ["wallClock"] = new DateTime(2026, 1, 5, 9, 0, 0, DateTimeKind.Unspecified),
        ["utc"] = new DateTime(2026, 1, 5, 9, 0, 0, DateTimeKind.Utc),
        ["offset"] = new DateTimeOffset(2026, 1, 5, 9, 0, 0, TimeSpan.FromHours(5.5))
    };

    public static TheoryData<string, string> LimitCases => new()
    {
        { "number", "12.5" },
        { "integer", "3" },
        { "original", "\"original\"" },
        { "dateOnly", "\"2026-01-05\"" },
        { "wallClock", "\"2026-01-05T09:00:00.000\"" },
        { "utc", "\"2026-01-05T09:00:00.000Z\"" },
        { "offset", "\"2026-01-05T03:30:00.000Z\"" }
    };

    public static TheoryData<Type> ZoomPluginTypes => new(typeof(BarChartPlugins), typeof(BubbleChartPlugins), typeof(LineChartPlugins), typeof(ScatterChartPlugins));

    #endregion
}
