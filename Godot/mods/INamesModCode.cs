using System.Diagnostics.CodeAnalysis;
using Engine.Collision;
using Engine.Content;
using Engine.Scripting;
using Engine.Shared;
using Godot;

namespace Engine.Mods;

/// <summary>
/// Whose data names mods' code for what is made for them and has no data of its own, as a player's states: each class of
/// those that mods' code may override is made by its generated <c>Of</c>, which is given this first.
/// </summary>
public interface INamesModCode
{
    /// <summary>The code named for things of <paramref name="kind"/>, what it is read from and its file; null for none.</summary>
    /// <param name="kind">The kind's name to code.</param>
    (ContentLibrary Content, string File)? CodeFor(string kind);
}
