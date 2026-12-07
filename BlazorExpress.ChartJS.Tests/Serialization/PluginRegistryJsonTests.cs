using BlazorExpress.ChartJS.Tests.Infrastructure;

namespace BlazorExpress.ChartJS.Tests.Serialization;

/// <summary>
/// Options of plugins the app registered by name reach Chart.js as <c>options.plugins.&lt;id&gt;</c> (rule PLUGIN-001, work item 26120801 AC-10),
/// and charts that set none send the same plugins JSON as before (AC-12).
/// </summary>
public class PluginRegistryJsonTests
{
    #region Methods

    #region Public Methods

    [Fact]
    public void Custom_EntriesAreSentAsPluginOptions()
    {
        var plugins = new LineChartPlugins
        {
            Custom = new Dictionary<string, object>
            {
                ["chartAreaBackground"] = new { Color = "#ffffff" },
                ["dragData"] = new { Round = 1, ShowTooltip = true }
            }
        };

        var json = ChartTestData.Serialize(plugins);

        Assert.Equal("#ffffff", json.GetProperty("chartAreaBackground").GetProperty("color").GetString());
        Assert.Equal(1, json.GetProperty("dragData").GetProperty("round").GetInt32());
        Assert.True(json.GetProperty("dragData").GetProperty("showTooltip").GetBoolean());
        Assert.False(json.TryGetProperty("custom", out _));
    }

    [Fact]
    public void Custom_KeepsThePluginIdAsWritten() =>
        Assert.True(ChartTestData.Serialize(new BarChartPlugins { Custom = new() { ["MyPlugin"] = true } }).TryGetProperty("MyPlugin", out _));

    [Theory]
    [MemberData(nameof(PluginTypes))]
    public void Custom_WhenUnset_SendsNoExtraKeys(Type pluginsType)
    {
        var json = ChartTestData.Serialize(Activator.CreateInstance(pluginsType));
        var expected = pluginsType.GetProperties()
            .Where(p => p.Name != nameof(ChartPlugins.Custom))
            .Select(p => JsonNamingPolicy.CamelCase.ConvertName(p.Name))
            .ToHashSet();

        Assert.All(json.EnumerateObject(), property => Assert.Contains(property.Name, expected));
        Assert.False(json.TryGetProperty("custom", out _));
    }

    #endregion

    #endregion

    #region Properties, Indexers

    public static TheoryData<Type> PluginTypes => new(
        typeof(BarChartPlugins), typeof(BubbleChartPlugins), typeof(DoughnutChartPlugins), typeof(LineChartPlugins),
        typeof(PieChartPlugins), typeof(PolarAreaChartPlugins), typeof(RadarChartPlugins), typeof(ScatterChartPlugins));

    #endregion
}
