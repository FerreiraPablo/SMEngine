namespace Engine.Mods;

/// <summary>
/// What code gives for things of this kind, written out as Luau's own types, for a kind whose code is given and gives tables,
/// which do not cross by themselves (<see cref="ModValues"/>): the class calls it through code of its own.
/// </summary>
/// <param name="luau">The types as Luau writes them, with their comments.</param>
[AttributeUsage(AttributeTargets.Class, Inherited = false)]
public sealed class ModCodeTypesAttribute(string luau) : Attribute
{
    /// <summary>The types, with their comments.</summary>
    public string Luau { get; } = luau;
}
