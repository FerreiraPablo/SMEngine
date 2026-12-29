using Engine.Content;
using Engine.Core;
using Engine.Values;

namespace Engine.Actors;

/// <summary>
/// An item the player holds a number of and uses up one at a time, as its data file has it: the amount of the
/// inventory that counts it, and what one does when used.
/// <code>
/// { "amount": "potions", "when_used": { "adds": { "energy": 50 } } }
/// </code>
/// How many the player holds is that amount, which is picked up, dropped by enemies, bought and saved as any amount
/// is. When and from where one is used is the game's: its screen or its play calls <see cref="Use"/>.
/// </summary>
public sealed class CountedItem
{
    /// <summary>What the file gives.</summary>
    private readonly CountedItemData _data;

    /// <summary>One that is as <paramref name="data"/> has it.</summary>
    private CountedItem(CountedItemData data) => _data = data;

    /// <summary>The amount of the inventory that is how many the player holds.</summary>
    public string Amount => _data.Amount;

    /// <summary>The item the file at <paramref name="path"/> describes.</summary>
    /// <param name="content">The game's content, the mods played with laid over it.</param>
    /// <param name="path">The data file's path within the assets tree.</param>
    /// <exception cref="ContentException">The file cannot be read, or names no amount.</exception>
    public static CountedItem Read(ContentLibrary content, string path)
    {
        ArgumentNullException.ThrowIfNull(content);
        CountedItemData data = content.Data<CountedItemData>(path);
        return data.Amount.Length > 0 ? new CountedItem(data) : throw new ContentException(path, "names no amount that counts it.");
    }

    /// <summary>Uses one, if the player holds one, and returns whether they did: one fewer is held, and what it does is done.</summary>
    /// <param name="inventory">What the player carries.</param>
    /// <param name="progress">What the game remembers.</param>
    public bool Use(Inventory inventory, Progress progress)
    {
        ArgumentNullException.ThrowIfNull(inventory);
        if (inventory.Amount(Amount) < 1 || !inventory.Spend(Amount, 1))
            return false;
        ItemEffect.Apply(_data.WhenUsed, inventory, progress);
        return true;
    }
}
