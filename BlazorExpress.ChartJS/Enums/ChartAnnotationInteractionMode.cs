namespace BlazorExpress.ChartJS;

/// <summary>
/// How chartjs-plugin-annotation finds the annotations under the pointer for its events, sent as <c>"point"</c>, <c>"nearest"</c>, <c>"x"</c> or <c>"y"</c>.
/// The plugin has only these modes: any other value works as <see cref="Nearest" />.
/// <para>
/// See <see href="https://www.chartjs.org/chartjs-plugin-annotation/latest/guide/options.html#interaction" /> for more information.
/// </para>
/// </summary>
public enum ChartAnnotationInteractionMode
{
    /// <summary>
    /// Every annotation the pointer is over, sent as <c>"point"</c>.
    /// </summary>
    Point,

    /// <summary>
    /// The annotation nearest the pointer, sent as <c>"nearest"</c>. This is the plugin's default.
    /// </summary>
    Nearest,

    /// <summary>
    /// The annotations at the pointer's x position, sent as <c>"x"</c>.
    /// </summary>
    X,

    /// <summary>
    /// The annotations at the pointer's y position, sent as <c>"y"</c>.
    /// </summary>
    Y
}
