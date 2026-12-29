using Engine.Shared;

namespace Engine.Actors;

/// <summary>
/// A cone of sight from an eye: it opens wider each update it is held open, up to its widest, and is turned up and
/// down between its limits. It says what it sees (<see cref="Sees"/>) and the box it lies in
/// (<see cref="BoundsWithin"/>), by which what draws it shows the room as sight sees it
/// (<see cref="Engine.World.Terrain.DrawSeen"/>) clipped to the cone. Its angles are counted in the steps of a
/// heading (<see cref="Heading.PerTurn"/>); its way is counted from level ahead, more than nothing for down.
/// </summary>
/// <param name="widest">Half its width when it is fully open.</param>
/// <param name="opensBy">How much of half its width it opens each update.</param>
/// <param name="highest">The furthest up it turns, nothing or less.</param>
/// <param name="lowest">The furthest down it turns, nothing or more.</param>
public sealed class SightCone(int widest, int opensBy, int highest, int lowest)
{
    /// <summary>Half its width now; nothing while it is shut.</summary>
    public int HalfWidth { get; private set; }

    /// <summary>The way it looks, from level ahead, more than nothing for down.</summary>
    public int Way { get; private set; }

    /// <summary>Whether it is open at all.</summary>
    public bool IsOpen => HalfWidth > 0;

    /// <summary>Opens it a little wider, up to its widest.</summary>
    public void Open() => HalfWidth = Math.Min(widest, HalfWidth + opensBy);

    /// <summary>Shuts it, looking level ahead again.</summary>
    public void Shut() => (HalfWidth, Way) = (0, 0);

    /// <summary>Turns it, as far as its limits.</summary>
    /// <param name="by">How far, more than nothing for down.</param>
    public void Turn(int by) => Way = Math.Clamp(Way + by, highest, lowest);

    /// <summary>Whether it sees <paramref name="point"/>, however far off, from <paramref name="eye"/> facing <paramref name="facing"/>.</summary>
    /// <param name="eye">Where it looks from, in the room.</param>
    /// <param name="facing">The way ahead.</param>
    /// <param name="point">The point asked about, in the room.</param>
    public bool Sees(PixelPosition eye, Facing facing, PixelPosition point)
    {
        if (!IsOpen)
            return false;
        int ahead = (point.X.Whole - eye.X.Whole) * (facing == Facing.Right ? 1 : -1), down = point.Y.Whole - eye.Y.Whole;
        return (ahead == 0 && down == 0) || Math.Abs(Heading.FromSteps(Way).StepsTo(Heading.Of(PixelOffset.FromWhole(ahead, down)))) <= HalfWidth;
    }

    /// <summary>The box the cone lies in as far as <paramref name="reach"/> from <paramref name="eye"/>: what sight can fall on is within it.</summary>
    /// <param name="eye">Where it looks from, in the room.</param>
    /// <param name="facing">The way ahead.</param>
    /// <param name="reach">How far it is drawn, in pixels.</param>
    public PixelRect BoundsWithin(PixelPosition eye, Facing facing, int reach)
    {
        Pixels far = Pixels.FromWhole(reach);
        PixelOffset upper = Heading.FromSteps(Way - HalfWidth).OnCircle(far), lower = Heading.FromSteps(Way + HalfWidth).OnCircle(far);
        if (facing != Facing.Right)
            (upper, lower) = (upper with { X = -upper.X }, lower with { X = -lower.X });
        PixelOffset[] corners = [PixelOffset.Zero, upper, lower];
        int left = corners.Min(corner => corner.X.Whole), right = corners.Max(corner => Above(corner.X));
        int top = corners.Min(corner => corner.Y.Whole), bottom = corners.Max(corner => Above(corner.Y));
        return new PixelRect(eye.X.Whole + left, eye.Y.Whole + top, right - left, bottom - top);
    }

    /// <summary>The first whole pixel that is no less than <paramref name="distance"/>.</summary>
    private static int Above(Pixels distance) => distance.Fraction == 0 ? distance.Whole : distance.Whole + 1;
}
