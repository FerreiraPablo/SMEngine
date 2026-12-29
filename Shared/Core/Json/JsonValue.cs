using System.Globalization;
using System.Text;

namespace Engine.Json;

/// <summary>
/// A JSON value held whole, for what is free in form: the settings of a thing placed in a room, whose names are its
/// kind's, and the values a mod's code gives itself. Whatever has one form is a class the generated code reads instead.
/// </summary>
public abstract class JsonValue
{
    /// <summary>The line of its document it begins on; 0 for one made by the program.</summary>
    public int Line { get; init; }

    /// <summary>The document <paramref name="text"/>, whole.</summary>
    /// <param name="text">One JSON value of any kind, with nothing after it but space and comments.</param>
    /// <exception cref="JsonReadException">It is not JSON, or an object of it gives a key twice.</exception>
    public static JsonValue Parse(string text)
    {
        var reader = new JsonReader(text);
        JsonValue value = reader.ReadValue();
        reader.End();
        return value;
    }

    /// <summary>The same value whatever it was written as: the same text, number, truth or null, or the same of each member in order.</summary>
    /// <param name="other">The value compared with; one of another kind is never the same.</param>
    public abstract bool Same(JsonValue other);

    /// <summary>
    /// The value as JSON laid out to be read and edited by hand: each member of an object on a line of its own, indented
    /// by a space a level, and an array on one line unless it holds objects. The same text for the same value, always.
    /// </summary>
    public override string ToString()
    {
        var text = new StringBuilder();
        Write(text, 0);
        return text.ToString();
    }

    /// <summary>Writes the value as <see cref="ToString"/> lays it out, from wherever the line has got to.</summary>
    /// <param name="text">What it is added to the end of.</param>
    /// <param name="level">How many objects and arrays it lies in, which each line of its own is indented by.</param>
    internal abstract void Write(StringBuilder text, int level);

    /// <summary>Begins a new line, indented by a space a level.</summary>
    /// <param name="text">What the line is added to the end of.</param>
    /// <param name="level">How many objects and arrays what comes next on the line lies in.</param>
    internal static void WriteLine(StringBuilder text, int level) => text.Append('\n').Append(' ', level);

    /// <summary>Writes text in quotes with its escapes, as <see cref="JsonWriter"/> does.</summary>
    /// <param name="text">What it is added to the end of.</param>
    /// <param name="value">The words themselves, or a member's name.</param>
    internal static void WriteText(StringBuilder text, string value)
    {
        var writer = new JsonWriter(indented: false);
        writer.String(value);
        text.Append(writer);
    }
}
