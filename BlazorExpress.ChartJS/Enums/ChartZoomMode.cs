namespace BlazorExpress.ChartJS;

/// <summary>
/// The directions chartjs-plugin-zoom zooms or pans in, sent as <c>"x"</c>, <c>"y"</c> or <c>"xy"</c>.
/// <para>
/// See <see href="https://www.chartjs.org/chartjs-plugin-zoom/latest/guide/options.html" /> for more information.
/// </para>
/// </summary>
public enum ChartZoomMode
{
    /// <summary>
    /// Horizontal only, sent as <c>"x"</c>.
    /// </summary>
    X,

    /// <summary>
    /// Vertical only, sent as <c>"y"</c>.
    /// </summary>
    Y,

    /// <summary>
    /// Both directions, sent as <c>"xy"</c>.
    /// </summary>
    XY
}
