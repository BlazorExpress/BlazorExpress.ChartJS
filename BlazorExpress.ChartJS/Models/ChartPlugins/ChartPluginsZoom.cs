namespace BlazorExpress.ChartJS;

/// <summary>
/// The options of the chartjs-plugin-zoom plugin, sent as <c>options.plugins.zoom</c>. Add the plugin's script after Chart.js; the library does not ship it.
/// <para>
/// See <see href="https://www.chartjs.org/chartjs-plugin-zoom/latest/guide/options.html" /> for more information.
/// </para>
/// </summary>
public class ChartPluginsZoom
{
    #region Properties, Indexers

    /// <summary>
    /// Gets or sets the limits of zooming and panning, keyed by scale id (for example x or y).
    /// <para>
    /// Default value is <see langword="null" />.
    /// </para>
    /// </summary>
    [AddedVersion("2.1.0")]
    [DefaultValue(null)]
    [Description("Gets or sets the limits of zooming and panning, keyed by scale id (for example x or y).")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [ParameterTypeName("Dictionary<string, ChartPluginsZoomLimit>?")]
    public Dictionary<string, ChartPluginsZoomLimit>? Limits { get; set; }

    /// <summary>
    /// Gets or sets the pan options.
    /// <para>
    /// Default value is <see langword="null" />.
    /// </para>
    /// </summary>
    [AddedVersion("2.1.0")]
    [DefaultValue(null)]
    [Description("Gets or sets the pan options.")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [ParameterTypeName("ChartPluginsZoomPan?")]
    public ChartPluginsZoomPan? Pan { get; set; }

    /// <summary>
    /// Gets or sets the zoom options: wheel, drag, pinch and mode.
    /// <para>
    /// Default value is <see langword="null" />.
    /// </para>
    /// </summary>
    [AddedVersion("2.1.0")]
    [DefaultValue(null)]
    [Description("Gets or sets the zoom options: wheel, drag, pinch and mode.")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [ParameterTypeName("ChartPluginsZoomZoom?")]
    public ChartPluginsZoomZoom? Zoom { get; set; }

    #endregion
}

/// <summary>
/// The drag-to-zoom options of the chartjs-plugin-zoom plugin: drawing a rectangle with the mouse zooms to it.
/// <para>
/// See <see href="https://www.chartjs.org/chartjs-plugin-zoom/latest/guide/options.html#drag-options" /> for more information.
/// </para>
/// </summary>
public class ChartPluginsZoomDrag
{
    #region Properties, Indexers

    /// <summary>
    /// Gets or sets the fill color of the drag rectangle.
    /// <para>
    /// Default value is <see langword="null" /> (the plugin uses "rgba(225,225,225,0.3)").
    /// </para>
    /// </summary>
    [AddedVersion("2.1.0")]
    [DefaultValue(null)]
    [Description("Gets or sets the fill color of the drag rectangle.")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [ParameterTypeName("string?")]
    public string? BackgroundColor { get; set; }

    /// <summary>
    /// Gets or sets the border color of the drag rectangle.
    /// <para>
    /// Default value is <see langword="null" /> (the plugin uses "rgba(225,225,225)").
    /// </para>
    /// </summary>
    [AddedVersion("2.1.0")]
    [DefaultValue(null)]
    [Description("Gets or sets the border color of the drag rectangle.")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [ParameterTypeName("string?")]
    public string? BorderColor { get; set; }

    /// <summary>
    /// Gets or sets the border width of the drag rectangle, in pixels.
    /// <para>
    /// Default value is <see langword="null" /> (the plugin uses 0).
    /// </para>
    /// </summary>
    [AddedVersion("2.1.0")]
    [DefaultValue(null)]
    [Description("Gets or sets the border width of the drag rectangle, in pixels.")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [ParameterTypeName("double?")]
    public double? BorderWidth { get; set; }

    /// <summary>
    /// Gets or sets when the drag rectangle is drawn, relative to the chart.
    /// <para>
    /// Default value is <see langword="null" /> (the plugin uses "beforeDatasetsDraw").
    /// </para>
    /// </summary>
    [AddedVersion("2.1.0")]
    [DefaultValue(null)]
    [Description("Gets or sets when the drag rectangle is drawn, relative to the chart.")]
    [JsonConverter(typeof(CamelCaseEnumConverter<ChartDrawTime>))]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [ParameterTypeName("ChartDrawTime?")]
    public ChartDrawTime? DrawTime { get; set; }

    /// <summary>
    /// Gets or sets a value indicating whether dragging a rectangle zooms the chart.
    /// <para>
    /// Default value is <see langword="null" /> (the plugin uses false).
    /// </para>
    /// </summary>
    [AddedVersion("2.1.0")]
    [DefaultValue(null)]
    [Description("Gets or sets a value indicating whether dragging a rectangle zooms the chart.")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [ParameterTypeName("bool?")]
    public bool? Enabled { get; set; }

    /// <summary>
    /// Gets or sets a value indicating whether the drag rectangle keeps the aspect ratio of the chart area.
    /// <para>
    /// Default value is <see langword="null" /> (the plugin uses false).
    /// </para>
    /// </summary>
    [AddedVersion("2.1.0")]
    [DefaultValue(null)]
    [Description("Gets or sets a value indicating whether the drag rectangle keeps the aspect ratio of the chart area.")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [ParameterTypeName("bool?")]
    public bool? MaintainAspectRatio { get; set; }

    /// <summary>
    /// Gets or sets the key that must be held for dragging to zoom: ctrl, alt, shift or meta.
    /// <para>
    /// Default value is <see langword="null" />.
    /// </para>
    /// </summary>
    [AddedVersion("2.1.0")]
    [DefaultValue(null)]
    [Description("Gets or sets the key that must be held for dragging to zoom: ctrl, alt, shift or meta.")]
    [JsonConverter(typeof(CamelCaseEnumConverter<ChartModifierKey>))]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [ParameterTypeName("ChartModifierKey?")]
    public ChartModifierKey? ModifierKey { get; set; }

    /// <summary>
    /// Gets or sets the smallest drag distance, in pixels, that zooms.
    /// <para>
    /// Default value is <see langword="null" /> (the plugin uses 0).
    /// </para>
    /// </summary>
    [AddedVersion("2.1.0")]
    [DefaultValue(null)]
    [Description("Gets or sets the smallest drag distance, in pixels, that zooms.")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [ParameterTypeName("double?")]
    public double? Threshold { get; set; }

    #endregion
}

/// <summary>
/// The zoom and pan limits of one scale, set in <see cref="ChartPluginsZoom.Limits" /> under the scale id.
/// <para>
/// See <see href="https://www.chartjs.org/chartjs-plugin-zoom/latest/guide/options.html#limits" /> for more information.
/// </para>
/// </summary>
public class ChartPluginsZoomLimit
{
    #region Properties, Indexers

    /// <summary>
    /// Gets or sets the largest value the scale can show: a number, a date on a time axis, or ChartZoomLimitValue.Original for the scale's own maximum before zooming.
    /// <para>
    /// Default value is <see langword="null" />.
    /// </para>
    /// </summary>
    [AddedVersion("2.1.0")]
    [DefaultValue(null)]
    [Description("Gets or sets the largest value the scale can show: a number, a date on a time axis, or ChartZoomLimitValue.Original for the scale's own maximum before zooming.")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [ParameterTypeName("ChartZoomLimitValue?")]
    public ChartZoomLimitValue? Max { get; set; }

    /// <summary>
    /// Gets or sets the smallest value the scale can show: a number, a date on a time axis, or ChartZoomLimitValue.Original for the scale's own minimum before zooming.
    /// <para>
    /// Default value is <see langword="null" />.
    /// </para>
    /// </summary>
    [AddedVersion("2.1.0")]
    [DefaultValue(null)]
    [Description("Gets or sets the smallest value the scale can show: a number, a date on a time axis, or ChartZoomLimitValue.Original for the scale's own minimum before zooming.")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [ParameterTypeName("ChartZoomLimitValue?")]
    public ChartZoomLimitValue? Min { get; set; }

    /// <summary>
    /// Gets or sets the smallest range the scale can be zoomed to, in scale units (milliseconds on a time axis).
    /// <para>
    /// Default value is <see langword="null" />.
    /// </para>
    /// </summary>
    [AddedVersion("2.1.0")]
    [DefaultValue(null)]
    [Description("Gets or sets the smallest range the scale can be zoomed to, in scale units (milliseconds on a time axis).")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [ParameterTypeName("double?")]
    public double? MinRange { get; set; }

    #endregion
}

/// <summary>
/// The pan options of the chartjs-plugin-zoom plugin, sent as <c>options.plugins.zoom.pan</c>.
/// <para>
/// See <see href="https://www.chartjs.org/chartjs-plugin-zoom/latest/guide/options.html#pan-options" /> for more information.
/// </para>
/// </summary>
public class ChartPluginsZoomPan
{
    #region Properties, Indexers

    /// <summary>
    /// Gets or sets a value indicating whether dragging pans the chart.
    /// <para>
    /// Default value is <see langword="null" /> (the plugin uses false).
    /// </para>
    /// </summary>
    [AddedVersion("2.1.0")]
    [DefaultValue(null)]
    [Description("Gets or sets a value indicating whether dragging pans the chart.")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [ParameterTypeName("bool?")]
    public bool? Enabled { get; set; }

    /// <summary>
    /// Gets or sets the directions panning is enabled in: x, y or xy.
    /// <para>
    /// Default value is <see langword="null" /> (the plugin uses "xy").
    /// </para>
    /// </summary>
    [AddedVersion("2.1.0")]
    [DefaultValue(null)]
    [Description("Gets or sets the directions panning is enabled in: x, y or xy.")]
    [JsonConverter(typeof(CamelCaseEnumConverter<ChartZoomMode>))]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [ParameterTypeName("ChartZoomMode?")]
    public ChartZoomMode? Mode { get; set; }

    /// <summary>
    /// Gets or sets the key that must be held for dragging to pan: ctrl, alt, shift or meta.
    /// <para>
    /// Default value is <see langword="null" />.
    /// </para>
    /// </summary>
    [AddedVersion("2.1.0")]
    [DefaultValue(null)]
    [Description("Gets or sets the key that must be held for dragging to pan: ctrl, alt, shift or meta.")]
    [JsonConverter(typeof(CamelCaseEnumConverter<ChartModifierKey>))]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [ParameterTypeName("ChartModifierKey?")]
    public ChartModifierKey? ModifierKey { get; set; }

    /// <summary>
    /// Gets or sets the registered JavaScript function called while panning, as ({ chart }) =&gt; void.
    /// <para>
    /// Default value is <see langword="null" />.
    /// </para>
    /// </summary>
    [AddedVersion("2.1.0")]
    [DefaultValue(null)]
    [Description("Gets or sets the registered JavaScript function called while panning, as ({ chart }) => void.")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [ParameterTypeName("ChartFunction?")]
    public ChartFunction? OnPan { get; set; }

    /// <summary>
    /// Gets or sets the registered JavaScript function called once panning is complete, as ({ chart }) =&gt; void. It runs as well as the OnPanComplete event of the chart component.
    /// <para>
    /// Default value is <see langword="null" />.
    /// </para>
    /// </summary>
    [AddedVersion("2.1.0")]
    [DefaultValue(null)]
    [Description("Gets or sets the registered JavaScript function called once panning is complete, as ({ chart }) => void. It runs as well as the OnPanComplete event of the chart component.")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [ParameterTypeName("ChartFunction?")]
    public ChartFunction? OnPanComplete { get; set; }

    /// <summary>
    /// Gets or sets the registered JavaScript function called when a pan starts but onPanStart returned false, as ({ chart, event }) =&gt; void.
    /// <para>
    /// Default value is <see langword="null" />.
    /// </para>
    /// </summary>
    [AddedVersion("2.1.0")]
    [DefaultValue(null)]
    [Description("Gets or sets the registered JavaScript function called when a pan starts but onPanStart returned false, as ({ chart, event }) => void.")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [ParameterTypeName("ChartFunction?")]
    public ChartFunction? OnPanRejected { get; set; }

    /// <summary>
    /// Gets or sets the registered JavaScript function called when panning starts, as ({ chart, event, point }) =&gt; boolean. Return false to cancel the pan.
    /// <para>
    /// Default value is <see langword="null" />.
    /// </para>
    /// </summary>
    [AddedVersion("2.1.0")]
    [DefaultValue(null)]
    [Description("Gets or sets the registered JavaScript function called when panning starts, as ({ chart, event, point }) => boolean. Return false to cancel the pan.")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [ParameterTypeName("ChartFunction?")]
    public ChartFunction? OnPanStart { get; set; }

    /// <summary>
    /// Gets or sets the directions in which the scale under the mouse is panned: x, y or xy.
    /// <para>
    /// Default value is <see langword="null" />.
    /// </para>
    /// </summary>
    [AddedVersion("2.1.0")]
    [DefaultValue(null)]
    [Description("Gets or sets the directions in which the scale under the mouse is panned: x, y or xy.")]
    [JsonConverter(typeof(CamelCaseEnumConverter<ChartZoomMode>))]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [ParameterTypeName("ChartZoomMode?")]
    public ChartZoomMode? OverScaleMode { get; set; }

    /// <summary>
    /// Gets or sets the directions in which panning over a scale pans only that scale: x, y or xy.
    /// <para>
    /// Default value is <see langword="null" />.
    /// </para>
    /// </summary>
    [AddedVersion("2.1.0")]
    [DefaultValue(null)]
    [Description("Gets or sets the directions in which panning over a scale pans only that scale: x, y or xy.")]
    [JsonConverter(typeof(CamelCaseEnumConverter<ChartZoomMode>))]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [ParameterTypeName("ChartZoomMode?")]
    public ChartZoomMode? ScaleMode { get; set; }

    /// <summary>
    /// Gets or sets the smallest drag distance, in pixels, that pans.
    /// <para>
    /// Default value is <see langword="null" /> (the plugin uses 10).
    /// </para>
    /// </summary>
    [AddedVersion("2.1.0")]
    [DefaultValue(null)]
    [Description("Gets or sets the smallest drag distance, in pixels, that pans.")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [ParameterTypeName("double?")]
    public double? Threshold { get; set; }

    #endregion
}

/// <summary>
/// The pinch zoom options of the chartjs-plugin-zoom plugin, for touch screens.
/// <para>
/// See <see href="https://www.chartjs.org/chartjs-plugin-zoom/latest/guide/options.html#pinch-options" /> for more information.
/// </para>
/// </summary>
public class ChartPluginsZoomPinch
{
    #region Properties, Indexers

    /// <summary>
    /// Gets or sets a value indicating whether pinching zooms the chart.
    /// <para>
    /// Default value is <see langword="null" /> (the plugin uses false).
    /// </para>
    /// </summary>
    [AddedVersion("2.1.0")]
    [DefaultValue(null)]
    [Description("Gets or sets a value indicating whether pinching zooms the chart.")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [ParameterTypeName("bool?")]
    public bool? Enabled { get; set; }

    #endregion
}

/// <summary>
/// The mouse wheel zoom options of the chartjs-plugin-zoom plugin.
/// <para>
/// See <see href="https://www.chartjs.org/chartjs-plugin-zoom/latest/guide/options.html#wheel-options" /> for more information.
/// </para>
/// </summary>
public class ChartPluginsZoomWheel
{
    #region Properties, Indexers

    /// <summary>
    /// Gets or sets a value indicating whether the mouse wheel zooms the chart.
    /// <para>
    /// Default value is <see langword="null" /> (the plugin uses false).
    /// </para>
    /// </summary>
    [AddedVersion("2.1.0")]
    [DefaultValue(null)]
    [Description("Gets or sets a value indicating whether the mouse wheel zooms the chart.")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [ParameterTypeName("bool?")]
    public bool? Enabled { get; set; }

    /// <summary>
    /// Gets or sets the key that must be held for the wheel to zoom: ctrl, alt, shift or meta.
    /// <para>
    /// Default value is <see langword="null" />.
    /// </para>
    /// </summary>
    [AddedVersion("2.1.0")]
    [DefaultValue(null)]
    [Description("Gets or sets the key that must be held for the wheel to zoom: ctrl, alt, shift or meta.")]
    [JsonConverter(typeof(CamelCaseEnumConverter<ChartModifierKey>))]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [ParameterTypeName("ChartModifierKey?")]
    public ChartModifierKey? ModifierKey { get; set; }

    /// <summary>
    /// Gets or sets the zoom factor of one wheel step, from 0 to 1.
    /// <para>
    /// Default value is <see langword="null" /> (the plugin uses 0.1).
    /// </para>
    /// </summary>
    [AddedVersion("2.1.0")]
    [DefaultValue(null)]
    [Description("Gets or sets the zoom factor of one wheel step, from 0 to 1.")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [ParameterTypeName("double?")]
    public double? Speed { get; set; }

    #endregion
}

/// <summary>
/// The zoom options of the chartjs-plugin-zoom plugin, sent as <c>options.plugins.zoom.zoom</c>.
/// <para>
/// See <see href="https://www.chartjs.org/chartjs-plugin-zoom/latest/guide/options.html#zoom-options" /> for more information.
/// </para>
/// </summary>
public class ChartPluginsZoomZoom
{
    #region Properties, Indexers

    /// <summary>
    /// Gets or sets the drag-to-zoom options, which zoom to a rectangle drawn with the mouse.
    /// <para>
    /// Default value is <see langword="null" />.
    /// </para>
    /// </summary>
    [AddedVersion("2.1.0")]
    [DefaultValue(null)]
    [Description("Gets or sets the drag-to-zoom options, which zoom to a rectangle drawn with the mouse.")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [ParameterTypeName("ChartPluginsZoomDrag?")]
    public ChartPluginsZoomDrag? Drag { get; set; }

    /// <summary>
    /// Gets or sets the directions zooming is enabled in: x, y or xy.
    /// <para>
    /// Default value is <see langword="null" /> (the plugin uses "xy").
    /// </para>
    /// </summary>
    [AddedVersion("2.1.0")]
    [DefaultValue(null)]
    [Description("Gets or sets the directions zooming is enabled in: x, y or xy.")]
    [JsonConverter(typeof(CamelCaseEnumConverter<ChartZoomMode>))]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [ParameterTypeName("ChartZoomMode?")]
    public ChartZoomMode? Mode { get; set; }

    /// <summary>
    /// Gets or sets the registered JavaScript function called while zooming, as ({ chart, trigger }) =&gt; void.
    /// <para>
    /// Default value is <see langword="null" />.
    /// </para>
    /// </summary>
    [AddedVersion("2.1.0")]
    [DefaultValue(null)]
    [Description("Gets or sets the registered JavaScript function called while zooming, as ({ chart, trigger }) => void.")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [ParameterTypeName("ChartFunction?")]
    public ChartFunction? OnZoom { get; set; }

    /// <summary>
    /// Gets or sets the registered JavaScript function called once zooming is complete, as ({ chart }) =&gt; void. It runs as well as the OnZoomComplete event of the chart component.
    /// <para>
    /// Default value is <see langword="null" />.
    /// </para>
    /// </summary>
    [AddedVersion("2.1.0")]
    [DefaultValue(null)]
    [Description("Gets or sets the registered JavaScript function called once zooming is complete, as ({ chart }) => void. It runs as well as the OnZoomComplete event of the chart component.")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [ParameterTypeName("ChartFunction?")]
    public ChartFunction? OnZoomComplete { get; set; }

    /// <summary>
    /// Gets or sets the registered JavaScript function called when a zoom starts but onZoomStart returned false, as ({ chart, event }) =&gt; void.
    /// <para>
    /// Default value is <see langword="null" />.
    /// </para>
    /// </summary>
    [AddedVersion("2.1.0")]
    [DefaultValue(null)]
    [Description("Gets or sets the registered JavaScript function called when a zoom starts but onZoomStart returned false, as ({ chart, event }) => void.")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [ParameterTypeName("ChartFunction?")]
    public ChartFunction? OnZoomRejected { get; set; }

    /// <summary>
    /// Gets or sets the registered JavaScript function called when zooming starts, as ({ chart, event, point }) =&gt; boolean. Return false to cancel the zoom.
    /// <para>
    /// Default value is <see langword="null" />.
    /// </para>
    /// </summary>
    [AddedVersion("2.1.0")]
    [DefaultValue(null)]
    [Description("Gets or sets the registered JavaScript function called when zooming starts, as ({ chart, event, point }) => boolean. Return false to cancel the zoom.")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [ParameterTypeName("ChartFunction?")]
    public ChartFunction? OnZoomStart { get; set; }

    /// <summary>
    /// Gets or sets the directions in which the scale under the mouse is zoomed: x, y or xy.
    /// <para>
    /// Default value is <see langword="null" />.
    /// </para>
    /// </summary>
    [AddedVersion("2.1.0")]
    [DefaultValue(null)]
    [Description("Gets or sets the directions in which the scale under the mouse is zoomed: x, y or xy.")]
    [JsonConverter(typeof(CamelCaseEnumConverter<ChartZoomMode>))]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [ParameterTypeName("ChartZoomMode?")]
    public ChartZoomMode? OverScaleMode { get; set; }

    /// <summary>
    /// Gets or sets the pinch-to-zoom options for touch screens.
    /// <para>
    /// Default value is <see langword="null" />.
    /// </para>
    /// </summary>
    [AddedVersion("2.1.0")]
    [DefaultValue(null)]
    [Description("Gets or sets the pinch-to-zoom options for touch screens.")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [ParameterTypeName("ChartPluginsZoomPinch?")]
    public ChartPluginsZoomPinch? Pinch { get; set; }

    /// <summary>
    /// Gets or sets the directions in which zooming over a scale zooms only that scale: x, y or xy.
    /// <para>
    /// Default value is <see langword="null" />.
    /// </para>
    /// </summary>
    [AddedVersion("2.1.0")]
    [DefaultValue(null)]
    [Description("Gets or sets the directions in which zooming over a scale zooms only that scale: x, y or xy.")]
    [JsonConverter(typeof(CamelCaseEnumConverter<ChartZoomMode>))]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [ParameterTypeName("ChartZoomMode?")]
    public ChartZoomMode? ScaleMode { get; set; }

    /// <summary>
    /// Gets or sets the mouse wheel zoom options.
    /// <para>
    /// Default value is <see langword="null" />.
    /// </para>
    /// </summary>
    [AddedVersion("2.1.0")]
    [DefaultValue(null)]
    [Description("Gets or sets the mouse wheel zoom options.")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [ParameterTypeName("ChartPluginsZoomWheel?")]
    public ChartPluginsZoomWheel? Wheel { get; set; }

    #endregion
}
