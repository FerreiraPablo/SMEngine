using System.Globalization;
using System.Text;

namespace Engine.Json;

/// <summary>Text.</summary>
/// <param name="value">The words themselves, without quotes or escapes.</param>
public sealed class JsonText(string value) : JsonValue
{
    /// <summary>The text.</summary>
    public string Value { get; } = value ?? throw new ArgumentNullException(nameof(value));

    /// <inheritdoc/>
    public override bool Same(JsonValue other) => other is JsonText same && same.Value == Value;

    /// <summary>Writes the text in quotes, with its escapes.</summary>
    /// <param name="text">What it is added to the end of.</param>
    /// <param name="level">Passed over: text begins no line.</param>
    internal override void Write(StringBuilder text, int level) => WriteText(text, Value);
}
