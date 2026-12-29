using Engine.Content;
using Engine.Core;
using Engine.Values;

namespace Engine.Actors;

/// <summary>What an item's data says it does (<see cref="ItemEffectData"/>), done to a player.</summary>
public static class ItemEffect
{
    /// <summary>Does <paramref name="effect"/>: raises the most of the amounts it expands, adds to those it adds to, gives its equipment and records its facts, in that order.</summary>
    /// <param name="effect">What is done.</param>
    /// <param name="inventory">What the player carries.</param>
    /// <param name="progress">What the game remembers.</param>
    public static void Apply(ItemEffectData effect, Inventory inventory, Progress progress)
    {
        ArgumentNullException.ThrowIfNull(effect);
        ArgumentNullException.ThrowIfNull(inventory);
        ArgumentNullException.ThrowIfNull(progress);
        foreach ((string amount, int by) in effect.Expands ?? [])
            inventory.SetCapacity(amount, inventory.Capacity(amount) + by);
        foreach ((string amount, int quantity) in effect.Adds ?? [])
            inventory.Add(amount, quantity);
        foreach (string equipment in effect.Grants ?? [])
            inventory.Collect(equipment);
        foreach (string fact in effect.Records ?? [])
            progress.Record(fact);
    }

    /// <summary>Whether the player has room for all of every amount <paramref name="effect"/> adds, once it has raised what it raises.</summary>
    /// <param name="effect">What would be done.</param>
    /// <param name="inventory">What the player carries.</param>
    public static bool HasRoomFor(ItemEffectData effect, Inventory inventory)
    {
        ArgumentNullException.ThrowIfNull(effect);
        ArgumentNullException.ThrowIfNull(inventory);
        return (effect.Adds ?? []).All(adds =>
            inventory.Amount(adds.Key) + adds.Value <= inventory.Capacity(adds.Key) + (effect.Expands?.GetValueOrDefault(adds.Key) ?? 0));
    }
}
