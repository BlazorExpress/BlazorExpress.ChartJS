namespace BlazorExpress.ChartJS;

/// <summary>
/// The callout line of a label annotation, which connects the label to its point.
/// <para>
/// See <see href="https://www.chartjs.org/chartjs-plugin-annotation/latest/guide/types/label.html#callout" /> for more information.
/// </para>
/// </summary>
public class ChartAnnotationCallout
{
    #region Properties, Indexers

    /// <summary>
    /// Gets or sets the color of the callout line.
    /// <para>
    /// Default value is <see langword="null" />.
    /// </para>
    /// </summary>
    [AddedVersion("2.1.0")]
    [DefaultValue(null)]
    [Description("Gets or sets the color of the callout line.")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [ParameterTypeName("string?")]
    public string? BorderColor { get; set; }

    /// <summary>
    /// Gets or sets the dash pattern of the callout line, as lengths of dashes and gaps in pixels.
    /// <para>
    /// Default value is <see langword="null" />.
    /// </para>
    /// </summary>
    [AddedVersion("2.1.0")]
    [DefaultValue(null)]
    [Description("Gets or sets the dash pattern of the callout line, as lengths of dashes and gaps in pixels.")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [ParameterTypeName("List<double>?")]
    public List<double>? BorderDash { get; set; }

    /// <summary>
    /// Gets or sets the width of the callout line, in pixels.
    /// <para>
    /// Default value is <see langword="null" /> (the plugin uses 1).
    /// </para>
    /// </summary>
    [AddedVersion("2.1.0")]
    [DefaultValue(null)]
    [Description("Gets or sets the width of the callout line, in pixels.")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [ParameterTypeName("double?")]
    public double? BorderWidth { get; set; }

    /// <summary>
    /// Gets or sets a value indicating whether the callout is drawn.
    /// <para>
    /// Default value is <see langword="null" /> (the plugin uses false).
    /// </para>
    /// </summary>
    [AddedVersion("2.1.0")]
    [DefaultValue(null)]
    [Description("Gets or sets a value indicating whether the callout is drawn.")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [ParameterTypeName("bool?")]
    public bool? Display { get; set; }

    /// <summary>
    /// Gets or sets the space between the callout and the label, in pixels.
    /// <para>
    /// Default value is <see langword="null" /> (the plugin uses 5).
    /// </para>
    /// </summary>
    [AddedVersion("2.1.0")]
    [DefaultValue(null)]
    [Description("Gets or sets the space between the callout and the label, in pixels.")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [ParameterTypeName("double?")]
    public double? Margin { get; set; }

    /// <summary>
    /// Gets or sets the side of the label the callout leaves from: left, top, right, bottom or auto.
    /// <para>
    /// Default value is <see langword="null" /> (the plugin uses "auto").
    /// </para>
    /// </summary>
    [AddedVersion("2.1.0")]
    [DefaultValue(null)]
    [Description("Gets or sets the side of the label the callout leaves from: left, top, right, bottom or auto.")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [ParameterTypeName("string?")]
    public string? Position { get; set; }

    /// <summary>
    /// Gets or sets the length of the callout's short side segment, in pixels.
    /// <para>
    /// Default value is <see langword="null" /> (the plugin uses 5).
    /// </para>
    /// </summary>
    [AddedVersion("2.1.0")]
    [DefaultValue(null)]
    [Description("Gets or sets the length of the callout's short side segment, in pixels.")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [ParameterTypeName("double?")]
    public double? Side { get; set; }

    /// <summary>
    /// Gets or sets where the callout starts along the label's side, in pixels or as a percentage such as 50%.
    /// <para>
    /// Default value is <see langword="null" /> (the plugin uses "50%").
    /// </para>
    /// </summary>
    [AddedVersion("2.1.0")]
    [DefaultValue(null)]
    [Description("Gets or sets where the callout starts along the label's side, in pixels or as a percentage such as 50%.")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [ParameterTypeName("string?")]
    public string? Start { get; set; }

    #endregion
}
