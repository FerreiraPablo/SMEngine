using Engine.Content;
using Engine.Shared;
using Godot;

namespace Engine.Ui;

/// <summary>One thing a <see cref="Stage"/> shows.</summary>
/// <param name="role">What it is called on its stage.</param>
/// <param name="sprite">What shows it.</param>
public sealed class StageActor(string role, CinematicSprite sprite)
{
    /// <summary>What it is called on its stage.</summary>
    public string Role => role;

    /// <summary>What shows it: its place, its speed and its picture.</summary>
    public CinematicSprite Sprite => sprite;

    /// <summary>How it moves: called each update before its picture plays; null for one that only plays its picture and goes by its speed.</summary>
    public Action<StageActor>? Motion { get; set; }
}
