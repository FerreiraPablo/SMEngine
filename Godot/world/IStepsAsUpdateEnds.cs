namespace Engine.World;

/// <summary>
/// A room's condition (<see cref="RoomEffect"/>) with a step to take as each update of the room ends, once everything
/// that may start it or tell it something has run, so that it shows on that same update what it was told. The room
/// calls it there while it is active, unless its group is held still.
/// </summary>
public interface IStepsAsUpdateEnds
{
    /// <summary>Plays its step of the end of one update of <paramref name="room"/>.</summary>
    /// <param name="room">The room it is a condition of.</param>
    void StepAsUpdateEnds(Room room);
}
