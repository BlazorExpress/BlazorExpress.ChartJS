using System.Reflection;

namespace BlazorExpress.ChartJS;

/// <summary>
/// Checks chart options for caller mistakes before they are sent to Chart.js.
/// </summary>
internal static class ChartOptionsValidator
{
    #region Methods

    #region Internal Methods

    /// <summary>
    /// Throws when an additional axis has an empty ID, or uses the ID of a dedicated axis property that is set
    /// (<c>x</c> with <see cref="Scales.X" />, <c>y</c> with <see cref="Scales.Y" />). Chart.js keys axes by ID, so the browser would
    /// silently keep only one of them. Throws too when <see cref="ChartPlugins.Custom" /> has a key that a typed plugin property writes,
    /// such as <c>tooltip</c> or <c>zoom</c>: both would be sent, and the browser would keep only the last.
    /// </summary>
    /// <exception cref="ArgumentException">An additional axis ID is empty or already used, or a <see cref="ChartPlugins.Custom" /> key is a typed plugin.</exception>
    internal static void ThrowIfInvalid(IChartOptions? chartOptions)
    {
        var plugins = chartOptions switch
        {
            BarChartOptions options => (ChartPlugins)options.Plugins,
            BubbleChartOptions options => options.Plugins,
            DoughnutChartOptions options => options.Plugins,
            LineChartOptions options => options.Plugins,
            PieChartOptions options => options.Plugins,
            PolarAreaChartOptions options => options.Plugins,
            RadarChartOptions options => options.Plugins,
            ScatterChartOptions options => options.Plugins,
            _ => null
        };

        ThrowIfCustomRepeatsTypedPlugin(plugins, nameof(chartOptions));

        var scales = chartOptions switch
        {
            BarChartOptions options => options.Scales,
            BubbleChartOptions options => options.Scales,
            LineChartOptions options => options.Scales,
            ScatterChartOptions options => options.Scales,
            _ => null
        };

        if (scales?.AdditionalAxes is null)
            return;

        foreach (var id in scales.AdditionalAxes.Keys)
        {
            if (string.IsNullOrWhiteSpace(id))
                throw new ArgumentException("An additional axis ID cannot be empty.", nameof(chartOptions));

            if (id == "x" && scales.X is not null)
                throw new ArgumentException("Axis ID 'x' is already set by Scales.X.", nameof(chartOptions));

            if (id == "y" && scales.Y is not null)
                throw new ArgumentException("Axis ID 'y' is already set by Scales.Y.", nameof(chartOptions));
        }
    }

    #endregion

    #region Private Methods

    private static void ThrowIfCustomRepeatsTypedPlugin(ChartPlugins? plugins, string paramName)
    {
        if (plugins?.Custom is not { Count: > 0 } custom)
            return;

        foreach (var property in plugins.GetType().GetProperties(BindingFlags.Public | BindingFlags.Instance))
        {
            if (property.Name == nameof(ChartPlugins.Custom) || property.GetCustomAttribute<JsonIgnoreAttribute>()?.Condition == JsonIgnoreCondition.Always)
                continue;

            var id = property.GetCustomAttribute<JsonPropertyNameAttribute>()?.Name ?? JsonNamingPolicy.CamelCase.ConvertName(property.Name);
            if (custom.ContainsKey(id))
                throw new ArgumentException($"Plugins.Custom cannot set \"{id}\": {plugins.GetType().Name}.{property.Name} sends those options. Set {property.Name} instead.", paramName);
        }
    }

    #endregion

    #endregion
}
