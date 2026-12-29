namespace Engine.Values;

/// <summary>A scaling of a whole amount: so many times it, over so many.</summary>
[Engine.Json.JsonSerializable]
public sealed partial class ScalingData
{
    /// <summary>What the amount is multiplied by.</summary>
    public int Times { get; set; }

    /// <summary>What it is then divided by; one when not given.</summary>
    public int? Over { get; set; }

    /// <summary>Whether what is left over of the division rounds the answer up; it is cut off when not given.</summary>
    public bool? RoundsUp { get; set; }
}
