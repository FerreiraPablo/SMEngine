namespace Engine.World;

/// <summary>
/// Something a hit can land on that says when a player's shot meets it, where that is not as the shot moves: an enemy,
/// which is met once all the shots have moved unless it is a fitting of the room, and a shot, met then too. Anything
/// else of the room is met as the shot moves.
/// </summary>
public interface IMeetsShots
{
    /// <summary>
    /// Whether a shot meets it as the shot moves, as it meets the room's objects: a fitting of the room, which may lie
    /// within something of the room that stops the shot. Otherwise it is met once all the shots have moved.
    /// </summary>
    bool MetAsShotsMove { get; }

    /// <summary>Whether a shot that ends on its answer is no longer counted among its weapon's live shots while what it leaves plays out.</summary>
    bool FreesShotsEndedOnIt { get; }
}
