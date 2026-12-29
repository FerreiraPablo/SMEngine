using Engine.Shared;

namespace Engine.Actors.Components;

/// <summary>
/// A tie between the player and an anchor in the room: they move freely while they are within its reach of the anchor,
/// and no further, until it is ended.
/// </summary>
/// <remarks>
/// The anchor is a place (<see cref="Tie(Player, PixelPosition)"/>) or follows a thing
/// (<see cref="Tie(Player, Func{PixelPosition})"/>). The limit is a box about the anchor (<see cref="Limit"/>): the
/// player's place is within it while it is less than each reach from the anchor, as an enemy's senses reckon a reach.
/// Every move of the player's body is stopped at the box's edge as by a wall, by the room's one mover
/// (<see cref="Collision.MoveOptions.KeptWithin"/>), and says the tether stopped it
/// (<see cref="Collision.MoveResult.StoppedByTether"/>). A player beyond the limit, as when the anchor has moved away,
/// is not drawn back: their moves toward it are free and their moves from it stopped. Several may tie the player at
/// once, and they are kept within all of them.
/// It is ended by its holder (<see cref="End"/>); for an enemy's (<see cref="Enemy.NewTether"/>), by the enemy's
/// dying, being frozen or leaving the room, and by a hit of a kind it names landing on the enemy; for a room object's
/// (<see cref="World.RoomObject.NewTether"/>), by the object's leaving the room; and every tether is ended as the
/// player leaves the room. It is drawn as a chain between its two ends, which it places as a chain's rule.
/// </remarks>
public sealed class Tether : IChainRule
{
    /// <summary>Gives the anchor's place while it ties.</summary>
    private Func<PixelPosition>? _anchor;

    /// <summary>How far the player may be from the anchor to either side, in pixels; exactly so far is beyond it.</summary>
    public required int ReachAcross { get; init; }

    /// <summary>How far the player may be from the anchor up or down, in pixels; exactly so far is beyond it.</summary>
    public required int ReachDown { get; init; }

    /// <summary>The kinds of hit that sever it, as a tool that cuts does (<see cref="TakeHit"/>); none for one no hit severs.</summary>
    public IReadOnlyList<string> CutBy { get; init; } = [];

    /// <summary>Where on the player its end is, from their place, as it is drawn.</summary>
    public PixelOffset TiedAt { get; init; }

    /// <summary>The player it ties; null while it ties no one.</summary>
    public Player? Tied { get; private set; }

    /// <summary>Whether it ties the player.</summary>
    public bool Ties => Tied is not null;

    /// <summary>Raised as it ends, however it came to.</summary>
    public event Action? Ended;

    /// <summary>Where its anchor is now.</summary>
    /// <exception cref="InvalidOperationException">It ties no one.</exception>
    public PixelPosition Anchor => (_anchor ?? throw new InvalidOperationException("A tether that ties no one has no anchor."))();

    /// <summary>The pixels the player's place is kept within now: a box about the anchor.</summary>
    /// <exception cref="InvalidOperationException">It ties no one.</exception>
    public PixelRect Limit
    {
        get
        {
            PixelPosition anchor = Anchor;
            return new PixelRect(anchor.X.Whole - ReachAcross + 1, anchor.Y.Whole - ReachDown + 1, ReachAcross * 2 - 1, ReachDown * 2 - 1);
        }
    }

    /// <summary>Ties <paramref name="player"/> to the place <paramref name="anchor"/>.</summary>
    /// <param name="player">The player.</param>
    /// <param name="anchor">The place, in the room.</param>
    public void Tie(Player player, PixelPosition anchor) => Tie(player, () => anchor);

    /// <summary>Ties <paramref name="player"/> to an anchor that follows a thing.</summary>
    /// <param name="player">The player.</param>
    /// <param name="anchor">Gives the anchor's place whenever it is asked, as the place of the thing it follows.</param>
    /// <exception cref="InvalidOperationException">It ties someone already, or has a reach that is not more than nothing.</exception>
    public void Tie(Player player, Func<PixelPosition> anchor)
    {
        ArgumentNullException.ThrowIfNull(player);
        ArgumentNullException.ThrowIfNull(anchor);
        if (Ties)
            throw new InvalidOperationException("A tether that ties the player cannot tie them again before it is ended.");
        if (ReachAcross <= 0 || ReachDown <= 0)
            throw new InvalidOperationException($"A tether's reach is more than nothing each way, and this one's is {ReachAcross} across and {ReachDown} down.");
        _anchor = anchor;
        Tied = player;
        player.NoteTiedBy(this);
    }

    /// <summary>Ends it: the player is tied by it no longer. Nothing while it ties no one.</summary>
    public void End()
    {
        if (Tied is not { } player)
            return;
        Tied = null;
        _anchor = null;
        player.NoteUntiedBy(this);
        Ended?.Invoke();
    }

    /// <summary>A hit has landed on it, or on what holds it: one of a kind that severs it (<see cref="CutBy"/>) ends it.</summary>
    /// <param name="hit">The hit.</param>
    /// <returns>Whether the hit severed it.</returns>
    public bool TakeHit(Hit hit)
    {
        if (!Ties || !CutBy.Any(kind => hit.Carries(new HitKind(kind))))
            return false;
        End();
        return true;
    }

    /// <summary>Places a chain's links between its two ends, the anchor and the player; all at no place of their own while it ties no one, left where they were.</summary>
    /// <param name="links">The links of the chain it is drawn as.</param>
    public void Place(IReadOnlyList<ChainLink> links)
    {
        if (Tied is { } player)
            new ChainSpan { From = Anchor, To = player.Position + TiedAt }.Place(links);
    }
}
