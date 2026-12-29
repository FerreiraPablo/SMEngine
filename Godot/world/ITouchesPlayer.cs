namespace Engine.World;

/// <summary>
/// Something that tries its own touch against the player in its own turn: an enemy, and a shot. A player whose body
/// is an attack strikes it there, as its touch is tried, and nowhere else.
/// </summary>
public interface ITouchesPlayer
{
    /// <summary>
    /// Whether its touch on a player whose body is an attack is the player's attack on it and never its own on the
    /// player, whatever it makes of the hit. Otherwise its touch does nothing only when the hit hurt or destroyed it.
    /// </summary>
    bool TouchIsPlayersAttack { get; }
}
