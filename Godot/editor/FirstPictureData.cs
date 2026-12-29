using Engine.Actors;
using Engine.Actors.Components;
using Engine.Content;
using Engine.World;
using Godot;
using Engine.Json;

namespace Engine.Editor;

/// <summary>What a definition, or a timeline's file, says of the picture it is first seen by (<see cref="FirstPicture"/>); the rest of it is passed over.</summary>
[JsonSerializable]
[JsonTolerant]
internal sealed partial class FirstPictureData
{
    /// <summary>Its timelines, by name, in its order.</summary>
    public Dictionary<string, FirstPictureTimeline>? Timelines { get; set; }

    /// <summary>The file of its one timeline.</summary>
    public string? Timeline { get; set; }

    /// <summary>The steps of a timeline's file.</summary>
    public List<FirstPictureStep>? Steps { get; set; }

    /// <summary>Its one picture.</summary>
    public string? Picture { get; set; }

    /// <summary>Where its picture is drawn from its place.</summary>
    public FirstPictureOffset? PictureOffset { get; set; }
}
