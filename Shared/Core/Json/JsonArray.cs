using System.Globalization;
using System.Text;

namespace Engine.Json;

/// <summary>An array.</summary>
/// <param name="items">Its values, in order, of any kinds; held as they are, not copied.</param>
public sealed class JsonArray(IReadOnlyList<JsonValue> items) : JsonValue
{
    /// <summary>Its items, in order.</summary>
    public IReadOnlyList<JsonValue> Items { get; } = items ?? throw new ArgumentNullException(nameof(items));

    /// <inheritdoc/>
    public override bool Same(JsonValue other) =>
        other is JsonArray same && same.Items.Count == Items.Count && Items.Zip(same.Items).All(pair => pair.First.Same(pair.Second));

    /// <summary>Writes the array on one line; or, where it holds objects, with each item on a line of its own.</summary>
    /// <param name="text">What it is added to the end of.</param>
    /// <param name="level">How many objects and arrays it lies in: its items stand a level further in.</param>
    internal override void Write(StringBuilder text, int level)
    {
        bool lines = Items.Any(static item => item is JsonObject);
        text.Append('[');
        for (int at = 0; at < Items.Count; at++)
        {
            if (at > 0)
                text.Append(lines ? "," : ", ");
            if (lines)
                WriteLine(text, level + 1);
            Items[at].Write(text, level + 1);
        }

        if (lines)
            WriteLine(text, level);
        text.Append(']');
    }
}
