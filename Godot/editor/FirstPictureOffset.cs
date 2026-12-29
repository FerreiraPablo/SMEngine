using Engine.Actors;
using Engine.Actors.Components;
using Engine.Content;
using Engine.World;
using Godot;
using Engine.Json;

namespace Engine.Editor;

/// <summary>Where a picture is drawn from a thing's place.</summary>
[JsonSerializable]
[JsonTolerant]
internal sealed partial class FirstPictureOffset
{
    /// <summary>Across.</summary>
    public double X { get; set; }

    /// <summary>Down.</summary>
    public double Y { get; set; }
}
