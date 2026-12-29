using Engine.Core;
using Godot;
using Engine.Shared;

namespace Engine.Input;

/// <summary>What a control laid over play is shaped as, and so what it gives.</summary>
public enum TouchShape
{
    /// <summary>A round button, held while a finger is on it.</summary>
    Round,

    /// <summary>A long button, wide enough for its words.</summary>
    Long,

    /// <summary>A d-pad: the inputs up, down, left and right, pushed any of eight ways from its middle.</summary>
    Pad,

    /// <summary>A stick, pulled some way from its middle, and so far.</summary>
    Stick,
}
