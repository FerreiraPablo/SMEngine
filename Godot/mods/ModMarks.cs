namespace Engine.Mods;

/// <summary>
/// Things of this class are known to mods' code (#4979), as things of the kind <paramref name="name"/>: whatever of the
/// class and its bases is marked <see cref="ForModsAttribute"/> is theirs. What joins the two is written from the marks by
/// <c>Shared/Generators/Mods</c>, and the types and the reference of it with them.
/// </summary>
/// <param name="name">What code and its reference call the kind, in lower-case words joined by underscores.</param>
[AttributeUsage(AttributeTargets.Class, Inherited = false)]
public sealed class ModKindAttribute(string name) : Attribute
{
    /// <summary>What code and its reference call the kind.</summary>
    public string Name { get; } = name;

    /// <summary>
    /// Whether things of the kind are a look's (#5311): offered to a look's code alone (<see cref="ModCodeFor.Looks"/>),
    /// which is offered nothing else. What such a kind has gives and takes only things of kinds that are a look's too, so
    /// that a look sees play and cannot touch it; the build fails on one that does otherwise.
    /// </summary>
    public bool ForLooks { get; init; }
}
