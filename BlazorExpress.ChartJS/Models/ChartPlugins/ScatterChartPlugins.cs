namespace BlazorExpress.ChartJS;

/// <summary>
/// The plugin options of a scatter chart.
/// </summary>
public class ScatterChartPlugins : ChartPlugins
{
    #region Properties, Indexers

    /// <summary>
    /// Gets or sets the options of the chartjs-plugin-annotation plugin, sent as <c>options.plugins.annotation</c>. Add the plugin's script after Chart.js.
    /// <para>
    /// Default value is <see langword="null" /> (nothing is sent; no annotations are drawn).
    /// </para>
    /// </summary>
    [AddedVersion("2.1.0")]
    [DefaultValue(null)]
    [Description("Gets or sets the options of the chartjs-plugin-annotation plugin, sent as options.plugins.annotation. Add the plugin's script after Chart.js.")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [ParameterTypeName("ChartPluginsAnnotation?")]
    public ChartPluginsAnnotation? Annotation { get; set; }

    /// <summary>
    /// Gets or sets the default options of the chartjs-plugin-datalabels plugin, used when it is registered.
    /// <para>
    /// Default value is a new <see cref="ScatterChartDataLabels" /> instance.
    /// </para>
    /// </summary>
    [AddedVersion("1.1.0")]
    [DefaultValue("new()")]
    [Description("Gets or sets the default options of the chartjs-plugin-datalabels plugin, used when it is registered.")]
    public ScatterChartDataLabels Datalabels { get; set; } = new();

    /// <summary>
    /// Gets or sets the options of the chartjs-plugin-zoom plugin, sent as <c>options.plugins.zoom</c>. Add the plugin's script after Chart.js.
    /// <para>
    /// Default value is <see langword="null" /> (nothing is sent; zoom and pan are off).
    /// </para>
    /// </summary>
    [AddedVersion("2.1.0")]
    [DefaultValue(null)]
    [Description("Gets or sets the options of the chartjs-plugin-zoom plugin, sent as options.plugins.zoom. Add the plugin's script after Chart.js.")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [ParameterTypeName("ChartPluginsZoom?")]
    public ChartPluginsZoom? Zoom { get; set; }

    #endregion
}

/// <summary>
/// The default datalabels options of a scatter chart.
/// <para>
/// See <see href="https://chartjs-plugin-datalabels.netlify.app/guide/options.html" /> for more information.
/// </para>
/// </summary>
public class ScatterChartDataLabels
{
    #region Properties, Indexers

    /// <summary>
    /// Gets or sets the border radius of the labels, in pixels.
    /// <para>
    /// Default value is 4.
    /// </para>
    /// </summary>
    [AddedVersion("1.1.0")]
    [DefaultValue(4)]
    [Description("Gets or sets the border radius of the labels, in pixels.")]
    public double BorderRadius { get; set; } = 4;

    /// <summary>
    /// Gets or sets the text color of the labels.
    /// <para>
    /// Default value is <c>"white"</c>.
    /// </para>
    /// </summary>
    [AddedVersion("1.1.0")]
    [DefaultValue("white")]
    [Description("Gets or sets the text color of the labels.")]
    [ParameterTypeName("string?")]
    public string? Color { get; set; } = "white";

    /// <summary>
    /// Gets or sets the font of the labels.
    /// <para>
    /// Default value is a new <see cref="ScatterChartDataLabelsFont" /> instance.
    /// </para>
    /// </summary>
    [AddedVersion("1.1.0")]
    [DefaultValue("new()")]
    [Description("Gets or sets the font of the labels.")]
    public ScatterChartDataLabelsFont Font { get; set; } = new();

    /// <summary>
    /// Gets or sets the registered JavaScript function that returns the text of each label of the chart, as <c>(value, context) =&gt; string</c>.
    /// Return an array for a label of several lines, or <see langword="null" /> to hide the label. It changes the label text only;
    /// the library's datalabels background color is unaffected.
    /// <para>
    /// Default value is <see langword="null" />.
    /// </para>
    /// <see href="https://chartjs-plugin-datalabels.netlify.app/guide/formatting.html" />
    /// </summary>
    [AddedVersion("2.0.0")]
    [DefaultValue(null)]
    [Description("Gets or sets the registered JavaScript function that returns the text of each label of the chart, as (value, context) => string. It changes the label text only; the library's datalabels background color is unaffected.")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [ParameterTypeName("ChartFunction?")]
    public ChartFunction? Formatter { get; set; }

    /// <summary>
    /// Gets or sets the padding of the labels, in pixels.
    /// <para>
    /// Default value is 6.
    /// </para>
    /// </summary>
    [AddedVersion("1.1.0")]
    [DefaultValue(6)]
    [Description("Gets or sets the padding of the labels, in pixels.")]
    public double Padding { get; set; } = 6;

    #endregion
}

/// <summary>
/// The font of the scatter chart datalabels.
/// </summary>
public class ScatterChartDataLabelsFont
{
    #region Properties, Indexers

    /// <summary>
    /// Gets or sets the font weight.
    /// <para>
    /// Default value is <c>"bold"</c>.
    /// </para>
    /// </summary>
    [AddedVersion("1.1.0")]
    [DefaultValue("bold")]
    [Description("Gets or sets the font weight.")]
    [ParameterTypeName("string?")]
    public string? Weight { get; set; } = "bold";

    #endregion
}
