using Godot;

namespace Engine.Input;

/// <summary>A way a finger was swiped on a touch screen (#4836, #4837), or none.</summary>
public enum Swipe
{
    /// <summary>No swipe.</summary>
    None,

    /// <summary>Swiped up the screen.</summary>
    Up,

    /// <summary>Swiped down the screen.</summary>
    Down,

    /// <summary>Swiped to the left.</summary>
    Left,

    /// <summary>Swiped to the right.</summary>
    Right,
}
