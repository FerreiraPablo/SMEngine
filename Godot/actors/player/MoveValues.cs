using Engine.Content;
using Engine.Shared;
using Godot;

namespace Engine.Actors;

/// <summary>
/// How fast the player moves across while doing one thing in one medium: the speed gained each update while steered,
/// the most speed that reaches, and the speed lost each update while slowing.
/// </summary>
[GlobalClass]
public partial class MoveValues : Resource
{
    /// <summary>The speed gained each update while steering, as a number of pixels.</summary>
    [Export]
    public double Acceleration { get; set; }

    /// <summary>The most speed steering reaches.</summary>
    [Export]
    public double TopSpeed { get; set; }

    /// <summary>The speed lost each update while slowing: unsteered on the ground, and reversing.</summary>
    [Export]
    public double Deceleration { get; set; }

    /// <summary>The speed gained each update, exactly.</summary>
    public Pixels Gain => Pixels.FromNumber(Acceleration);

    /// <summary>The most speed steering reaches, exactly.</summary>
    public Pixels Top => Pixels.FromNumber(TopSpeed);

    /// <summary>The speed lost each update, exactly.</summary>
    public Pixels Loss => Pixels.FromNumber(Deceleration);

    /// <summary>
    /// The speed gained each update travelling down sloped ground, and lost travelling up it, as a number of pixels;
    /// nought for values a slope changes nothing of (<see cref="Engine.Values.MoveData.SlopeAcceleration"/>).
    /// </summary>
    [Export]
    public double SlopeAcceleration { get; set; }

    /// <summary>The most speed a slope's gain reaches; nought for the top speed.</summary>
    [Export]
    public double SlopeTopSpeed { get; set; }

    /// <summary>Whether a slope changes the speed these values give.</summary>
    public bool ChangesOnSlopes => SlopeAcceleration > 0;

    /// <summary>The speed a slope gives or takes each update, exactly.</summary>
    public Pixels SlopeGain => Pixels.FromNumber(SlopeAcceleration);

    /// <summary>The most speed a slope's gain reaches, exactly.</summary>
    public Pixels SlopeTop => Pixels.FromNumber(SlopeTopSpeed > 0 ? SlopeTopSpeed : TopSpeed);

    /// <summary>Values like these in every number, their own.</summary>
    public MoveValues Copied() => new()
    {
        Acceleration = Acceleration, TopSpeed = TopSpeed, Deceleration = Deceleration, SlopeAcceleration = SlopeAcceleration, SlopeTopSpeed = SlopeTopSpeed,
    };

    /// <summary>The values <paramref name="data"/> writes.</summary>
    /// <param name="data">What a player's data file gives for one state of moving.</param>
    public static MoveValues From(Engine.Values.MoveData data)
    {
        ArgumentNullException.ThrowIfNull(data);
        return new()
        {
            Acceleration = data.Acceleration, TopSpeed = data.TopSpeed, Deceleration = data.Deceleration,
            SlopeAcceleration = data.SlopeAcceleration ?? 0, SlopeTopSpeed = data.SlopeTopSpeed ?? 0,
        };
    }

}
