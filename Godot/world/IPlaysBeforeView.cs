namespace Engine.World;

/// <summary>
/// A room's sequence (<see cref="RoomSequence"/>) that plays before the view follows the player, and not after: one
/// that moves the player, so that the view follows the move on the same update.
/// </summary>
public interface IPlaysBeforeView
{
}
