namespace Engine.Json;

/// <summary>
/// A class written to and read from JSON. The class is <c>partial</c>, and the generator adds to it
/// <c>Serialize()</c>, which writes it, and <c>Deserialize(string)</c>, which fills it from what was written.
/// </summary>
/// <remarks>
/// Every settable property the class declares is written and read, unless it is marked <see cref="JsonIgnoreAttribute"/>,
/// and with it those of the serializable classes it derives from. A property's type is a primitive, a string, an enum, a
/// collection of them (an array, a list or a dictionary), a class marked <see cref="JsonSerializableAttribute"/>, or a
/// type that names its own converter (<see cref="JsonConverterAttribute"/>). Each property is named in snake case
/// (<c>PadClosingSound</c> is <c>pad_closing_sound</c>) unless <see cref="JsonNameAttribute"/> names it otherwise.
/// A property whose type is nullable may be missing, and is not written while it is null; any other must be there.
/// A name the class does not have is an error, unless the class is marked <see cref="JsonTolerantAttribute"/>.
/// </remarks>
[AttributeUsage(AttributeTargets.Class, Inherited = false)]
public sealed class JsonSerializableAttribute : Attribute;
