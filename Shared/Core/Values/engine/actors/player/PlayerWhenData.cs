namespace Engine.Values;

/// <summary>
/// A question asked of the player as they are on an update: everything it gives must hold, and one that gives nothing
/// always holds.
/// </summary>
[Engine.Json.JsonSerializable]
public sealed partial class PlayerWhenData
{
    /// <summary>Whether their head must be under the room's liquid, or must not be; none for either.</summary>
    public bool? Submerged { get; set; }

    /// <summary>Whether their feet must be in the room's liquid, or must not be; none for either.</summary>
    public bool? InLiquid { get; set; }

    /// <summary>The medium they must be moving in, by its name; none for any.</summary>
    public string? Medium { get; set; }

    /// <summary>Whether they must be on the ground, or must not be; none for either.</summary>
    public bool? OnGround { get; set; }

    /// <summary>What they must be able to do, by its name in the inventory; none for nothing.</summary>
    public string? Can { get; set; }
}
