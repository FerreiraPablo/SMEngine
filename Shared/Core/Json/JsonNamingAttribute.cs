namespace Engine.Json;

/// <summary>
/// The case a serializable class's property names and enum values are written in, where it is not snake case. A
/// dictionary's text keys are written as they are, whatever the case.
/// </summary>
/// <param name="naming">How the class's own names and values are spelt; a class it holds goes by its own mark.</param>
[AttributeUsage(AttributeTargets.Class, Inherited = false)]
public sealed class JsonNamingAttribute(JsonCase naming) : Attribute
{
    /// <summary>The case.</summary>
    public JsonCase Naming { get; } = naming;
}
