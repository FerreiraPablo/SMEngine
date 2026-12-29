using Engine.Shared;
using Engine.Values;

namespace Engine.World;

/// <summary>
/// Something of a room that may carry a light: the player, a shot, a room object. In a dark room
/// (<see cref="Room.IsDark"/>) a place is lit only within such a light (<see cref="Room.IsLit"/>), which is what play
/// asks; what is drawn of the dark and of the light reads the same (<see cref="DarkCover"/>) and is never read back.
/// </summary>
public interface IGivesLight
{
    /// <summary>The pixels its light reaches now, a box about its place; null while it gives none.</summary>
    PixelRect? Lit { get; }

    /// <summary>The box <paramref name="light"/> reaches about <paramref name="at"/>: every pixel less than each of its reaches away.</summary>
    /// <param name="at">The place of what carries it.</param>
    /// <param name="light">How far it reaches.</param>
    /// <returns>The pixels within it; empty for a reach of nothing.</returns>
    static PixelRect Box(PixelPosition at, LightData light)
    {
        ArgumentNullException.ThrowIfNull(light);
        ArgumentOutOfRangeException.ThrowIfNegative(light.Across);
        ArgumentOutOfRangeException.ThrowIfNegative(light.Down);
        return light.Across == 0 || light.Down == 0
            ? new PixelRect(at.X.Whole, at.Y.Whole, 0, 0)
            : new PixelRect(at.X.Whole - light.Across + 1, at.Y.Whole - light.Down + 1, light.Across * 2 - 1, light.Down * 2 - 1);
    }
}
