using System.Globalization;

namespace BlazorExpress.ChartJS;

/// <summary>
/// A position on an axis, used by annotations and by zooming to a range: assign a number, a category label (<see cref="string" />),
/// or a <see cref="DateOnly" />, <see cref="DateTime" /> or <see cref="DateTimeOffset" /> on a time axis.
/// <para>
/// Dates follow the rule of <see cref="ChartTimeValue" />: a <see cref="DateOnly" /> or an <see cref="DateTimeKind.Unspecified" /> <see cref="DateTime" />
/// is a wall-clock value, the same in every browser time zone; other values are exact instants.
/// </para>
/// </summary>
[JsonConverter(typeof(ChartAxisValueJsonConverter))]
public sealed class ChartAxisValue : IEquatable<ChartAxisValue>
{
    #region Fields and Constants

    private readonly double? number;

    private readonly string? text;

    #endregion

    #region Constructors and Finalizers

    private ChartAxisValue(double number) =>
        this.number = double.IsFinite(number) ? number : throw new ArgumentOutOfRangeException(nameof(number), number, "The position must be a finite number.");

    private ChartAxisValue(string text) => this.text = text;

    #endregion

    #region Methods

    #region Public Methods

    /// <summary>
    /// Determines whether two positions are the same.
    /// </summary>
    /// <param name="left">The first position.</param>
    /// <param name="right">The second position.</param>
    [AddedVersion("2.1.0")]
    [Description("Determines whether two positions are the same.")]
    public static bool operator ==(ChartAxisValue? left, ChartAxisValue? right) => Equals(left, right);

    /// <summary>
    /// Creates a position in scale units, or a category index on a category axis.
    /// </summary>
    /// <param name="number">The position.</param>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="number" /> is not a finite number (<see cref="double.NaN" /> or infinity).</exception>
    [AddedVersion("2.1.0")]
    [Description("Creates a position in scale units, or a category index on a category axis.")]
    public static implicit operator ChartAxisValue(double number) => new(number);

    /// <summary>
    /// Creates a position at a category label.
    /// </summary>
    /// <param name="label">The category label.</param>
    /// <exception cref="ArgumentNullException"><paramref name="label" /> is <see langword="null" />.</exception>
    [AddedVersion("2.1.0")]
    [Description("Creates a position at a category label.")]
    public static implicit operator ChartAxisValue(string label) => new(label ?? throw new ArgumentNullException(nameof(label)));

    /// <summary>
    /// Creates a wall-clock date position on a time axis.
    /// </summary>
    /// <param name="date">The date.</param>
    [AddedVersion("2.1.0")]
    [Description("Creates a wall-clock date position on a time axis.")]
    public static implicit operator ChartAxisValue(DateOnly date) => new(((ChartTimeValue)date).ToString());

    /// <summary>
    /// Creates a date and time position on a time axis: wall-clock from an <see cref="DateTimeKind.Unspecified" /> value, otherwise an exact instant.
    /// </summary>
    /// <param name="dateTime">The date and time.</param>
    [AddedVersion("2.1.0")]
    [Description("Creates a date and time position on a time axis: wall-clock from an Unspecified value, otherwise an exact instant.")]
    public static implicit operator ChartAxisValue(DateTime dateTime) => new(((ChartTimeValue)dateTime).ToString());

    /// <summary>
    /// Creates an exact instant position on a time axis.
    /// </summary>
    /// <param name="dateTimeOffset">The date, time and offset.</param>
    [AddedVersion("2.1.0")]
    [Description("Creates an exact instant position on a time axis.")]
    public static implicit operator ChartAxisValue(DateTimeOffset dateTimeOffset) => new(((ChartTimeValue)dateTimeOffset).ToString());

    /// <summary>
    /// Determines whether two positions are different.
    /// </summary>
    /// <param name="left">The first position.</param>
    /// <param name="right">The second position.</param>
    [AddedVersion("2.1.0")]
    [Description("Determines whether two positions are different.")]
    public static bool operator !=(ChartAxisValue? left, ChartAxisValue? right) => !Equals(left, right);

    /// <inheritdoc />
    public bool Equals(ChartAxisValue? other) => other is not null && number == other.number && string.Equals(text, other.text, StringComparison.Ordinal);

    /// <inheritdoc />
    public override bool Equals(object? obj) => obj is ChartAxisValue other && Equals(other);

    /// <inheritdoc />
    public override int GetHashCode() => HashCode.Combine(number, text is null ? 0 : StringComparer.Ordinal.GetHashCode(text));

    /// <summary>
    /// Returns the position as it is sent to the chart: the number, the category label, or the date as an ISO 8601 string.
    /// </summary>
    /// <returns>The position text.</returns>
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
}

/// <summary>
/// Writes a <see cref="ChartAxisValue" /> as a number or a string. Reading is not supported.
/// </summary>
internal sealed class ChartAxisValueJsonConverter : JsonConverter<ChartAxisValue>
{
    #region Methods

    #region Public Methods

    public override ChartAxisValue Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options) =>
        throw new NotSupportedException($"{nameof(ChartAxisValue)} is only written to JSON.");

    public override void Write(Utf8JsonWriter writer, ChartAxisValue value, JsonSerializerOptions options) => value.Write(writer);

    #endregion

    #endregion
}
