using Engine.Actors;
using Engine.Actors.Components;
using Engine.Content;
using Engine.World;
using Godot;
using Engine.Json;

namespace Engine.Editor;

/// <summary>A step of a timeline, for its picture.</summary>
[JsonSerializable]
[JsonTolerant]
internal sealed partial class FirstPictureStep
{
    /// <summary>Its picture.</summary>
    public string? Picture { get; set; }
}
