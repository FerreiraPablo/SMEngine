namespace Engine.Values;

/// <summary>How a sound holds the channel it sounds on (<see cref="SoundRulesValues.Holds"/>).</summary>
[Engine.Json.JsonSerializable]
public sealed partial class SoundHoldData
{
    /// <summary>How many updates it holds its channel for, from the one it starts on; none for a sound that holds nothing.</summary>
    public int Updates { get; set; }

    /// <summary>Its rank: while a channel is held, a sound of a lower rank than its holder's is not heard on it. One of the same rank or a higher cuts in.</summary>
    public int Rank { get; set; }
}
