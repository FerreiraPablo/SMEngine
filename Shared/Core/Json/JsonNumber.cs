using System.Globalization;
using System.Text;

namespace Engine.Json;

/// <summary>A number, every digit of it as it was written.</summary>
public sealed class JsonNumber : JsonValue
{
    /// <summary>The number as JSON writes it, which it is written out as again.</summary>
    private readonly string _written;

    /// <summary>A number read from a document.</summary>
    /// <param name="written">Its text there, already found to be a number.</param>
    internal JsonNumber(string written) => _written = written;

    /// <summary>The number <paramref name="value"/>, written in as few digits as give it back exactly.</summary>
    /// <param name="value">A finite number: JSON has no way to write another.</param>
    public JsonNumber(double value) => _written = value.ToString("R", CultureInfo.InvariantCulture);

    /// <summary>The number.</summary>
    public double Value => double.Parse(_written, NumberStyles.Float, CultureInfo.InvariantCulture);

    /// <inheritdoc/>
    public override bool Same(JsonValue other) => other is JsonNumber same && same.Value.Equals(Value);

    /// <summary>Writes the number just as it was written.</summary>
    /// <param name="text">What it is added to the end of.</param>
    /// <param name="level">Passed over: a number begins no line.</param>
    internal override void Write(StringBuilder text, int level) => text.Append(_written);
}
