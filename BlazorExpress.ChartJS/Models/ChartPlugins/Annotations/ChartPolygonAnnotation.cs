namespace BlazorExpress.ChartJS;

/// <summary>
/// A polygon annotation, sent with <c>type: "polygon"</c>: a regular polygon at a value, such as a triangle marker.
/// <para>
/// See <see href="https://www.chartjs.org/chartjs-plugin-annotation/latest/guide/types/polygon.html" /> for more information.
/// </para>
/// </summary>
public class ChartPolygonAnnotation : ChartAnnotation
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
    /// Gets or sets the cap style of the border: butt, round or square.
    /// <para>
    /// Default value is <see langword="null" /> (the plugin uses "butt").
    /// </para>
    /// </summary>
    [AddedVersion("2.1.0")]
    [DefaultValue(null)]
    [Description("Gets or sets the cap style of the border: butt, round or square.")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [ParameterTypeName("string?")]
    public string? BorderCapStyle { get; set; }

    /// <summary>
    /// Gets or sets the join style of the border: miter, round or bevel.
    /// <para>
    /// Default value is <see langword="null" /> (the plugin uses "miter").
    /// </para>
    /// </summary>
    [AddedVersion("2.1.0")]
    [DefaultValue(null)]
    [Description("Gets or sets the join style of the border: miter, round or bevel.")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [ParameterTypeName("string?")]
    public string? BorderJoinStyle { get; set; }

    /// <summary>
    /// Gets or sets the radius of the polygon, in pixels.
    /// <para>
    /// Default value is <see langword="null" /> (the plugin uses 10).
    /// </para>
    /// </summary>
    [AddedVersion("2.1.0")]
    [DefaultValue(null)]
    [Description("Gets or sets the radius of the polygon, in pixels.")]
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
    /// Gets or sets the number of sides.
    /// <para>
    /// Default value is <see langword="null" /> (the plugin uses 3).
    /// </para>
    /// </summary>
    [AddedVersion("2.1.0")]
    [DefaultValue(null)]
    [Description("Gets or sets the number of sides.")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [ParameterTypeName("int?")]
    public int? Sides { get; set; }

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
