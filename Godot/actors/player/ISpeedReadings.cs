using Engine.Shared;

namespace Engine.Actors;

/// <summary>
/// How the player's speed is read against its limits, and against what asks how fast they move up or down. The engine has no
/// reading of its own: the game supplies one through its <see cref="Core.GameDefinition"/>.
/// </summary>
public interface ISpeedReadings
{
    /// <summary>Whether a speed that has just gained is past the top speed, so that the top speed replaces it.</summary>
    /// <param name="speed">The speed across as the gain has left it, in pixels an update.</param>
    /// <param name="top">The top speed of the move values the player goes by.</param>
    bool IsPastTop(Pixels speed, Pixels top);

    /// <summary>Whether a dash has reached its cap, so that the cap holds it and it gains no more.</summary>
    /// <param name="dash">The dash's speed, which is added to the player's own, in pixels an update.</param>
    /// <param name="cap">The most a dash may add.</param>
    bool IsAtCap(Pixels dash, Pixels cap);

    /// <summary>
    /// Whether a speed up or down reads as at least <paramref name="whole"/> whole pixels an update, for a player
    /// on <paramref name="course"/>: gravity may have worn the speed of a rise, or of a player adrift, past rest, so
    /// that they come down while their course is still upward.
    /// </summary>
    /// <param name="down">The speed downward, in pixels an update; less than nothing upward.</param>
    /// <param name="course">The course the player is on, or came down on.</param>
    /// <param name="whole">The whole pixels it must read as.</param>
    bool ReachesWhole(Pixels down, Course course, int whole);
}
