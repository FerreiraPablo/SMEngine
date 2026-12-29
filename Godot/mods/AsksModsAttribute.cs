namespace Engine.Mods;

/// <summary>
/// The code of a thing that stands in for a mod's (<see cref="ModStandInAttribute"/>) is asked this, by
/// <paramref name="name"/>, or by its own name in lower-case words joined by underscores: code without a function of the
/// name does as the base does. Its summary is what the makers of mods read.
/// </summary>
/// <param name="name">What code calls the function that answers it; null for its own name so written.</param>
[AttributeUsage(AttributeTargets.Property | AttributeTargets.Method)]
public sealed class AsksModsAttribute(string? name = null) : Attribute
{
    /// <summary>What code calls it.</summary>
    public string? Name { get; } = name;
}
