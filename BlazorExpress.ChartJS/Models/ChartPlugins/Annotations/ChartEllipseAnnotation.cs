namespace BlazorExpress.ChartJS;

/// <summary>
/// An ellipse annotation, sent with <c>type: "ellipse"</c>: an ellipse inside the box set by the edge positions, such as a cluster outline.
/// <para>
/// See <see href="https://www.chartjs.org/chartjs-plugin-annotation/latest/guide/types/ellipse.html" /> for more information.
/// </para>
/// </summary>
public sealed class ChartEllipseAnnotation : ChartAnnotation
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
