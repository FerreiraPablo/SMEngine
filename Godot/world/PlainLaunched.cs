namespace Engine.World;

/// <summary>
/// The plain keeping of what a room's enemies launch and leave: each counts one, none is made past the most where
/// there is one, and they take their turns in the order they were made, those that were there as the turns began.
/// </summary>
public sealed class PlainLaunched : LaunchedThings
{
    private readonly List<IRoomEntity> _kept = [];
    private readonly int _most;

    /// <summary>A keeping of at most <paramref name="most"/> things, or of any number when it is zero.</summary>
    public PlainLaunched(int most = 0)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(most);
        _most = most;
    }

    /// <inheritdoc/>
    public override bool HasRoom => _most == 0 || _kept.Count < _most;

    /// <inheritdoc/>
    public override bool TryAdd(IRoomEntity thing)
    {
        ArgumentNullException.ThrowIfNull(thing);
        if (!HasRoom)
            return false;
        _kept.Add(thing);
        return true;
    }

    /// <inheritdoc/>
    public override bool Has(IRoomEntity thing) => _kept.Contains(thing);

    /// <inheritdoc/>
    public override void Replace(IRoomEntity leaving, IRoomEntity taking)
    {
        ArgumentNullException.ThrowIfNull(taking);
        int at = _kept.IndexOf(leaving);
        if (at < 0)
            throw new InvalidOperationException("Something not kept among what the enemies launch and leave was to be replaced there.");
        _kept[at] = taking;
    }

    /// <inheritdoc/>
    public override void Remove(IRoomEntity thing) => _kept.Remove(thing);

    /// <inheritdoc/>
    public override IReadOnlyList<IRoomEntity> InTurn() => [.. _kept];

    /// <inheritdoc/>
    public override void TakeTurns(Action<IRoomEntity> turn)
    {
        ArgumentNullException.ThrowIfNull(turn);
        foreach (IRoomEntity thing in InTurn())
            turn(thing);
    }
}
