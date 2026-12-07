namespace BlazorExpress.ChartJS;

/// <summary>
/// A doughnut label annotation, sent with <c>type: "doughnutLabel"</c>: text in the centre of a doughnut chart, such as a total.
/// It sizes its text to the doughnut's inner radius, so it is offered on doughnut charts only.
/// <para>
/// See <see href="https://www.chartjs.org/chartjs-plugin-annotation/latest/guide/types/doughnutLabel.html" /> for more information.
/// </para>
/// </summary>
public sealed class ChartDoughnutLabelAnnotation
{
    #region Properties, Indexers

    /// <summary>
    /// Gets or sets a value indicating whether the text shrinks to fit inside the doughnut hole.
    /// <para>
    /// Default value is <see langword="null" /> (the plugin uses true).
    /// </para>
    /// </summary>
    [AddedVersion("2.1.0")]
    [DefaultValue(null)]
    [Description("Gets or sets a value indicating whether the text shrinks to fit inside the doughnut hole.")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [ParameterTypeName("bool?")]
    public bool? AutoFit { get; set; }

    /// <summary>
    /// Gets or sets a value indicating whether the text is hidden when it cannot fit inside the doughnut hole.
    /// <para>
    /// Default value is <see langword="null" /> (the plugin uses true).
    /// </para>
    /// </summary>
    [AddedVersion("2.1.0")]
    [DefaultValue(null)]
    [Description("Gets or sets a value indicating whether the text is hidden when it cannot fit inside the doughnut hole.")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [ParameterTypeName("bool?")]
    public bool? AutoHide { get; set; }

    /// <summary>
    /// Gets or sets the fill color.
    /// <para>
    /// Default value is <see langword="null" />.
    /// </para>
    /// </summary>
    [AddedVersion("2.1.0")]
    [DefaultValue(null)]
    [Description("Gets or sets the fill color.")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [ParameterTypeName("string?")]
    public string? BackgroundColor { get; set; }

    /// <summary>
    /// Gets or sets the border color of the background.
    /// <para>
    /// Default value is <see langword="null" />.
    /// </para>
    /// </summary>
    [AddedVersion("2.1.0")]
    [DefaultValue(null)]
    [Description("Gets or sets the border color of the background.")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [ParameterTypeName("string?")]
    public string? BorderColor { get; set; }

    /// <summary>
    /// Gets or sets the border width of the background, in pixels.
    /// <para>
    /// Default value is <see langword="null" /> (the plugin uses 0).
    /// </para>
    /// </summary>
    [AddedVersion("2.1.0")]
    [DefaultValue(null)]
    [Description("Gets or sets the border width of the background, in pixels.")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [ParameterTypeName("double?")]
    public double? BorderWidth { get; set; }

    /// <summary>
    /// Gets or sets the registered JavaScript function called when the annotation is clicked, as (context, event) =&gt; void. It runs as well as the OnAnnotationClick event of the chart component.
    /// <para>
    /// Default value is <see langword="null" />.
    /// </para>
    /// </summary>
    [AddedVersion("2.1.0")]
    [DefaultValue(null)]
    [Description("Gets or sets the registered JavaScript function called when the annotation is clicked, as (context, event) => void. It runs as well as the OnAnnotationClick event of the chart component.")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [ParameterTypeName("ChartFunction?")]
    public ChartFunction? Click { get; set; }

    /// <summary>
    /// Gets or sets the text colors, one per line; the last color is used for any further lines.
    /// <para>
    /// Default value is <see langword="null" />.
    /// </para>
    /// </summary>
    [AddedVersion("2.1.0")]
    [DefaultValue(null)]
    [Description("Gets or sets the text colors, one per line; the last color is used for any further lines.")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [ParameterTypeName("List<string>?")]
    public List<string>? Color { get; set; }

    /// <summary>
    /// Gets or sets the text; each item is one line.
    /// <para>
    /// Default value is <see langword="null" />.
    /// </para>
    /// </summary>
    [AddedVersion("2.1.0")]
    [DefaultValue(null)]
    [Description("Gets or sets the text; each item is one line.")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [ParameterTypeName("List<string>?")]
    public List<string>? Content { get; set; }

    /// <summary>
    /// Gets or sets a value indicating whether the label is drawn.
    /// <para>
    /// Default value is <see langword="null" /> (the plugin uses true).
    /// </para>
    /// </summary>
    [AddedVersion("2.1.0")]
    [DefaultValue(null)]
    [Description("Gets or sets a value indicating whether the label is drawn.")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [ParameterTypeName("bool?")]
    public bool? Display { get; set; }

    /// <summary>
    /// Gets or sets when the annotation is drawn, relative to the chart.
    /// <para>
    /// Default value is <see langword="null" />.
    /// </para>
    /// </summary>
    [AddedVersion("2.1.0")]
    [DefaultValue(null)]
    [Description("Gets or sets when the annotation is drawn, relative to the chart.")]
    [JsonConverter(typeof(CamelCaseEnumConverter<ChartDrawTime>))]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [ParameterTypeName("ChartDrawTime?")]
    public ChartDrawTime? DrawTime { get; set; }

    /// <summary>
    /// Gets or sets the registered JavaScript function called when the pointer enters the annotation, as (context, event) =&gt; void. It runs as well as the OnAnnotationEnter event of the chart component.
    /// <para>
    /// Default value is <see langword="null" />.
    /// </para>
    /// </summary>
    [AddedVersion("2.1.0")]
    [DefaultValue(null)]
    [Description("Gets or sets the registered JavaScript function called when the pointer enters the annotation, as (context, event) => void. It runs as well as the OnAnnotationEnter event of the chart component.")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [ParameterTypeName("ChartFunction?")]
    public ChartFunction? Enter { get; set; }

    /// <summary>
    /// Gets or sets the fonts, one per line; the last font is used for any further lines.
    /// <para>
    /// Default value is <see langword="null" />.
    /// </para>
    /// </summary>
    [AddedVersion("2.1.0")]
    [DefaultValue(null)]
    [Description("Gets or sets the fonts, one per line; the last font is used for any further lines.")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [ParameterTypeName("List<ChartAnnotationFont>?")]
    public List<ChartAnnotationFont>? Font { get; set; }

    /// <summary>
    /// Gets or sets the registered JavaScript function called when the pointer leaves the annotation, as (context, event) =&gt; void. It runs as well as the OnAnnotationLeave event of the chart component.
    /// <para>
    /// Default value is <see langword="null" />.
    /// </para>
    /// </summary>
    [AddedVersion("2.1.0")]
    [DefaultValue(null)]
    [Description("Gets or sets the registered JavaScript function called when the pointer leaves the annotation, as (context, event) => void. It runs as well as the OnAnnotationLeave event of the chart component.")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [ParameterTypeName("ChartFunction?")]
    public ChartFunction? Leave { get; set; }

    /// <summary>
    /// Gets or sets the space between the text and the doughnut's inner edge, in pixels.
    /// <para>
    /// Default value is <see langword="null" /> (the plugin uses 1).
    /// </para>
    /// </summary>
    [AddedVersion("2.1.0")]
    [DefaultValue(null)]
    [Description("Gets or sets the space between the text and the doughnut's inner edge, in pixels.")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [ParameterTypeName("double?")]
    public double? Spacing { get; set; }

    /// <summary>
    /// Gets or sets the alignment of the lines of text: start, center, end, left or right.
    /// <para>
    /// Default value is <see langword="null" /> (the plugin uses "center").
    /// </para>
    /// </summary>
    [AddedVersion("2.1.0")]
    [DefaultValue(null)]
    [Description("Gets or sets the alignment of the lines of text: start, center, end, left or right.")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [ParameterTypeName("string?")]
    public string? TextAlign { get; set; }

    /// <summary>
    /// Gets the annotation type sent to the plugin.
    /// </summary>
    [JsonInclude]
    [JsonPropertyName("type")]
    internal string Type => "doughnutLabel";

    #endregion
}
