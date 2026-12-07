namespace BlazorExpress.ChartJS;

/// <summary>
/// Provides information about an annotation the pointer clicked, entered or left. The values come from the browser.
/// </summary>
[AddedVersion("2.1.0")]
[Description("Provides information about an annotation the pointer clicked, entered or left. The values come from the browser.")]
public class ChartAnnotationEventArgs
{
    #region Properties, Indexers

    /// <summary>
    /// Gets or sets the name of the annotation: its key in the chart's annotation options.
    /// </summary>
    [AddedVersion("2.1.0")]
    [DefaultValue(null)]
    [Description("Gets or sets the name of the annotation: its key in the chart's annotation options.")]
    [ParameterTypeName("string?")]
    public string? Name { get; set; }

    #endregion
}
