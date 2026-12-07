namespace BlazorExpress.ChartJS;

/// <summary>
/// The options of the chartjs-plugin-annotation plugin on a cartesian chart, sent as <c>options.plugins.annotation</c>. Add the plugin's script after Chart.js; the library does not ship it.
/// <para>
/// See <see href="https://www.chartjs.org/chartjs-plugin-annotation/latest/guide/options.html" /> for more information.
/// </para>
/// </summary>
public class ChartPluginsAnnotation
{
    #region Properties, Indexers

    /// <summary>
    /// Gets or sets the annotations, keyed by name. The name is sent to the annotation events of the chart component.
    /// <para>
    /// Default value is <see langword="null" />.
    /// </para>
    /// </summary>
    [AddedVersion("2.1.0")]
    [DefaultValue(null)]
    [Description("Gets or sets the annotations, keyed by name. The name is sent to the annotation events of the chart component.")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [ParameterTypeName("Dictionary<string, ChartAnnotation>?")]
    public Dictionary<string, ChartAnnotation>? Annotations { get; set; }

    /// <summary>
    /// Gets or sets the registered JavaScript function called when any annotation without its own click handler is clicked, as (context, event) =&gt; void. It runs as well as the OnAnnotationClick event of the chart component.
    /// <para>
    /// Default value is <see langword="null" />.
    /// </para>
    /// </summary>
    [AddedVersion("2.1.0")]
    [DefaultValue(null)]
    [Description("Gets or sets the registered JavaScript function called when any annotation without its own click handler is clicked, as (context, event) => void. It runs as well as the OnAnnotationClick event of the chart component.")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [ParameterTypeName("ChartFunction?")]
    public ChartFunction? Click { get; set; }

    /// <summary>
    /// Gets or sets a value indicating whether annotations are clipped to the chart area.
    /// <para>
    /// Default value is <see langword="null" /> (the plugin uses true).
    /// </para>
    /// </summary>
    [AddedVersion("2.1.0")]
    [DefaultValue(null)]
    [Description("Gets or sets a value indicating whether annotations are clipped to the chart area.")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [ParameterTypeName("bool?")]
    public bool? Clip { get; set; }

    /// <summary>
    /// Gets or sets the options shared by every annotation.
    /// <para>
    /// Default value is <see langword="null" />.
    /// </para>
    /// </summary>
    [AddedVersion("2.1.0")]
    [DefaultValue(null)]
    [Description("Gets or sets the options shared by every annotation.")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [ParameterTypeName("ChartPluginsAnnotationCommon?")]
    public ChartPluginsAnnotationCommon? Common { get; set; }

    /// <summary>
    /// Gets or sets the registered JavaScript function called when the pointer enters any annotation without its own enter handler, as (context, event) =&gt; void. It runs as well as the OnAnnotationEnter event of the chart component.
    /// <para>
    /// Default value is <see langword="null" />.
    /// </para>
    /// </summary>
    [AddedVersion("2.1.0")]
    [DefaultValue(null)]
    [Description("Gets or sets the registered JavaScript function called when the pointer enters any annotation without its own enter handler, as (context, event) => void. It runs as well as the OnAnnotationEnter event of the chart component.")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [ParameterTypeName("ChartFunction?")]
    public ChartFunction? Enter { get; set; }

    /// <summary>
    /// Gets or sets how the pointer finds annotations for click, enter and leave.
    /// <para>
    /// Default value is <see langword="null" />.
    /// </para>
    /// </summary>
    [AddedVersion("2.1.0")]
    [DefaultValue(null)]
    [Description("Gets or sets how the pointer finds annotations for click, enter and leave.")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [ParameterTypeName("ChartPluginsAnnotationInteraction?")]
    public ChartPluginsAnnotationInteraction? Interaction { get; set; }

    /// <summary>
    /// Gets or sets the registered JavaScript function called when the pointer leaves any annotation without its own leave handler, as (context, event) =&gt; void. It runs as well as the OnAnnotationLeave event of the chart component.
    /// <para>
    /// Default value is <see langword="null" />.
    /// </para>
    /// </summary>
    [AddedVersion("2.1.0")]
    [DefaultValue(null)]
    [Description("Gets or sets the registered JavaScript function called when the pointer leaves any annotation without its own leave handler, as (context, event) => void. It runs as well as the OnAnnotationLeave event of the chart component.")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [ParameterTypeName("ChartFunction?")]
    public ChartFunction? Leave { get; set; }

    #endregion
}

/// <summary>
/// The options shared by every annotation of a chart.
/// <para>
/// See <see href="https://www.chartjs.org/chartjs-plugin-annotation/latest/guide/options.html#common" /> for more information.
/// </para>
/// </summary>
public class ChartPluginsAnnotationCommon
{
    #region Properties, Indexers

    /// <summary>
    /// Gets or sets when annotations are drawn, relative to the chart, unless an annotation sets its own.
    /// <para>
    /// Default value is <see langword="null" /> (the plugin uses "afterDatasetsDraw").
    /// </para>
    /// </summary>
    [AddedVersion("2.1.0")]
    [DefaultValue(null)]
    [Description("Gets or sets when annotations are drawn, relative to the chart, unless an annotation sets its own.")]
    [JsonConverter(typeof(CamelCaseEnumConverter<ChartDrawTime>))]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [ParameterTypeName("ChartDrawTime?")]
    public ChartDrawTime? DrawTime { get; set; }

    #endregion
}

/// <summary>
/// How the pointer finds annotations for click, enter and leave.
/// <para>
/// See <see href="https://www.chartjs.org/chartjs-plugin-annotation/latest/guide/options.html#interaction" /> for more information.
/// </para>
/// </summary>
public class ChartPluginsAnnotationInteraction
{
    #region Properties, Indexers

    /// <summary>
    /// Gets or sets the directions used to measure distance in nearest mode: x, y, xy or r.
    /// <para>
    /// Default value is <see langword="null" />.
    /// </para>
    /// </summary>
    [AddedVersion("2.1.0")]
    [DefaultValue(null)]
    [Description("Gets or sets the directions used to measure distance in nearest mode: x, y, xy or r.")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [ParameterTypeName("string?")]
    public string? Axis { get; set; }

    /// <summary>
    /// Gets or sets a value indicating whether an annotation is found only when the pointer is over it.
    /// <para>
    /// Default value is <see langword="null" />.
    /// </para>
    /// </summary>
    [AddedVersion("2.1.0")]
    [DefaultValue(null)]
    [Description("Gets or sets a value indicating whether an annotation is found only when the pointer is over it.")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [ParameterTypeName("bool?")]
    public bool? Intersect { get; set; }

    /// <summary>
    /// Gets or sets how the annotations under the pointer are found: point, nearest, x or y. The plugin's default is nearest.
    /// <para>
    /// Default value is <see langword="null" />.
    /// </para>
    /// </summary>
    [AddedVersion("2.1.0")]
    [DefaultValue(null)]
    [Description("Gets or sets how the annotations under the pointer are found: point, nearest, x or y.")]
    [JsonConverter(typeof(CamelCaseEnumConverter<ChartAnnotationInteractionMode>))]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [ParameterTypeName("ChartAnnotationInteractionMode?")]
    public ChartAnnotationInteractionMode? Mode { get; set; }

    #endregion
}

/// <summary>
/// The options of the chartjs-plugin-annotation plugin on a doughnut chart, sent as <c>options.plugins.annotation</c>. A doughnut chart takes doughnut label annotations only.
/// <para>
/// See <see href="https://www.chartjs.org/chartjs-plugin-annotation/latest/guide/types/doughnutLabel.html" /> for more information.
/// </para>
/// </summary>
public class DoughnutChartPluginsAnnotation
{
    #region Properties, Indexers

    /// <summary>
    /// Gets or sets the doughnut label annotations, keyed by name. The name is sent to the annotation events of the chart component.
    /// <para>
    /// Default value is <see langword="null" />.
    /// </para>
    /// </summary>
    [AddedVersion("2.1.0")]
    [DefaultValue(null)]
    [Description("Gets or sets the doughnut label annotations, keyed by name. The name is sent to the annotation events of the chart component.")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [ParameterTypeName("Dictionary<string, ChartDoughnutLabelAnnotation>?")]
    public Dictionary<string, ChartDoughnutLabelAnnotation>? Annotations { get; set; }

    /// <summary>
    /// Gets or sets the registered JavaScript function called when any annotation without its own click handler is clicked, as (context, event) =&gt; void. It runs as well as the OnAnnotationClick event of the chart component.
    /// <para>
    /// Default value is <see langword="null" />.
    /// </para>
    /// </summary>
    [AddedVersion("2.1.0")]
    [DefaultValue(null)]
    [Description("Gets or sets the registered JavaScript function called when any annotation without its own click handler is clicked, as (context, event) => void. It runs as well as the OnAnnotationClick event of the chart component.")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [ParameterTypeName("ChartFunction?")]
    public ChartFunction? Click { get; set; }

    /// <summary>
    /// Gets or sets a value indicating whether annotations are clipped to the chart area.
    /// <para>
    /// Default value is <see langword="null" /> (the plugin uses true).
    /// </para>
    /// </summary>
    [AddedVersion("2.1.0")]
    [DefaultValue(null)]
    [Description("Gets or sets a value indicating whether annotations are clipped to the chart area.")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [ParameterTypeName("bool?")]
    public bool? Clip { get; set; }

    /// <summary>
    /// Gets or sets the options shared by every annotation.
    /// <para>
    /// Default value is <see langword="null" />.
    /// </para>
    /// </summary>
    [AddedVersion("2.1.0")]
    [DefaultValue(null)]
    [Description("Gets or sets the options shared by every annotation.")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [ParameterTypeName("ChartPluginsAnnotationCommon?")]
    public ChartPluginsAnnotationCommon? Common { get; set; }

    /// <summary>
    /// Gets or sets the registered JavaScript function called when the pointer enters any annotation without its own enter handler, as (context, event) =&gt; void. It runs as well as the OnAnnotationEnter event of the chart component.
    /// <para>
    /// Default value is <see langword="null" />.
    /// </para>
    /// </summary>
    [AddedVersion("2.1.0")]
    [DefaultValue(null)]
    [Description("Gets or sets the registered JavaScript function called when the pointer enters any annotation without its own enter handler, as (context, event) => void. It runs as well as the OnAnnotationEnter event of the chart component.")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [ParameterTypeName("ChartFunction?")]
    public ChartFunction? Enter { get; set; }

    /// <summary>
    /// Gets or sets how the pointer finds annotations for click, enter and leave.
    /// <para>
    /// Default value is <see langword="null" />.
    /// </para>
    /// </summary>
    [AddedVersion("2.1.0")]
    [DefaultValue(null)]
    [Description("Gets or sets how the pointer finds annotations for click, enter and leave.")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [ParameterTypeName("ChartPluginsAnnotationInteraction?")]
    public ChartPluginsAnnotationInteraction? Interaction { get; set; }

    /// <summary>
    /// Gets or sets the registered JavaScript function called when the pointer leaves any annotation without its own leave handler, as (context, event) =&gt; void. It runs as well as the OnAnnotationLeave event of the chart component.
    /// <para>
    /// Default value is <see langword="null" />.
    /// </para>
    /// </summary>
    [AddedVersion("2.1.0")]
    [DefaultValue(null)]
    [Description("Gets or sets the registered JavaScript function called when the pointer leaves any annotation without its own leave handler, as (context, event) => void. It runs as well as the OnAnnotationLeave event of the chart component.")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [ParameterTypeName("ChartFunction?")]
    public ChartFunction? Leave { get; set; }

    #endregion
}
