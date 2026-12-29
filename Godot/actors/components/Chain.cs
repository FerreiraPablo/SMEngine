using Engine.Collision;
using Engine.Shared;
using Godot;

namespace Engine.Actors.Components;

/// <summary>
/// A chain: a number of links, each with a place, a way it points, a visual and a collider of its owner's, placed each
/// update by a rule. A tail, a neck, a body of segments and a stalk are chains.
/// </summary>
/// <remarks>
/// The rule says where the links are (<see cref="IChainRule"/>): behind a leader along the way it came
/// (<see cref="ChainTrail"/>), hanging and swinging from a root (<see cref="ChainSwing"/>), spread between two ends
/// (<see cref="ChainSpan"/>) or along an arc (<see cref="ChainArc"/>). The owner has them placed (<see cref="Place"/>)
/// where in its update it means to, and then has what shows and meets them put there (<see cref="Settle"/>). A link is a
/// part of its owner: what it shows is the owner's to say, and a link that must be something else in the room, a shot
/// say, is the owner's to keep beside it.
/// </remarks>
public sealed class Chain
{
    private readonly ChainLink[] _links;

    /// <summary>A chain of <paramref name="links"/> links placed by <paramref name="rule"/>.</summary>
    public Chain(int links, IChainRule rule)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(links);
        ArgumentNullException.ThrowIfNull(rule);
        Rule = rule;
        _links = [.. Enumerable.Range(0, links).Select(index => new ChainLink(index))];
    }

    /// <summary>The rule that places its links.</summary>
    public IChainRule Rule { get; }

    /// <summary>Its links, in the rule's order.</summary>
    public IReadOnlyList<ChainLink> Links => _links;

    /// <summary>Has the rule place every link for this update.</summary>
    public void Place() => Rule.Place(_links);

    /// <summary>
    /// Puts each link's visual and collider where the link is, as seen from <paramref name="owner"/>, the place of the
    /// actor they are children of, to the whole pixel. A link's visual is hidden as the link comes to be hidden, and
    /// shown as it comes not to be.
    /// </summary>
    public void Settle(PixelPosition owner)
    {
        foreach (ChainLink link in _links)
        {
            PixelOffset from = link.Position - owner;
            if (link.Visual is { } visual)
            {
                // Shown or hidden as the link comes to be: what its owner does to the visual between is left alone.
                if (link.SettledHidden != link.Hidden)
                {
                    visual.SetShown(!link.Hidden);
                    link.SettledHidden = link.Hidden;
                }

                visual.Position = new Vector2(from.X.Whole, from.Y.Whole);
            }

            if (link.Collider is { } collider)
                collider.Rect = new PixelRect(from.X.Whole - link.ColliderReach, from.Y.Whole - link.ColliderReach, link.ColliderReach * 2, link.ColliderReach * 2);
        }
    }

    /// <summary>Tints every link's visual, as its owner's body is tinted.</summary>
    public void Tint(Color colour)
    {
        foreach (ChainLink link in _links)
            link.Visual?.Tint(colour);
    }
}
