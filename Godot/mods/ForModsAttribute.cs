namespace Engine.Mods;

/// <summary>
/// Mods' code may ask for this member, or call it, by <paramref name="name"/>, or by its own name in lower-case words
/// joined by underscores. Its summary is what the makers of mods read.
/// </summary>
/// <param name="name">What code calls it; null for its own name so written.</param>
[AttributeUsage(AttributeTargets.Property | AttributeTargets.Method)]
public sealed class ForModsAttribute(string? name = null) : Attribute
{
    /// <summary>What code calls it.</summary>
    public string? Name { get; } = name;

    /// <summary>Whether code may set the property too, by its name after <c>set_</c>.</summary>
    public bool Settable { get; init; }
}
