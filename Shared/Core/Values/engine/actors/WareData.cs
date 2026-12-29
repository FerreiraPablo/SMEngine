namespace Engine.Values;

/// <summary>One thing a shop sells: what it costs and what the buyer gets.</summary>
[Engine.Json.JsonSerializable]
public sealed partial class WareData
{
    /// <summary>What it costs: how much of each currency, by the amount's name. All of it is paid, or nothing is bought.</summary>
    public Dictionary<string, int> Price { get; set; } = [];

    /// <summary>What the buyer gets.</summary>
    public ItemEffectData Gives { get; set; } = new();
}
