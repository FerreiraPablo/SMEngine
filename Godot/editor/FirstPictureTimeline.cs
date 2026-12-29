using Engine.Actors;
using Engine.Actors.Components;
using Engine.Content;
using Engine.World;
using Godot;
using Engine.Json;

namespace Engine.Editor;

/// <summary>A timeline of a definition, for its steps.</summary>
[JsonSerializable]
[JsonTolerant]
internal sealed partial class FirstPictureTimeline
{
    /// <summary>Its steps.</summary>
    public List<FirstPictureStep>? Steps { get; set; }
}
