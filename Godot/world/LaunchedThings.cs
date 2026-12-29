namespace Engine.World;

/// <summary>
/// The keeping of what a room's enemies launch and leave behind: their shots, the remains of the destroyed, the
/// pickups dropped and the effects left to count among them. It says whether one more may be made, which are in play,
/// and in what order they take their turns. A room asks it as each is made, handed on and ended, and for the turns.
/// </summary>
/// <remarks>
/// The plain keeping is <see cref="PlainLaunched"/>: a count, with a most where the game gives one, and turns in the
/// order of making. A game that keeps them another way gives its own (<see cref="Core.GameDefinition.LaunchedIn"/>).
/// </remarks>
public abstract class LaunchedThings
{
    /// <summary>Whether one more may be made now.</summary>
    public abstract bool HasRoom { get; }

    /// <summary>Takes <paramref name="thing"/> in as it is made. Returns whether there was room for it.</summary>
    public abstract bool TryAdd(IRoomEntity thing);

    /// <summary>Whether <paramref name="thing"/> is kept here.</summary>
    public abstract bool Has(IRoomEntity thing);

    /// <summary>Has <paramref name="taking"/> kept where <paramref name="leaving"/> was, which is kept no more.</summary>
    /// <exception cref="InvalidOperationException">The thing leaving is not kept here.</exception>
    public abstract void Replace(IRoomEntity leaving, IRoomEntity taking);

    /// <summary>Lets go of <paramref name="thing"/> as it ends, if it is kept here.</summary>
    public abstract void Remove(IRoomEntity thing);

    /// <summary>Everything kept, in the order of their turns, as it stands now.</summary>
    public abstract IReadOnlyList<IRoomEntity> InTurn();

    /// <summary>Gives each thing kept its turn.</summary>
    public abstract void TakeTurns(Action<IRoomEntity> turn);

    /// <summary>
    /// Whether <paramref name="thing"/>, just taken in while the turns are being taken, has what is left of the turn
    /// under way: it then waits for the next update for a turn of its own. Plainly never.
    /// </summary>
    public virtual bool HasTurnUnderWay(IRoomEntity thing) => false;

    /// <summary>Told that the room is left. Plainly nothing comes of it.</summary>
    public virtual void RoomLeft()
    {
    }
}
