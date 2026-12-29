using System.Globalization;
using System.Text;

namespace Engine.Json;

/// <summary>Null.</summary>
public sealed class JsonNull : JsonValue
{
    /// <inheritdoc/>
    public override bool Same(JsonValue other) => other is JsonNull;

    /// <summary>Writes the word null.</summary>
    /// <param name="text">What it is added to the end of.</param>
    /// <param name="level">Passed over: a word begins no line.</param>
    internal override void Write(StringBuilder text, int level) => text.Append("null");
}
