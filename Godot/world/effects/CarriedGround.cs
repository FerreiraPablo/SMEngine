using Engine.Shared;
using Godot;

namespace Engine.World.Effects;

/// <summary>
/// The ground of a room as it is seen, with the terrain that is a thing's body (<see cref="ICarriesGround"/>) where the thing is now
/// and not where it rests. Presentation alone: play meets the terrain itself.
/// </summary>
internal sealed class CarriedGround
{
    private readonly ICarriesGround[] _carriers;

    /// <summary>For each carrier, its ground at rest and how far it was from there as last followed (<see cref="Follow"/>).</summary>
    private readonly (PixelRect AtRest, int Right, int Down)[] _carried;

    /// <summary>For each carrier, all its ground takes up, where it is and where it rests, with a pixel to spare: what lies outside every one of them is the room's own ground (<see cref="IsNear"/>).</summary>
    private readonly Rect2[] _about;

    /// <summary>How far each carrier moved between the last two times it was followed, in pixels.</summary>
    private readonly Vector2[] _moved;

    /// <summary>The ground carried by the things of <paramref name="room"/>, where they are now.</summary>
    public CarriedGround(Room room)
    {
        _carriers = [.. room.GetChildren().OfType<ICarriesGround>()];
        _carried = new (PixelRect, int, int)[_carriers.Length];
        _about = new Rect2[_carriers.Length];
        _moved = new Vector2[_carriers.Length];
        Follow();
        Array.Clear(_moved);
    }

    /// <summary>Asks each carrier where it is now, for all the places asked of after: once an update.</summary>
    public void Follow()
    {
        for (int i = 0; i < _carriers.Length; i++)
        {
            (int right, int down) = _carriers[i].FromRest;
            _moved[i] = new Vector2(right - _carried[i].Right, down - _carried[i].Down);
            PixelRect atRest = _carriers[i].GroundAtRest;
            _carried[i] = (atRest, right, down);
            var rests = new Rect2(atRest.Left, atRest.Top, atRest.Width, atRest.Height);
            _about[i] = rests.Merge(rests with { Position = rests.Position + new Vector2(right, down) }).Grow(1);
        }
    }

    /// <summary>
    /// Whether anything carried may lie on the way from <paramref name="from"/> to <paramref name="to"/>. It is asked once of a way,
    /// and one far from every carrier is then followed by the room's terrain alone, a pixel at a time, at no more cost than in a
    /// room that has none.
    /// </summary>
    /// <param name="from">Where the way begins, in the room's pixels.</param>
    /// <param name="to">Where it ends.</param>
    public bool IsNear(Vector2 from, Vector2 to)
    {
        (float left, float right) = from.X < to.X ? (from.X, to.X) : (to.X, from.X);
        (float top, float bottom) = from.Y < to.Y ? (from.Y, to.Y) : (to.Y, from.Y);
        foreach (Rect2 about in _about)
        {
            if (right >= about.Position.X && left <= about.End.X && bottom >= about.Position.Y && top <= about.End.Y)
                return true;
        }

        return false;
    }

    /// <summary>Whether the ground is seen to be solid at a point in the room's pixels; outside the room only a body carried there is.</summary>
    /// <param name="terrain">The room's terrain.</param>
    /// <param name="at">The point.</param>
    public bool IsSolidAt(Terrain terrain, Vector2 at)
    {
        bool away = false;
        foreach ((PixelRect atRest, int right, int down) in _carried)
        {
            // One at rest is where its body is laid, and the terrain itself says.
            if (right == 0 && down == 0)
                continue;
            Vector2 resting = at - new Vector2(right, down);
            if (Holds(atRest, resting) && PixelBits.IsSolidAt(terrain, resting))
                return true;
            // Where a thing rests its body is laid still, though the thing is away.
            away |= Holds(atRest, at);
        }

        return !away && PixelBits.IsSolidAt(terrain, at);
    }

    /// <summary>Which carrier's body is solid at a point, for <see cref="MovedBy"/>; null for none's.</summary>
    /// <param name="terrain">The room's terrain.</param>
    /// <param name="at">The point, in the room's pixels.</param>
    public int? CarrierAt(Terrain terrain, Vector2 at)
    {
        for (int i = 0; i < _carried.Length; i++)
        {
            Vector2 resting = at - new Vector2(_carried[i].Right, _carried[i].Down);
            if (Holds(_carried[i].AtRest, resting) && PixelBits.IsSolidAt(terrain, resting))
                return i;
        }

        return null;
    }

    /// <summary>How far a carrier moved between the last two times it was followed, in pixels.</summary>
    /// <param name="carrier">Which carrier, as <see cref="CarrierAt"/> gave it.</param>
    public Vector2 MovedBy(int carrier) => _moved[carrier];

    private static bool Holds(PixelRect rect, Vector2 at) =>
        at.X >= rect.Left && at.X < rect.Right && at.Y >= rect.Top && at.Y < rect.Bottom;
}
