namespace Engine.Json;

/// <summary>The name a property is written under, where it is not its name in snake case.</summary>
/// <param name="name">What the file calls the property, taken as it is whatever the class's case.</param>
[AttributeUsage(AttributeTargets.Property)]
public sealed class JsonNameAttribute(string name) : Attribute
{
    /// <summary>The name written.</summary>
    public string Name { get; } = name;
}
