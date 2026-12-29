namespace Engine.Values;

/// <summary>The hit the player's body delivers through a dodge, to each thing it passes through once.</summary>
[Engine.Json.JsonSerializable]
public sealed partial class DodgeHitData
{
    /// <summary>How much damage it does before its target's reaction.</summary>
    public int Damage { get; set; }

    /// <summary>The kinds it carries, by name.</summary>
    public List<string> Kinds { get; set; } = [];

    /// <summary>How many pixels an update what it hurts is pushed back; none for no knockback.</summary>
    public double? Knockback { get; set; }

    /// <summary>How many updates what it hurts is pushed back for; none for no knockback.</summary>
    public int? KnockbackUpdates { get; set; }
}
