namespace Engine.Values;

/// <summary>A difficulty (<see cref="DifficultiesValues.Difficulties"/>): the fact a file on it records, and what it scales.</summary>
[Engine.Json.JsonSerializable]
public sealed partial class DifficultyData
{
    /// <summary>The fact a game on this difficulty records as it begins.</summary>
    public string Fact { get; set; } = "";

    /// <summary>What the damage of a hit on the player is scaled by, before anything of the player's lessens it; as it is when not given.</summary>
    public ScalingData? DamageTaken { get; set; }

    /// <summary>What the damage of a hit of the player's on an enemy is scaled by; as it is when not given.</summary>
    public ScalingData? DamageDealt { get; set; }

    /// <summary>The kinds of hit whose damage on an enemy is scaled; every kind when not given.</summary>
    public List<string>? DamageDealtBy { get; set; }

    /// <summary>What a drop gives of each amount, by the amount it adds to: its quantity scaled, or no drop at all where it is scaled by nothing.</summary>
    public Dictionary<string, ScalingData>? Drops { get; set; }
}
