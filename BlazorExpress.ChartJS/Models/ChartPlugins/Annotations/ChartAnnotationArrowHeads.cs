namespace BlazorExpress.ChartJS;

/// <summary>
/// The arrow heads at both ends of a line annotation.
/// <para>
/// See <see href="https://www.chartjs.org/chartjs-plugin-annotation/latest/guide/types/line.html#arrow-heads" /> for more information.
/// </para>
/// </summary>
public class ChartAnnotationArrowHeads
{
    #region Properties, Indexers

    /// <summary>
    /// Gets or sets the fill color of the arrow heads, used when Fill is true.
    /// <para>
    /// Default value is <see langword="null" />.
    /// </para>
    /// </summary>
    [AddedVersion("2.1.0")]
    [DefaultValue(null)]
    [Description("Gets or sets the fill color of the arrow heads, used when Fill is true.")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [ParameterTypeName("string?")]
    public string? BackgroundColor { get; set; }

    /// <summary>
    /// Gets or sets the color of the arrow heads.
    /// <para>
    /// Default value is <see langword="null" />.
    /// </para>
    /// </summary>
    [AddedVersion("2.1.0")]
    [DefaultValue(null)]
    [Description("Gets or sets the color of the arrow heads.")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [ParameterTypeName("string?")]
    public string? BorderColor { get; set; }

    /// <summary>
    /// Gets or sets a value indicating whether the arrow heads are drawn.
    /// <para>
    /// Default value is <see langword="null" /> (the plugin uses false).
    /// </para>
    /// </summary>
    [AddedVersion("2.1.0")]
    [DefaultValue(null)]
    [Description("Gets or sets a value indicating whether the arrow heads are drawn.")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [ParameterTypeName("bool?")]
    public bool? Display { get; set; }

    /// <summary>
    /// Gets or sets a value indicating whether the arrow heads are filled.
    /// <para>
    /// Default value is <see langword="null" /> (the plugin uses false).
    /// </para>
    /// </summary>
    [AddedVersion("2.1.0")]
    [DefaultValue(null)]
    [Description("Gets or sets a value indicating whether the arrow heads are filled.")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [ParameterTypeName("bool?")]
    public bool? Fill { get; set; }

    /// <summary>
    /// Gets or sets the length of the arrow heads, in pixels.
    /// <para>
    /// Default value is <see langword="null" /> (the plugin uses 12).
    /// </para>
    /// </summary>
    [AddedVersion("2.1.0")]
    [DefaultValue(null)]
    [Description("Gets or sets the length of the arrow heads, in pixels.")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [ParameterTypeName("double?")]
    public double? Length { get; set; }

    /// <summary>
    /// Gets or sets the width of the arrow heads, in pixels.
    /// <para>
    /// Default value is <see langword="null" /> (the plugin uses 6).
    /// </para>
    /// </summary>
    [AddedVersion("2.1.0")]
    [DefaultValue(null)]
    [Description("Gets or sets the width of the arrow heads, in pixels.")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [ParameterTypeName("double?")]
    public double? Width { get; set; }

    #endregion
}
