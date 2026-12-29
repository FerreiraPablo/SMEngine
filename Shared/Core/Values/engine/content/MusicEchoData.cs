namespace Engine.Values;

/// <summary>The echo of a piece written as its notes: each side's is heard on the other, duller each time.</summary>
[Engine.Json.JsonSerializable]
public sealed partial class MusicEchoData
{
    /// <summary>How long after what is played it is heard, in seconds, from 0.001 to 10.</summary>
    public double After { get; set; }

    /// <summary>How many times as loud as what is played it is, 1 at most.</summary>
    public double Gain { get; set; }

    /// <summary>How much of it is echoed again, less than 1; 0 if left out.</summary>
    public double? Again { get; set; }
}
