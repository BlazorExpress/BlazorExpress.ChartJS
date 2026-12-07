using System.Globalization;

namespace BlazorExpress.ChartJS;

/// <summary>
/// A zoom or pan limit of one scale: assign a number, a <see cref="DateOnly" />, <see cref="DateTime" /> or <see cref="DateTimeOffset" /> for a time axis,
/// or use <see cref="Original" /> for the scale's own bound before zooming.
/// <para>
/// Dates follow the rule of <see cref="ChartTimeValue" />: a <see cref="DateOnly" /> or an <see cref="DateTimeKind.Unspecified" /> <see cref="DateTime" />
/// is a wall-clock value, the same in every browser time zone; other values are exact instants.
/// </para>
/// </summary>
[JsonConverter(typeof(ChartZoomLimitValueJsonConverter))]
public sealed class ChartZoomLimitValue : IEquatable<ChartZoomLimitValue>
{
    #region Fields and Constants

    private const string OriginalValue = "original";

    private readonly double? number;

    private readonly string? text;

    #endregion

    #region Constructors and Finalizers

    private ChartZoomLimitValue(double number) =>
        this.number = double.IsFinite(number) ? number : throw new ArgumentOutOfRangeException(nameof(number), number, "The limit must be a finite number.");

    private ChartZoomLimitValue(string text) => this.text = text;

    #endregion

    #region Methods

    #region Public Methods

    /// <summary>
    /// Determines whether two limits are the same.
    /// </summary>
    /// <param name="left">The first limit.</param>
    /// <param name="right">The second limit.</param>
    [AddedVersion("2.1.0")]
    [Description("Determines whether two limits are the same.")]
    public static bool operator ==(ChartZoomLimitValue? left, ChartZoomLimitValue? right) => Equals(left, right);

    /// <summary>
    /// Creates a limit in scale units.
    /// </summary>
    /// <param name="number">The limit.</param>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="number" /> is not a finite number (<see cref="double.NaN" /> or infinity).</exception>
    [AddedVersion("2.1.0")]
    [Description("Creates a limit in scale units.")]
    public static implicit operator ChartZoomLimitValue(double number) => new(number);

    /// <summary>
    /// Creates a wall-clock date limit for a time axis.
    /// </summary>
    /// <param name="date">The date.</param>
    [AddedVersion("2.1.0")]
    [Description("Creates a wall-clock date limit for a time axis.")]
    public static implicit operator ChartZoomLimitValue(DateOnly date) => new(((ChartTimeValue)date).ToString());

    /// <summary>
    /// Creates a date and time limit for a time axis: wall-clock from an <see cref="DateTimeKind.Unspecified" /> value, otherwise an exact instant.
    /// </summary>
    /// <param name="dateTime">The date and time.</param>
    [AddedVersion("2.1.0")]
    [Description("Creates a date and time limit for a time axis: wall-clock from an Unspecified value, otherwise an exact instant.")]
    public static implicit operator ChartZoomLimitValue(DateTime dateTime) => new(((ChartTimeValue)dateTime).ToString());

    /// <summary>
    /// Creates an exact instant limit for a time axis.
    /// </summary>
    /// <param name="dateTimeOffset">The date, time and offset.</param>
    [AddedVersion("2.1.0")]
    [Description("Creates an exact instant limit for a time axis.")]
    public static implicit operator ChartZoomLimitValue(DateTimeOffset dateTimeOffset) => new(((ChartTimeValue)dateTimeOffset).ToString());

    /// <summary>
    /// Determines whether two limits are different.
    /// </summary>
    /// <param name="left">The first limit.</param>
    /// <param name="right">The second limit.</param>
    [AddedVersion("2.1.0")]
    [Description("Determines whether two limits are different.")]
    public static bool operator !=(ChartZoomLimitValue? left, ChartZoomLimitValue? right) => !Equals(left, right);

    /// <inheritdoc />
    public bool Equals(ChartZoomLimitValue? other) => other is not null && number == other.number && string.Equals(text, other.text, StringComparison.Ordinal);

    /// <inheritdoc />
    public override bool Equals(object? obj) => obj is ChartZoomLimitValue other && Equals(other);

    /// <inheritdoc />
    public override int GetHashCode() => HashCode.Combine(number, text is null ? 0 : StringComparer.Ordinal.GetHashCode(text));

    /// <summary>
    /// Returns the limit as it is sent to the chart: the number, <c>original</c>, or the date as an ISO 8601 string.
    /// </summary>
    /// <returns>The limit text.</returns>
    public override string ToString() => text ?? number!.Value.ToString("R", CultureInfo.InvariantCulture);

    #endregion

    #region Internal Methods

    internal void Write(Utf8JsonWriter writer)
    {
        if (text is null)
            writer.WriteNumberValue(number!.Value);
        else
            writer.WriteStringValue(text);
    }

    #endregion

    #endregion

    #region Properties, Indexers

    /// <summary>
    /// Gets the limit that keeps the scale within its own bound before zooming, sent as <c>"original"</c>.
    /// </summary>
    [AddedVersion("2.1.0")]
    [Description("Gets the limit that keeps the scale within its own bound before zooming, sent as \"original\".")]
    public static ChartZoomLimitValue Original { get; } = new(OriginalValue);

    #endregion
}

/// <summary>
/// Writes a <see cref="ChartZoomLimitValue" /> as a number or a string. Reading is not supported.
/// </summary>
internal sealed class ChartZoomLimitValueJsonConverter : JsonConverter<ChartZoomLimitValue>
{
    #region Methods

    #region Public Methods

    public override ChartZoomLimitValue Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options) =>
        throw new NotSupportedException($"{nameof(ChartZoomLimitValue)} is only written to JSON.");

    public override void Write(Utf8JsonWriter writer, ChartZoomLimitValue value, JsonSerializerOptions options) => value.Write(writer);

    #endregion

    #endregion
}
