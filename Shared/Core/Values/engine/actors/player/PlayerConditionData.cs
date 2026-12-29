namespace Engine.Values;

/// <summary>
/// A condition the player may be put in, by its name in their values: what it takes from them while it holds. One that
/// says nothing takes nothing, and is only a fact about them that what shows them, and anything else, may ask.
/// </summary>
[Engine.Json.JsonSerializable]
public sealed partial class PlayerConditionData
{
    /// <summary>Whether it takes their control: what they hold and press asks nothing of them. None for one that leaves it.</summary>
    public bool? TakesControl { get; set; }

    /// <summary>
    /// The actions it swaps, each by name with the one it is read as: left as right and right as left reverses their
    /// steering. None for one that swaps nothing.
    /// </summary>
    public Dictionary<string, string>? Swaps { get; set; }

    /// <summary>
    /// Whether it steers them toward the place it was given as it began: the way toward that place is held for them,
    /// whatever they hold of left and right. None for one that does not.
    /// </summary>
    public bool? SteersToward { get; set; }

    /// <summary>How many times it halves the distance their own movement takes them across each update; none for none.</summary>
    public int? SpeedHalvings { get; set; }

    /// <summary>What it asks to have shown, by a name of the game's own, which only what draws reads; none for nothing.</summary>
    public string? Shows { get; set; }
}
