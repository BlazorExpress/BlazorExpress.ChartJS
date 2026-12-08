using System.Reflection;
using BlazorExpress.ChartJS.Tests.Infrastructure;

namespace BlazorExpress.ChartJS.Tests.Serialization;

/// <summary>
/// Locks the JSON of the chartjs-plugin-annotation options (work item 26120801 AC-02, AC-07, AC-12): annotations are a map keyed by name,
/// each sent with its <c>type</c>; positions take a number, a category label or a date by the wall-clock and instant rule; unset options send nothing.
/// </summary>
public class AnnotationOptionsJsonTests
{
    #region Methods

    #region Public Methods

    [Theory]
    [MemberData(nameof(TypeCases))]
    public void Annotation_IsSentWithItsType(string name, string expectedType)
    {
        var json = ChartTestData.Serialize(new ChartPluginsAnnotation { Annotations = new() { [name] = Annotations[name] } });

        Assert.Equal(expectedType, json.GetProperty("annotations").GetProperty(name).GetProperty("type").GetString());
    }

    [Fact]
    public void LineAnnotation_IsSentUnderThePluginNames()
    {
        var annotation = new ChartLineAnnotation
        {
            ArrowHeads = new() { Display = true, Length = 8 },
            BorderColor = "red",
            BorderDash = [6, 6],
            BorderWidth = 2,
            Click = new ChartFunction("onTargetClick"),
            DrawTime = ChartDrawTime.BeforeDatasetsDraw,
            Label = new() { Content = ["Target"], Display = true, Font = new() { Size = 14, Weight = "bold" }, Position = "end" },
            ScaleID = "y",
            Value = 120
        };

        var expected =
            "{\"type\":\"line\",\"arrowHeads\":{\"display\":true,\"length\":8}," +
            "\"label\":{\"content\":[\"Target\"],\"display\":true,\"font\":{\"size\":14,\"weight\":\"bold\"},\"position\":\"end\"}," +
            "\"scaleID\":\"y\",\"value\":120," +
            "\"borderColor\":\"red\",\"borderDash\":[6,6],\"borderWidth\":2,\"click\":{\"$chartFunction\":\"onTargetClick\"},\"drawTime\":\"beforeDatasetsDraw\"}";

        Assert.Equal(expected, ChartTestData.Serialize(new Dictionary<string, ChartAnnotation> { ["target"] = annotation }).GetProperty("target").GetRawText());
    }

    [Fact]
    public void BoxAnnotation_SendsEdgesAndScaleIds()
    {
        var json = ChartTestData.Serialize(new Dictionary<string, ChartAnnotation>
        {
            ["normal"] = new ChartBoxAnnotation { XScaleID = "x", YScaleID = "y2", YMin = 70, YMax = 140, BackgroundColor = "rgba(25,135,84,0.15)" }
        }).GetProperty("normal");

        Assert.Equal("x", json.GetProperty("xScaleID").GetString());
        Assert.Equal("y2", json.GetProperty("yScaleID").GetString());
        Assert.Equal(70, json.GetProperty("yMin").GetDouble());
        Assert.Equal(140, json.GetProperty("yMax").GetDouble());
        Assert.False(json.TryGetProperty("xMin", out _));
    }

    // chartjs-plugin-annotation has only these four interaction modes; any other name works as nearest.
    [Theory]
    [InlineData(ChartAnnotationInteractionMode.Point, "point")]
    [InlineData(ChartAnnotationInteractionMode.Nearest, "nearest")]
    [InlineData(ChartAnnotationInteractionMode.X, "x")]
    [InlineData(ChartAnnotationInteractionMode.Y, "y")]
    public void InteractionMode_IsSentAsThePluginModeName(ChartAnnotationInteractionMode mode, string expected) =>
        Assert.Equal(expected, ChartTestData.Serialize(new ChartPluginsAnnotationInteraction { Mode = mode }).GetProperty("mode").GetString());

    [Theory]
    [MemberData(nameof(ValueCases))]
    public void Value_IsSentAsNumberLabelOrDate(string name, string expected) =>
        Assert.Equal(expected, ChartTestData.Serialize(new ChartPointAnnotation { XValue = Values[name] }).GetProperty("xValue").GetRawText());

    [Fact]
    public void Value_NullLabel_Throws() =>
        Assert.Throws<ArgumentNullException>(() => { ChartAxisValue value = (string)null!; });

    [Fact]
    public void Value_Equality_ComparesTheSentValue()
    {
        Assert.Equal((ChartAxisValue)"Mar", (ChartAxisValue)"Mar");
        Assert.Equal((ChartAxisValue)2, (ChartAxisValue)2.0);
        Assert.NotEqual((ChartAxisValue)"2", (ChartAxisValue)2);
        Assert.Equal("2026-01-05", ((ChartAxisValue)new DateOnly(2026, 1, 5)).ToString());
    }

    [Fact]
    public void DoughnutLabel_IsSentWithItsTypeAndLines()
    {
        var json = ChartTestData.Serialize(new DoughnutChartPlugins
        {
            Annotation = new()
            {
                Annotations = new()
                {
                    ["total"] = new ChartDoughnutLabelAnnotation
                    {
                        Color = ["#212529", "#6c757d"],
                        Content = ["412 GB", "of 512 GB"],
                        Font = [new() { Size = 28, Weight = "bold" }, new() { Size = 14 }]
                    }
                }
            }
        }).GetProperty("annotation").GetProperty("annotations").GetProperty("total");

        Assert.Equal("doughnutLabel", json.GetProperty("type").GetString());
        Assert.Equal("[\"412 GB\",\"of 512 GB\"]", json.GetProperty("content").GetRawText());
        Assert.Equal("[{\"size\":28,\"weight\":\"bold\"},{\"size\":14}]", json.GetProperty("font").GetRawText());
        Assert.Equal("[\"#212529\",\"#6c757d\"]", json.GetProperty("color").GetRawText());
    }

    [Fact]
    public void PluginOptions_AreSentUnderThePluginNames()
    {
        var annotation = new ChartPluginsAnnotation
        {
            Clip = false,
            Click = new ChartFunction("click"),
            Common = new() { DrawTime = ChartDrawTime.AfterDraw },
            Enter = new ChartFunction("enter"),
            Interaction = new() { Axis = "x", Intersect = false, Mode = ChartAnnotationInteractionMode.Point },
            Leave = new ChartFunction("leave")
        };

        Assert.Equal(
            "{\"click\":{\"$chartFunction\":\"click\"},\"clip\":false,\"common\":{\"drawTime\":\"afterDraw\"},\"enter\":{\"$chartFunction\":\"enter\"}," +
            "\"interaction\":{\"axis\":\"x\",\"intersect\":false,\"mode\":\"point\"},\"leave\":{\"$chartFunction\":\"leave\"}}",
            ChartTestData.Serialize(annotation).GetRawText());
    }

    [Theory]
    [MemberData(nameof(AnnotationPluginTypes))]
    public void Annotation_WhenUnset_IsNotSent(Type pluginsType) =>
        Assert.False(ChartTestData.Serialize(Activator.CreateInstance(pluginsType)).TryGetProperty("annotation", out _));

    [Theory]
    [InlineData(typeof(BarChartPlugins), typeof(ChartPluginsAnnotation))]
    [InlineData(typeof(BubbleChartPlugins), typeof(ChartPluginsAnnotation))]
    [InlineData(typeof(LineChartPlugins), typeof(ChartPluginsAnnotation))]
    [InlineData(typeof(ScatterChartPlugins), typeof(ChartPluginsAnnotation))]
    [InlineData(typeof(DoughnutChartPlugins), typeof(DoughnutChartPluginsAnnotation))]
    public void Annotation_IsOfferedWithTheRightTypes(Type pluginsType, Type annotationType) =>
        Assert.Equal(annotationType, pluginsType.GetProperty("Annotation")?.PropertyType);

    [Theory]
    [InlineData(typeof(PieChartPlugins))]
    [InlineData(typeof(PolarAreaChartPlugins))]
    [InlineData(typeof(RadarChartPlugins))]
    public void Annotation_IsNotOfferedOnOtherCharts(Type pluginsType) =>
        Assert.Null(pluginsType.GetProperty("Annotation", BindingFlags.Public | BindingFlags.Instance));

    [Fact]
    public void DoughnutAnnotations_AcceptDoughnutLabelsOnly() =>
        Assert.Equal(typeof(Dictionary<string, ChartDoughnutLabelAnnotation>), typeof(DoughnutChartPluginsAnnotation).GetProperty("Annotations")?.PropertyType);

    [Fact]
    public void DoughnutLabel_IsNotACartesianAnnotation() =>
        Assert.False(typeof(ChartAnnotation).IsAssignableFrom(typeof(ChartDoughnutLabelAnnotation)));

    #endregion

    #endregion

    #region Properties, Indexers

    private static Dictionary<string, ChartAnnotation> Annotations => new()
    {
        ["box"] = new ChartBoxAnnotation(),
        ["ellipse"] = new ChartEllipseAnnotation(),
        ["label"] = new ChartLabelAnnotation(),
        ["line"] = new ChartLineAnnotation(),
        ["point"] = new ChartPointAnnotation(),
        ["polygon"] = new ChartPolygonAnnotation()
    };

    private static Dictionary<string, ChartAxisValue> Values => new()
    {
        ["number"] = 3.5,
        ["label"] = "Week 47",
        ["dateOnly"] = new DateOnly(2026, 11, 27),
        ["wallClock"] = new DateTime(2026, 11, 27, 9, 30, 0, DateTimeKind.Unspecified),
        ["utc"] = new DateTime(2026, 11, 27, 9, 30, 0, DateTimeKind.Utc),
        ["offset"] = new DateTimeOffset(2026, 11, 27, 9, 30, 0, TimeSpan.FromHours(-5))
    };

    public static TheoryData<string, string> TypeCases => new()
    {
        { "box", "box" }, { "ellipse", "ellipse" }, { "label", "label" }, { "line", "line" }, { "point", "point" }, { "polygon", "polygon" }
    };

    public static TheoryData<string, string> ValueCases => new()
    {
        { "number", "3.5" },
        { "label", "\"Week 47\"" },
        { "dateOnly", "\"2026-11-27\"" },
        { "wallClock", "\"2026-11-27T09:30:00.000\"" },
        { "utc", "\"2026-11-27T09:30:00.000Z\"" },
        { "offset", "\"2026-11-27T14:30:00.000Z\"" }
    };

    public static TheoryData<Type> AnnotationPluginTypes => new(
        typeof(BarChartPlugins), typeof(BubbleChartPlugins), typeof(DoughnutChartPlugins), typeof(LineChartPlugins), typeof(ScatterChartPlugins));

    #endregion
}
