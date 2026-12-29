namespace Engine.World;

/// <summary>Something that lives in a room and may hold one of the room's places for what the enemies launch and leave.</summary>
public interface IHoldsPlace
{
    /// <summary>Whether it holds one of those places.</summary>
    bool HoldsPlace { get; }

    /// <summary>Whether it is kept apart from the room's count of them, taking none. No, unless it says so.</summary>
    bool IsUncounted => false;
}
