using Engine.Shared;

namespace Engine.Actors;

/// <summary>A state of a game's own that says which of the player's looks shows it.</summary>
public interface IPlayerLook
{
    /// <summary>The name of the look: the first part of the name of the timeline that shows the state.</summary>
    string Look { get; }
}
