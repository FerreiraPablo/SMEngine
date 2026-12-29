namespace Engine.Mods;

/// <summary>
/// What data and code call things by: a class of named constants, or a choice, told of in the reference under
/// <paramref name="title"/> (#5074), with whatever else has the same one.
/// </summary>
/// <param name="title">The heading the names are listed under in the reference.</param>
[AttributeUsage(AttributeTargets.Class | AttributeTargets.Struct | AttributeTargets.Enum, Inherited = false)]
public sealed class ModNamesAttribute(string title) : Attribute
{
    /// <summary>What the list is headed.</summary>
    public string Title { get; } = title;
}
