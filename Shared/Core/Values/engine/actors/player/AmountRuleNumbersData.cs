namespace Engine.Values;

/// <summary>A rule's numbers while the player can do something.</summary>
[Engine.Json.JsonSerializable]
public sealed partial class AmountRuleNumbersData
{
    /// <summary>What the player must be able to do for these to stand, by its name in the inventory.</summary>
    public string Needs { get; set; } = "";

    /// <summary>How much is taken each time it drains; none for the rule's own.</summary>
    public int? Drain { get; set; }

    /// <summary>How many updates of draining pass from one taking to the next; none for the rule's own.</summary>
    public int? DrainEvery { get; set; }

    /// <summary>How much is put back each time it fills; none for the rule's own.</summary>
    public int? Fill { get; set; }

    /// <summary>How many updates of filling pass from one putting back to the next; none for the rule's own.</summary>
    public int? FillEvery { get; set; }
}
