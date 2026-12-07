namespace BlazorExpress.ChartJS;

/// <summary>
/// The font of an annotation's text. Unset values keep the plugin's and Chart.js's defaults.
/// <para>
/// See <see href="https://www.chartjs.org/docs/latest/general/fonts.html" /> for more information.
/// </para>
/// </summary>
public class ChartAnnotationFont
{
    #region Properties, Indexers

    /// <summary>
    /// Gets or sets the font family.
    /// <para>
    /// Default value is <see langword="null" />.
    /// </para>
    /// </summary>
    [AddedVersion("2.1.0")]
    [DefaultValue(null)]
    [Description("Gets or sets the font family.")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [ParameterTypeName("string?")]
    public string? Family { get; set; }

    /// <summary>
    /// Gets or sets the height of one line of text, as a multiple of the font size.
    /// <para>
    /// Default value is <see langword="null" />.
    /// </para>
    /// </summary>
    [AddedVersion("2.1.0")]
    [DefaultValue(null)]
    [Description("Gets or sets the height of one line of text, as a multiple of the font size.")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [ParameterTypeName("double?")]
    public double? LineHeight { get; set; }

    /// <summary>
    /// Gets or sets the font size, in pixels.
    /// <para>
    /// Default value is <see langword="null" />.
    /// </para>
    /// </summary>
    [AddedVersion("2.1.0")]
    [DefaultValue(null)]
    [Description("Gets or sets the font size, in pixels.")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [ParameterTypeName("double?")]
    public double? Size { get; set; }

    /// <summary>
    /// Gets or sets the font style: normal, italic or oblique.
    /// <para>
    /// Default value is <see langword="null" />.
    /// </para>
    /// </summary>
    [AddedVersion("2.1.0")]
    [DefaultValue(null)]
    [Description("Gets or sets the font style: normal, italic or oblique.")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [ParameterTypeName("string?")]
    public string? Style { get; set; }

    /// <summary>
    /// Gets or sets the font weight, such as normal or bold.
    /// <para>
    /// Default value is <see langword="null" />.
    /// </para>
    /// </summary>
    [AddedVersion("2.1.0")]
    [DefaultValue(null)]
    [Description("Gets or sets the font weight, such as normal or bold.")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [ParameterTypeName("string?")]
    public string? Weight { get; set; }

    #endregion
}
