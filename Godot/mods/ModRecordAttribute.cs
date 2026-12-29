namespace Engine.Mods;

/// <summary>
/// Values of this record or class cross to mods' code as tables, field by field (#5242): each of its public properties
/// that crosses is a field, by its name in lower-case words joined by underscores, and its type is written out for code
/// as <paramref name="name"/>. A value code gives back is read field by field, and one lacking a field, or giving one
/// of another type, is refused, naming it.
/// </summary>
/// <param name="name">What code and its reference call the record.</param>
[AttributeUsage(AttributeTargets.Class, Inherited = false)]
public sealed class ModRecordAttribute(string name) : Attribute
{
    /// <summary>What code and its reference call the record.</summary>
    public string Name { get; } = name;
}
