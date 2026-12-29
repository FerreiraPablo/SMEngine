using Engine.Collision;
using Engine.Shared;

namespace Engine.Actors.Movement;

/// <summary>What a <see cref="Hop"/> along a curve does on meeting something on its way out.</summary>
public enum HopMeeting
{
    /// <summary>It turns to face the other way and starts back to its surface.</summary>
    TurnsBack,

    /// <summary>It starts back to its surface, facing as it did.</summary>
    FallsBack,

    /// <summary>It goes on with its hop, stopped only for that update.</summary>
    GoesOn,
}
