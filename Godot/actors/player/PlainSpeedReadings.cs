using Engine.Shared;

namespace Engine.Actors;

/// <summary>The plain reading of the player's speed against its limits, which a game has unless it gives its own: one number compared with another.</summary>
public sealed class PlainSpeedReadings : ISpeedReadings
{
    /// <inheritdoc/>
    public bool IsPastTop(Pixels speed, Pixels top) => speed > top;

    /// <inheritdoc/>
    public bool IsAtCap(Pixels dash, Pixels cap) => dash >= cap;

    /// <summary>Whatever course the player is on, it is how fast they move that is compared.</summary>
    /// <param name="down">The speed, in pixels an update, either way.</param>
    /// <param name="course">The course the player is on, which changes nothing here.</param>
    /// <param name="whole">How many whole pixels an update are to be reached.</param>
    public bool ReachesWhole(Pixels down, Course course, int whole) => down.Abs().Whole >= whole;
}
