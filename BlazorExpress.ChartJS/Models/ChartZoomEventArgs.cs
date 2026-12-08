namespace BlazorExpress.ChartJS;

/// <summary>
/// Provides the visible range of every scale after a zoom or pan ends. The values come from the browser.
/// </summary>
[AddedVersion("2.1.0")]
[Description("Provides the visible range of every scale after a zoom or pan ends. The values come from the browser.")]
public class ChartZoomEventArgs
{
    #region Properties, Indexers

    /// <summary>
    /// Gets or sets the visible range of each scale, keyed by scale id (for example <c>x</c> and <c>y</c>).
    /// </summary>
    [AddedVersion("2.1.0")]
    [DefaultValue("new()")]
    [Description("Gets or sets the visible range of each scale, keyed by scale id (for example x and y).")]
    [ParameterTypeName("Dictionary<string, ChartScaleRange>")]
    public Dictionary<string, ChartScaleRange> Scales { get; set; } = new();

    /// <summary>
    /// Gets or sets the zoom level: 1 when not zoomed, above 1 when zoomed in.
    /// </summary>
    [AddedVersion("2.1.0")]
    [DefaultValue(1)]
    [Description("Gets or sets the zoom level: 1 when not zoomed, above 1 when zoomed in.")]
    public double ZoomLevel { get; set; } = 1;

    #endregion
}
