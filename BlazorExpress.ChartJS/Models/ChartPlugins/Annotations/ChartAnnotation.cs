namespace BlazorExpress.ChartJS;

/// <summary>
/// A chartjs-plugin-annotation annotation on a cartesian chart, set in <see cref="ChartPluginsAnnotation.Annotations" /> under its name.
/// Use a derived type: <see cref="ChartLineAnnotation" />, <see cref="ChartBoxAnnotation" />, <see cref="ChartLabelAnnotation" />, <see cref="ChartPointAnnotation" />,
/// <see cref="ChartEllipseAnnotation" /> or <see cref="ChartPolygonAnnotation" />; each is sent with its <c>type</c>.
/// Positions take a number, a category label or a date (<see cref="ChartAnnotationValue" />).
/// <para>
/// See <see href="https://www.chartjs.org/chartjs-plugin-annotation/latest/guide/options.html" /> for more information.
/// </para>
/// </summary>
[JsonPolymorphic(TypeDiscriminatorPropertyName = "type")]
[JsonDerivedType(typeof(ChartBoxAnnotation), "box")]
[JsonDerivedType(typeof(ChartEllipseAnnotation), "ellipse")]
[JsonDerivedType(typeof(ChartLabelAnnotation), "label")]
[JsonDerivedType(typeof(ChartLineAnnotation), "line")]
[JsonDerivedType(typeof(ChartPointAnnotation), "point")]
[JsonDerivedType(typeof(ChartPolygonAnnotation), "polygon")]
public abstract class ChartAnnotation
{
    #region Constructors and Finalizers

    /// <summary>
    /// Limits annotation types to the ones the plugin draws, so every annotation is sent with a known <c>type</c>.
    /// </summary>
    private protected ChartAnnotation() { }

    #endregion

    #region Properties, Indexers

    /// <summary>
    /// Gets or sets a value indicating whether the scale range grows to show the annotation.
    /// <para>
    /// Default value is <see langword="null" /> (the plugin uses true).
    /// </para>
    /// </summary>
    [AddedVersion("2.1.0")]
    [DefaultValue(null)]
    [Description("Gets or sets a value indicating whether the scale range grows to show the annotation.")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [ParameterTypeName("bool?")]
    public bool? AdjustScaleRange { get; set; }

    /// <summary>
    /// Gets or sets the border or line color.
    /// <para>
    /// Default value is <see langword="null" />.
    /// </para>
    /// </summary>
    [AddedVersion("2.1.0")]
    [DefaultValue(null)]
    [Description("Gets or sets the border or line color.")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [ParameterTypeName("string?")]
    public string? BorderColor { get; set; }

    /// <summary>
    /// Gets or sets the dash pattern of the border or line, as lengths of dashes and gaps in pixels.
    /// <para>
    /// Default value is <see langword="null" />.
    /// </para>
    /// </summary>
    [AddedVersion("2.1.0")]
    [DefaultValue(null)]
    [Description("Gets or sets the dash pattern of the border or line, as lengths of dashes and gaps in pixels.")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [ParameterTypeName("List<double>?")]
    public List<double>? BorderDash { get; set; }

    /// <summary>
    /// Gets or sets the offset of the dash pattern, in pixels.
    /// <para>
    /// Default value is <see langword="null" /> (the plugin uses 0).
    /// </para>
    /// </summary>
    [AddedVersion("2.1.0")]
    [DefaultValue(null)]
    [Description("Gets or sets the offset of the dash pattern, in pixels.")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [ParameterTypeName("double?")]
    public double? BorderDashOffset { get; set; }

    /// <summary>
    /// Gets or sets the color of the border's shadow.
    /// <para>
    /// Default value is <see langword="null" /> (the plugin uses "transparent").
    /// </para>
    /// </summary>
    [AddedVersion("2.1.0")]
    [DefaultValue(null)]
    [Description("Gets or sets the color of the border's shadow.")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [ParameterTypeName("string?")]
    public string? BorderShadowColor { get; set; }

    /// <summary>
    /// Gets or sets the border or line width, in pixels.
    /// <para>
    /// Default value is <see langword="null" />.
    /// </para>
    /// </summary>
    [AddedVersion("2.1.0")]
    [DefaultValue(null)]
    [Description("Gets or sets the border or line width, in pixels.")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [ParameterTypeName("double?")]
    public double? BorderWidth { get; set; }

    /// <summary>
    /// Gets or sets the registered JavaScript function called when the annotation is clicked, as (context, event) =&gt; void. It runs as well as the OnAnnotationClick event of the chart component.
    /// <para>
    /// Default value is <see langword="null" />.
    /// </para>
    /// </summary>
    [AddedVersion("2.1.0")]
    [DefaultValue(null)]
    [Description("Gets or sets the registered JavaScript function called when the annotation is clicked, as (context, event) => void. It runs as well as the OnAnnotationClick event of the chart component.")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [ParameterTypeName("ChartFunction?")]
    public ChartFunction? Click { get; set; }

    /// <summary>
    /// Gets or sets a value indicating whether the annotation is drawn.
    /// <para>
    /// Default value is <see langword="null" /> (the plugin uses true).
    /// </para>
    /// </summary>
    [AddedVersion("2.1.0")]
    [DefaultValue(null)]
    [Description("Gets or sets a value indicating whether the annotation is drawn.")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [ParameterTypeName("bool?")]
    public bool? Display { get; set; }

    /// <summary>
    /// Gets or sets when the annotation is drawn, relative to the chart.
    /// <para>
    /// Default value is <see langword="null" />.
    /// </para>
    /// </summary>
    [AddedVersion("2.1.0")]
    [DefaultValue(null)]
    [Description("Gets or sets when the annotation is drawn, relative to the chart.")]
    [JsonConverter(typeof(CamelCaseEnumConverter<ChartDrawTime>))]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [ParameterTypeName("ChartDrawTime?")]
    public ChartDrawTime? DrawTime { get; set; }

    /// <summary>
    /// Gets or sets the registered JavaScript function called when the pointer enters the annotation, as (context, event) =&gt; void. It runs as well as the OnAnnotationEnter event of the chart component.
    /// <para>
    /// Default value is <see langword="null" />.
    /// </para>
    /// </summary>
    [AddedVersion("2.1.0")]
    [DefaultValue(null)]
    [Description("Gets or sets the registered JavaScript function called when the pointer enters the annotation, as (context, event) => void. It runs as well as the OnAnnotationEnter event of the chart component.")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [ParameterTypeName("ChartFunction?")]
    public ChartFunction? Enter { get; set; }

    /// <summary>
    /// Gets or sets the extra distance, in pixels, around the annotation that still counts as a hit for click, enter and leave.
    /// <para>
    /// Default value is <see langword="null" /> (the plugin uses 0).
    /// </para>
    /// </summary>
    [AddedVersion("2.1.0")]
    [DefaultValue(null)]
    [Description("Gets or sets the extra distance, in pixels, around the annotation that still counts as a hit for click, enter and leave.")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [ParameterTypeName("double?")]
    public double? HitTolerance { get; set; }

    /// <summary>
    /// Gets or sets the registered JavaScript function called when the pointer leaves the annotation, as (context, event) =&gt; void. It runs as well as the OnAnnotationLeave event of the chart component.
    /// <para>
    /// Default value is <see langword="null" />.
    /// </para>
    /// </summary>
    [AddedVersion("2.1.0")]
    [DefaultValue(null)]
    [Description("Gets or sets the registered JavaScript function called when the pointer leaves the annotation, as (context, event) => void. It runs as well as the OnAnnotationLeave event of the chart component.")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [ParameterTypeName("ChartFunction?")]
    public ChartFunction? Leave { get; set; }

    /// <summary>
    /// Gets or sets the blur of the shadows, in pixels.
    /// <para>
    /// Default value is <see langword="null" /> (the plugin uses 0).
    /// </para>
    /// </summary>
    [AddedVersion("2.1.0")]
    [DefaultValue(null)]
    [Description("Gets or sets the blur of the shadows, in pixels.")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [ParameterTypeName("double?")]
    public double? ShadowBlur { get; set; }

    /// <summary>
    /// Gets or sets the horizontal offset of the shadows, in pixels.
    /// <para>
    /// Default value is <see langword="null" /> (the plugin uses 0).
    /// </para>
    /// </summary>
    [AddedVersion("2.1.0")]
    [DefaultValue(null)]
    [Description("Gets or sets the horizontal offset of the shadows, in pixels.")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [ParameterTypeName("double?")]
    public double? ShadowOffsetX { get; set; }

    /// <summary>
    /// Gets or sets the vertical offset of the shadows, in pixels.
    /// <para>
    /// Default value is <see langword="null" /> (the plugin uses 0).
    /// </para>
    /// </summary>
    [AddedVersion("2.1.0")]
    [DefaultValue(null)]
    [Description("Gets or sets the vertical offset of the shadows, in pixels.")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [ParameterTypeName("double?")]
    public double? ShadowOffsetY { get; set; }

    /// <summary>
    /// Gets or sets the right edge on the x axis: a number, a category label or a date.
    /// <para>
    /// Default value is <see langword="null" />.
    /// </para>
    /// </summary>
    [AddedVersion("2.1.0")]
    [DefaultValue(null)]
    [Description("Gets or sets the right edge on the x axis: a number, a category label or a date.")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [ParameterTypeName("ChartAnnotationValue?")]
    public ChartAnnotationValue? XMax { get; set; }

    /// <summary>
    /// Gets or sets the left edge on the x axis: a number, a category label or a date.
    /// <para>
    /// Default value is <see langword="null" />.
    /// </para>
    /// </summary>
    [AddedVersion("2.1.0")]
    [DefaultValue(null)]
    [Description("Gets or sets the left edge on the x axis: a number, a category label or a date.")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [ParameterTypeName("ChartAnnotationValue?")]
    public ChartAnnotationValue? XMin { get; set; }

    /// <summary>
    /// Gets or sets the id of the x axis the annotation is placed on.
    /// <para>
    /// Default value is <see langword="null" />.
    /// </para>
    /// </summary>
    [AddedVersion("2.1.0")]
    [DefaultValue(null)]
    [Description("Gets or sets the id of the x axis the annotation is placed on.")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("xScaleID")]
    [ParameterTypeName("string?")]
    public string? XScaleID { get; set; }

    /// <summary>
    /// Gets or sets the top edge on the y axis: a number, a category label or a date.
    /// <para>
    /// Default value is <see langword="null" />.
    /// </para>
    /// </summary>
    [AddedVersion("2.1.0")]
    [DefaultValue(null)]
    [Description("Gets or sets the top edge on the y axis: a number, a category label or a date.")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [ParameterTypeName("ChartAnnotationValue?")]
    public ChartAnnotationValue? YMax { get; set; }

    /// <summary>
    /// Gets or sets the bottom edge on the y axis: a number, a category label or a date.
    /// <para>
    /// Default value is <see langword="null" />.
    /// </para>
    /// </summary>
    [AddedVersion("2.1.0")]
    [DefaultValue(null)]
    [Description("Gets or sets the bottom edge on the y axis: a number, a category label or a date.")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [ParameterTypeName("ChartAnnotationValue?")]
    public ChartAnnotationValue? YMin { get; set; }

    /// <summary>
    /// Gets or sets the id of the y axis the annotation is placed on.
    /// <para>
    /// Default value is <see langword="null" />.
    /// </para>
    /// </summary>
    [AddedVersion("2.1.0")]
    [DefaultValue(null)]
    [Description("Gets or sets the id of the y axis the annotation is placed on.")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("yScaleID")]
    [ParameterTypeName("string?")]
    public string? YScaleID { get; set; }

    /// <summary>
    /// Gets or sets the drawing order among annotations with the same draw time; higher is drawn later.
    /// <para>
    /// Default value is <see langword="null" /> (the plugin uses 0).
    /// </para>
    /// </summary>
    [AddedVersion("2.1.0")]
    [DefaultValue(null)]
    [Description("Gets or sets the drawing order among annotations with the same draw time; higher is drawn later.")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [ParameterTypeName("int?")]
    public int? Z { get; set; }

    #endregion
}
