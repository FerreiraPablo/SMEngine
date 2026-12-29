namespace Engine.Values;

/// <summary>One pose of a swing: how long it is held, and the box it strikes in, from the player's own place as they face right.</summary>
[Engine.Json.JsonSerializable]
public sealed partial class SwingPoseData
{
    /// <summary>How many updates it is held.</summary>
    public int Updates { get; set; }

    /// <summary>How far ahead of the player's place the box begins; behind, below nought.</summary>
    public int X { get; set; }

    /// <summary>How far below the player's place the box begins; above, below nought.</summary>
    public int Y { get; set; }

    /// <summary>How wide the box is; nought for a pose that strikes nothing.</summary>
    public int Width { get; set; }

    /// <summary>How tall the box is; nought for a pose that strikes nothing.</summary>
    public int Height { get; set; }
}
