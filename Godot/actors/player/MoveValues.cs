using Engine.Shared;

namespace Engine.Actors;

/// <summary>
/// How fast the player moves across while doing one thing in one medium: the speed gained each update while steered,
/// the most speed that reaches, and the speed lost each update while slowing.
/// </summary>
/// <param name="Gain">The speed gained each update while steering.</param>
/// <param name="Top">The most speed steering reaches.</param>
/// <param name="Loss">The speed lost each update while slowing: unsteered on the ground, and reversing.</param>
public sealed record MoveValues(Pixels Gain, Pixels Top, Pixels Loss)
{
    /// <summary>The move values <paramref name="data"/> writes, each a number of pixels turned into an exact speed as it is read.</summary>
    /// <param name="data">The numbers of a data file.</param>
    public static MoveValues From(Engine.Values.MoveData data)
    {
        ArgumentNullException.ThrowIfNull(data);
        return Of(data.Acceleration, data.TopSpeed, data.Deceleration) with
        {
            SlopeGain = Pixels.FromNumber(data.SlopeAcceleration ?? 0), SlopeLimit = Pixels.FromNumber(data.SlopeTopSpeed ?? 0),
        };
    }

    /// <summary>The move values of three numbers of pixels.</summary>
    /// <param name="acceleration">The speed gained each update while steering.</param>
    /// <param name="topSpeed">The most speed steering reaches.</param>
    /// <param name="deceleration">The speed lost each update while slowing.</param>
    public static MoveValues Of(double acceleration, double topSpeed, double deceleration) =>
        new(Pixels.FromNumber(acceleration), Pixels.FromNumber(topSpeed), Pixels.FromNumber(deceleration));

    /// <summary>
    /// The speed gained each update travelling down sloped ground, and lost travelling up it; nothing for values a
    /// slope changes nothing of (<see cref="Engine.Values.MoveData.SlopeAcceleration"/>).
    /// </summary>
    public Pixels SlopeGain { get; init; }

    /// <summary>The most speed a slope's gain reaches, as it is given; nothing for the top speed.</summary>
    public Pixels SlopeLimit { get; init; }

    /// <summary>Whether a slope changes the speed these values give.</summary>
    public bool ChangesOnSlopes => SlopeGain > Pixels.Zero;

    /// <summary>The most speed a slope's gain reaches.</summary>
    public Pixels SlopeTop => SlopeLimit > Pixels.Zero ? SlopeLimit : Top;
}
