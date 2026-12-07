namespace BlazorExpress.ChartJS;

/// <summary>
/// A key that must be held for a chartjs-plugin-zoom gesture, sent as <c>"ctrl"</c>, <c>"alt"</c>, <c>"shift"</c> or <c>"meta"</c>.
/// <para>
/// See <see href="https://www.chartjs.org/chartjs-plugin-zoom/latest/guide/options.html" /> for more information.
/// </para>
/// </summary>
public enum ChartModifierKey
{
    /// <summary>
    /// The Ctrl key, sent as <c>"ctrl"</c>.
    /// </summary>
    Ctrl,

    /// <summary>
    /// The Alt key (Option on a Mac), sent as <c>"alt"</c>.
    /// </summary>
    Alt,

    /// <summary>
    /// The Shift key, sent as <c>"shift"</c>.
    /// </summary>
    Shift,

    /// <summary>
    /// The Meta key (Command on a Mac, Windows key on Windows), sent as <c>"meta"</c>.
    /// </summary>
    Meta
}
