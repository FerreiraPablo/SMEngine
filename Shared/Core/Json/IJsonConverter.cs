namespace Engine.Json;

/// <summary>How a type that names its own converter (<see cref="JsonConverterAttribute"/>) is written and read.</summary>
/// <typeparam name="T">The type written and read.</typeparam>
public interface IJsonConverter<T>
{
    /// <summary>Writes <paramref name="value"/>.</summary>
    /// <param name="writer">Where it goes: at the place of one value, of which just one is to be written.</param>
    /// <param name="value">What is written, never null: the generated code writes a null itself.</param>
    static abstract void Write(JsonWriter writer, T value);

    /// <summary>Reads the value the reader is at.</summary>
    /// <param name="reader">The document, before the one value that is to be read whole.</param>
    static abstract T Read(JsonReader reader);
}
