namespace BlazorExpress.ChartJS;

/// <summary>
/// When a plugin draws, relative to the chart's own drawing, sent as the camelCase name (for example <c>"beforeDatasetsDraw"</c>).
/// </summary>
public enum ChartDrawTime
{
    /// <summary>
    /// Before anything else is drawn, sent as <c>"beforeDraw"</c>.
    /// </summary>
    BeforeDraw,

    /// <summary>
    /// After the scales and before the datasets, sent as <c>"beforeDatasetsDraw"</c>.
    /// </summary>
    BeforeDatasetsDraw,

    /// <summary>
    /// After the datasets, sent as <c>"afterDatasetsDraw"</c>.
    /// </summary>
    AfterDatasetsDraw,

    /// <summary>
    /// After everything else, sent as <c>"afterDraw"</c>.
    /// </summary>
    AfterDraw
}
