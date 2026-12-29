namespace Engine.Json;

/// <summary>
/// What a serializable class is (<see cref="JsonSerializableAttribute"/>): written as one JSON document and read from one.
/// The generator gives it every class marked so that derives from no other.
/// </summary>
public interface IJsonDocument
{
    /// <summary>This, written as JSON.</summary>
    string Serialize();

    /// <summary>Fills this from <paramref name="json"/>, as <see cref="Serialize"/> writes it.</summary>
    /// <param name="json">The whole document, an object; comments in it are passed over.</param>
    /// <exception cref="JsonReadException">The JSON is not what this is written as.</exception>
    void Deserialize(string json);
}
