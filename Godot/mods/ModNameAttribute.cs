namespace Engine.Mods;

/// <summary>Mods' code calls this member of a class it may override (<see cref="ModOverridableAttribute"/>) by <paramref name="name"/>, in place of its own name in lower-case words joined by underscores.</summary>
/// <param name="name">What code calls it.</param>
[AttributeUsage(AttributeTargets.Property | AttributeTargets.Method)]
public sealed class ModNameAttribute(string name) : Attribute
{
    /// <summary>What code calls it.</summary>
    public string Name { get; } = name;
}
