namespace Engine.World;

/// <summary>A room's condition that shakes the room, and says what of it a shake with updates left throws.</summary>
public interface IThrowsRoom
{
    /// <summary>Whether it is shaking the room now.</summary>
    bool IsShaking { get; }

    /// <summary>Whether its shake reaches what the room's enemies have launched and left.</summary>
    bool ThrowsThings { get; }

    /// <summary>Whether its shake throws the room's tiles.</summary>
    bool ThrowsTiles { get; }
}
