using Engine.Mods;

namespace Engine.Looks;

/// <summary>
/// A message on a band, as a look of a message sees it (#5469): each thing asked of it is worked out as it is asked, and there is
/// nothing to change. The game that shows its messages so says what its band holds.
/// </summary>
[ModKind("seen_message", ForLooks = true)]
public abstract partial class SeenMessage : IViewOf
{
    /// <inheritdoc/>
    public abstract Godot.GodotObject Seen { get; }

    /// <summary>Whether it is an item's message, shown as one is taken, and not a notice, as a station's.</summary>
    [ForMods]
    public abstract bool IsItem { get; }

    /// <summary>Its lines of words, from its top, each where it lies on the standard screen: they stay as they are while it shows, but for the colours of a question's answers.</summary>
    [ForMods]
    public abstract IReadOnlyList<MessageLine> Lines { get; }

    /// <summary>How much of each of its lines the band has typed now, from the left, from 0 to 1, in the order of its lines.</summary>
    [ForMods]
    public abstract IReadOnlyList<double> Typed { get; }

    /// <summary>How many updates it stays up, once open, before it can go; 0 for one that can go at once.</summary>
    [ForMods]
    public abstract int HoldsFor { get; }

    /// <summary>How many updates have passed since the band first showed, play being held under it or not.</summary>
    [ForMods]
    public abstract int ShownFor { get; }

    /// <summary>Whether it has begun to close.</summary>
    [ForMods]
    public abstract bool Closing { get; }
}
