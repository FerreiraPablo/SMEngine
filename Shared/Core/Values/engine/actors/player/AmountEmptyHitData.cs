namespace Engine.Values;

/// <summary>The hit a player takes while an amount would drain and there is none left.</summary>
[Engine.Json.JsonSerializable]
public sealed partial class AmountEmptyHitData
{
    /// <summary>How much damage it does.</summary>
    public int Damage { get; set; }

    /// <summary>The kinds it carries, by name.</summary>
    public List<string> Kinds { get; set; } = [];

    /// <summary>How many updates with none left pass from one hit to the next; none for a hit every update.</summary>
    public int? Every { get; set; }
}
