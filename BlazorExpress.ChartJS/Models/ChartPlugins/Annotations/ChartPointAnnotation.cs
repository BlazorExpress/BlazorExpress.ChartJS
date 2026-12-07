namespace BlazorExpress.ChartJS;

/// <summary>
/// A point annotation, sent with <c>type: "point"</c>: a marker at a value, such as an event on a timeline.
/// <para>
/// See <see href="https://www.chartjs.org/chartjs-plugin-annotation/latest/guide/types/point.html" /> for more information.
/// </para>
/// </summary>
public class ChartPointAnnotation : ChartAnnotation
{
    #region Properties, Indexers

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
    /// Gets or sets the color of the fill's shadow.
    /// <para>
    /// Default value is <see langword="null" /> (the plugin uses "transparent").
    /// </para>
    /// </summary>
    [AddedVersion("2.1.0")]
    [DefaultValue(null)]
    [Description("Gets or sets the color of the fill's shadow.")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [ParameterTypeName("string?")]
    public string? BackgroundShadowColor { get; set; }

    /// <summary>
    /// Gets or sets the marker shape, such as circle, rect, triangle or star.
    /// <para>
    /// Default value is <see langword="null" /> (the plugin uses "circle").
    /// </para>
    /// </summary>
    [AddedVersion("2.1.0")]
    [DefaultValue(null)]
    [Description("Gets or sets the marker shape, such as circle, rect, triangle or star.")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [ParameterTypeName("string?")]
    public string? PointStyle { get; set; }

    /// <summary>
    /// Gets or sets the marker radius, in pixels.
    /// <para>
    /// Default value is <see langword="null" /> (the plugin uses 10).
    /// </para>
    /// </summary>
    [AddedVersion("2.1.0")]
    [DefaultValue(null)]
    [Description("Gets or sets the marker radius, in pixels.")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [ParameterTypeName("double?")]
    public double? Radius { get; set; }

    /// <summary>
    /// Gets or sets the rotation, in degrees.
    /// <para>
    /// Default value is <see langword="null" /> (the plugin uses 0).
    /// </para>
    /// </summary>
    [AddedVersion("2.1.0")]
    [DefaultValue(null)]
    [Description("Gets or sets the rotation, in degrees.")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [ParameterTypeName("double?")]
    public double? Rotation { get; set; }

    /// <summary>
    /// Gets or sets the horizontal offset from the position, in pixels.
    /// <para>
    /// Default value is <see langword="null" /> (the plugin uses 0).
    /// </para>
    /// </summary>
    [AddedVersion("2.1.0")]
    [DefaultValue(null)]
    [Description("Gets or sets the horizontal offset from the position, in pixels.")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [ParameterTypeName("double?")]
    public double? XAdjust { get; set; }

    /// <summary>
    /// Gets or sets the position on the x axis: a number, a category label or a date.
    /// <para>
    /// Default value is <see langword="null" />.
    /// </para>
    /// </summary>
    [AddedVersion("2.1.0")]
    [DefaultValue(null)]
    [Description("Gets or sets the position on the x axis: a number, a category label or a date.")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [ParameterTypeName("ChartAnnotationValue?")]
    public ChartAnnotationValue? XValue { get; set; }

    /// <summary>
    /// Gets or sets the vertical offset from the position, in pixels.
    /// <para>
    /// Default value is <see langword="null" /> (the plugin uses 0).
    /// </para>
    /// </summary>
    [AddedVersion("2.1.0")]
    [DefaultValue(null)]
    [Description("Gets or sets the vertical offset from the position, in pixels.")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [ParameterTypeName("double?")]
    public double? YAdjust { get; set; }

    /// <summary>
    /// Gets or sets the position on the y axis: a number, a category label or a date.
    /// <para>
    /// Default value is <see langword="null" />.
    /// </para>
    /// </summary>
    [AddedVersion("2.1.0")]
    [DefaultValue(null)]
    [Description("Gets or sets the position on the y axis: a number, a category label or a date.")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [ParameterTypeName("ChartAnnotationValue?")]
    public ChartAnnotationValue? YValue { get; set; }

    #endregion
}
