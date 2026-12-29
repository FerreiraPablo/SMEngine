using Engine.Actors;
using Engine.Shared;

namespace Engine.Input;

/// <summary>
/// The way away from a wall, held for a player launched from it: for some played updates after, the way they then face is
/// held in place of whatever the player holds across, so that a hold toward the wall, which a thumb on a stick cannot let
/// go of in time, does not steer them back into it (#4854). A scheme keeps one, and asks it once each played update.
/// </summary>
/// <param name="updates">For how many played updates the way away is held.</param>
public sealed class HeldAway(int updates)
{
    /// <summary>The way away from the wall last launched from, and the played updates left that it is held for.</summary>
    private (Facing Away, int Updates) _held;

    /// <summary><paramref name="input"/> while the way away is held; asked once each played update, which counts the hold down.</summary>
    /// <param name="input">The commands as settled so far.</param>
    /// <param name="launched">The way the player was launched away from a wall as this update began; none where they were not.</param>
    public GameInput In(GameInput input, Facing? launched)
    {
        ArgumentNullException.ThrowIfNull(input);
        if (launched is { } away)
            _held = (away, updates);
        if (_held.Updates <= 0)
            return input;
        _held.Updates--;
        GameAction held = _held.Away == Facing.Right ? GameAction.Right : GameAction.Left;
        return input.Without(GameAction.Left).Without(GameAction.Right).With([held], []);
    }
}
