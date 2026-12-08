namespace BlazorExpress.ChartJS;

/// <summary>
/// A box annotation, sent with <c>type: "box"</c>: a rectangle such as a normal range band or a highlighted period.
/// <para>
/// See <see href="https://www.chartjs.org/chartjs-plugin-annotation/latest/guide/types/box.html" /> for more information.
/// </para>
/// </summary>
public sealed class ChartBoxAnnotation : ChartAnnotation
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
    /// Gets or sets the corner radius, in pixels.
    /// <para>
    /// Default value is <see langword="null" /> (the plugin uses 0).
    /// </para>
    /// </summary>
    [AddedVersion("2.1.0")]
    [DefaultValue(null)]
    [Description("Gets or sets the corner radius, in pixels.")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [ParameterTypeName("double?")]
    public double? BorderRadius { get; set; }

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

    #endregion
}
