using System.Globalization;
using System.Text;

namespace Engine.Json;

/// <summary>True or false.</summary>
/// <param name="value">Which of the two it is.</param>
public sealed class JsonBoolean(bool value) : JsonValue
{
    /// <summary>Which it is.</summary>
    public bool Value { get; } = value;

    /// <inheritdoc/>
    public override bool Same(JsonValue other) => other is JsonBoolean same && same.Value == Value;

    /// <summary>Writes the word it is.</summary>
    /// <param name="text">What it is added to the end of.</param>
    /// <param name="level">Passed over: a word begins no line.</param>
    internal override void Write(StringBuilder text, int level) => text.Append(Value ? "true" : "false");
}
