namespace Engine.Values;

/// <summary>How the player gains and loses speed across in one state of moving.</summary>
[Engine.Json.JsonSerializable]
public sealed partial class MoveData
{
    /// <summary>The speed gained each update, in pixels.</summary>
    public double Acceleration { get; set; }

    /// <summary>The speed gained no more than.</summary>
    public double TopSpeed { get; set; }

    /// <summary>The speed lost each update once nothing moves the player on.</summary>
    public double Deceleration { get; set; }

    /// <summary>
    /// The speed gained each update the player travels down sloped ground, and lost each update they travel up it; none
    /// for values a slope changes nothing of. With it, a speed past the top speed is not cut to it at once: it loses
    /// the deceleration each update until it is there.
    /// </summary>
    public double? SlopeAcceleration { get; set; }

    /// <summary>The most speed a slope's gain takes the player to; none for the top speed.</summary>
    public double? SlopeTopSpeed { get; set; }
}
