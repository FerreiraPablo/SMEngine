namespace Engine.World;

/// <summary>
/// One of the room's objects that keeps the last hit the shots left it and takes it once the player's shots have all
/// moved, before the player moves, unless the room's objects are held still.
/// </summary>
public interface ITakesLastHit
{
    /// <summary>Takes the last hit that came to it, if one waits.</summary>
    void TakeLastHit();
}
