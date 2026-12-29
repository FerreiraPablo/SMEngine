namespace Engine.Values;

/// <summary>A condition a hit of some kind puts the player in as it hurts them.</summary>
[Engine.Json.JsonSerializable]
public sealed partial class HitConditionData
{
    /// <summary>The condition, by its name in the player's values.</summary>
    public string Condition { get; set; } = "";

    /// <summary>How many updates it holds for.</summary>
    public int Updates { get; set; }
}
