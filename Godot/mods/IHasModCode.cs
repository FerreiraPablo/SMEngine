using System.Diagnostics.CodeAnalysis;
using Engine.Collision;
using Engine.Content;
using Engine.Scripting;
using Engine.Shared;
using Godot;

namespace Engine.Mods;

/// <summary>A thing whose data may name a mod's code, once it knows its data.</summary>
internal interface IHasModCode
{
    /// <summary>What the code is read from, and its file, empty for none; null while the thing does not know its data yet.</summary>
    (ContentLibrary Content, string File)? ModCode { get; }
}
