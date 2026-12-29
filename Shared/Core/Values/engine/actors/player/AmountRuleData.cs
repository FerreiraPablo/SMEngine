namespace Engine.Values;

/// <summary>
/// A rule by which one of the player's amounts drains and fills as play goes on, and what follows when there is none
/// of it left to drain: air that is used up under a liquid and comes back above it, say.
/// </summary>
[Engine.Json.JsonSerializable]
public sealed partial class AmountRuleData
{
    /// <summary>The amount, by its name in the inventory.</summary>
    public string Amount { get; set; } = "";

    /// <summary>When it drains; none for one that this rule never drains.</summary>
    public PlayerWhenData? DrainsWhen { get; set; }

    /// <summary>How much is taken each time it drains; none for one.</summary>
    public int? Drain { get; set; }

    /// <summary>How many updates of draining pass from one taking to the next; none for one taken every update.</summary>
    public int? DrainEvery { get; set; }

    /// <summary>When it fills, on an update it does not drain; none for whenever it does not drain.</summary>
    public PlayerWhenData? FillsWhen { get; set; }

    /// <summary>How much is put back each time it fills; none for one that this rule never fills.</summary>
    public int? Fill { get; set; }

    /// <summary>How many updates of filling pass from one putting back to the next; none for one put back every update.</summary>
    public int? FillEvery { get; set; }

    /// <summary>
    /// Other numbers for the rule while the player can do something, the first whose ability they have standing: a
    /// piece of equipment that makes the amount last longer. None for a rule whose numbers nothing changes.
    /// </summary>
    public List<AmountRuleNumbersData>? With { get; set; }

    /// <summary>The hit the player takes while it would drain and there is none left; none for no hit.</summary>
    public AmountEmptyHitData? EmptyHit { get; set; }

    /// <summary>The condition the player is kept in while it would drain and there is none left, by its name in their values; none for none.</summary>
    public string? EmptyCondition { get; set; }
}
