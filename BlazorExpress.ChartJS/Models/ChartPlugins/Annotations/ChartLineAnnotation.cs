namespace BlazorExpress.ChartJS;

/// <summary>
/// A line annotation, sent with <c>type: "line"</c>: a reference line such as a target, an average or today's date.
/// Set <see cref="ScaleID" /> and <see cref="Value" /> for a line across the chart, or the edge positions for a line between two points.
/// <para>
/// See <see href="https://www.chartjs.org/chartjs-plugin-annotation/latest/guide/types/line.html" /> for more information.
/// </para>
/// </summary>
public class ChartLineAnnotation : ChartAnnotation
{
    #region Properties, Indexers

    /// <summary>
    /// Gets or sets the arrow heads at both ends of the line.
    /// <para>
    /// Default value is <see langword="null" />.
    /// </para>
    /// </summary>
    [AddedVersion("2.1.0")]
    [DefaultValue(null)]
    [Description("Gets or sets the arrow heads at both ends of the line.")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [ParameterTypeName("ChartAnnotationArrowHeads?")]
    public ChartAnnotationArrowHeads? ArrowHeads { get; set; }

    /// <summary>
    /// Gets or sets a value indicating whether the line is drawn as a curve.
    /// <para>
    /// Default value is <see langword="null" /> (the plugin uses false).
    /// </para>
    /// </summary>
    [AddedVersion("2.1.0")]
    [DefaultValue(null)]
    [Description("Gets or sets a value indicating whether the line is drawn as a curve.")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [ParameterTypeName("bool?")]
    public bool? Curve { get; set; }

    /// <summary>
    /// Gets or sets the value where the line ends on the scale set by ScaleID: a number, a category label or a date.
    /// <para>
    /// Default value is <see langword="null" />.
    /// </para>
    /// </summary>
    [AddedVersion("2.1.0")]
    [DefaultValue(null)]
    [Description("Gets or sets the value where the line ends on the scale set by ScaleID: a number, a category label or a date.")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [ParameterTypeName("ChartAnnotationValue?")]
    public ChartAnnotationValue? EndValue { get; set; }

    /// <summary>
    /// Gets or sets the label drawn on the annotation.
    /// <para>
    /// Default value is <see langword="null" />.
    /// </para>
    /// </summary>
    [AddedVersion("2.1.0")]
    [DefaultValue(null)]
    [Description("Gets or sets the label drawn on the annotation.")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [ParameterTypeName("ChartAnnotationLabel?")]
    public ChartAnnotationLabel? Label { get; set; }

    /// <summary>
    /// Gets or sets the id of the scale the line is drawn across, such as x for a vertical line or y for a horizontal one.
    /// <para>
    /// Default value is <see langword="null" />.
    /// </para>
    /// </summary>
    [AddedVersion("2.1.0")]
    [DefaultValue(null)]
    [Description("Gets or sets the id of the scale the line is drawn across, such as x for a vertical line or y for a horizontal one.")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("scaleID")]
    [ParameterTypeName("string?")]
    public string? ScaleID { get; set; }

    /// <summary>
    /// Gets or sets the value the line is drawn at on the scale set by ScaleID: a number, a category label or a date.
    /// <para>
    /// Default value is <see langword="null" />.
    /// </para>
    /// </summary>
    [AddedVersion("2.1.0")]
    [DefaultValue(null)]
    [Description("Gets or sets the value the line is drawn at on the scale set by ScaleID: a number, a category label or a date.")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [ParameterTypeName("ChartAnnotationValue?")]
    public ChartAnnotationValue? Value { get; set; }

    #endregion
}
