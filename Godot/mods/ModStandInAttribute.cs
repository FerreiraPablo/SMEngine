namespace Engine.Mods;

/// <summary>
/// This class stands in for what a mod's code is: each member of its bases marked <see cref="AsksModsAttribute"/> is asked
/// of the code, through the class's own <see cref="ModPart"/>, which it names <c>Code</c>; and so is each partial method of
/// its own so marked.
/// </summary>
[AttributeUsage(AttributeTargets.Class, Inherited = false)]
public sealed class ModStandInAttribute : Attribute;
