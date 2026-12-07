namespace BlazorExpress.ChartJS;

/// <summary>
/// The visible range of one scale after a zoom or pan. The values come from the browser.
/// </summary>
[AddedVersion("2.1.0")]
[Description("The visible range of one scale after a zoom or pan. The values come from the browser.")]
public class ChartScaleRange
{
    #region Properties, Indexers

    /// <summary>
    /// Gets or sets the largest visible value, as Chart.js holds it: a number, a category index, or milliseconds on a time scale.
    /// </summary>
    [AddedVersion("2.1.0")]
    [DefaultValue(null)]
    [Description("Gets or sets the largest visible value, as Chart.js holds it: a number, a category index, or milliseconds on a time scale.")]
    [ParameterTypeName("double?")]
    public double? Max { get; set; }

    /// <summary>
    /// Gets or sets the scale's own label text for <see cref="Max" />, such as the category label or the formatted date.
    /// </summary>
    [AddedVersion("2.1.0")]
    [DefaultValue(null)]
    [Description("Gets or sets the scale's own label text for Max, such as the category label or the formatted date.")]
    [ParameterTypeName("string?")]
    public string? MaxLabel { get; set; }

    /// <summary>
    /// Gets or sets the largest visible date on a time scale, as the wall-clock date and time the browser shows
    /// (<see cref="DateTimeKind.Unspecified" />); <see langword="null" /> on other scales.
    /// </summary>
    [AddedVersion("2.1.0")]
    [DefaultValue(null)]
    [Description("Gets or sets the largest visible date on a time scale, as the wall-clock date and time the browser shows; null on other scales.")]
    [ParameterTypeName("DateTime?")]
    public DateTime? MaxTime { get; set; }

    /// <summary>
    /// Gets or sets the smallest visible value, as Chart.js holds it: a number, a category index, or milliseconds on a time scale.
    /// </summary>
    [AddedVersion("2.1.0")]
    [DefaultValue(null)]
    [Description("Gets or sets the smallest visible value, as Chart.js holds it: a number, a category index, or milliseconds on a time scale.")]
    [ParameterTypeName("double?")]
    public double? Min { get; set; }

    /// <summary>
    /// Gets or sets the scale's own label text for <see cref="Min" />, such as the category label or the formatted date.
    /// </summary>
    [AddedVersion("2.1.0")]
    [DefaultValue(null)]
    [Description("Gets or sets the scale's own label text for Min, such as the category label or the formatted date.")]
    [ParameterTypeName("string?")]
    public string? MinLabel { get; set; }

    /// <summary>
    /// Gets or sets the smallest visible date on a time scale, as the wall-clock date and time the browser shows
    /// (<see cref="DateTimeKind.Unspecified" />); <see langword="null" /> on other scales.
    /// </summary>
    [AddedVersion("2.1.0")]
    [DefaultValue(null)]
    [Description("Gets or sets the smallest visible date on a time scale, as the wall-clock date and time the browser shows; null on other scales.")]
    [ParameterTypeName("DateTime?")]
    public DateTime? MinTime { get; set; }

    #endregion
}
