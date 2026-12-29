namespace Engine.World;

/// <summary>
/// A room's condition (<see cref="RoomEffect"/>) with a step to take as each update of the room opens, before anyone
/// acts: started or told something during an update, it first shows it on the next. The room calls it there while it
/// is active, unless its group is held still.
/// </summary>
public interface IStepsAsUpdateOpens
{
    /// <summary>Plays its step of the opening of one update of <paramref name="room"/>.</summary>
    /// <param name="room">The room it is a condition of.</param>
    void StepAsUpdateOpens(Room room);
}
