using Engine.Shared;
using Godot;

namespace Engine.World;

/// <summary>
/// What is drawn of a room dark to play (<see cref="Room.IsDark"/>): the dark laid over all of the room on the display
/// but what its lights reach (<see cref="Room.Lights"/>). It reads the same facts play asks, the room's dark and the
/// boxes of its lights, and nothing of play reads it back. The room has one, and tells it what to cover each time it
/// is shown; in a room that is not dark it covers nothing.
/// </summary>
public partial class DarkCover : Node2D
{
    /// <summary>The rectangles of the room covered now.</summary>
    private IReadOnlyList<PixelRect> _covered = [];

    /// <summary>The colour of the dark.</summary>
    private Color _colour = Colors.Black;

    /// <summary>A cover that lies over the room's things and its liquid, under what is laid over the whole room.</summary>
    public DarkCover()
    {
        Name = "DarkCover";
        ZIndex = RoomDepth.Overlay - 1;
        ZAsRelative = false;
    }

    /// <summary>The rectangles of the room covered now, in its pixels; none in a room that is not dark.</summary>
    public IReadOnlyList<PixelRect> Covered => _covered;

    /// <summary>Covers <paramref name="covered"/> in <paramref name="colour"/>, in place of what it covered.</summary>
    /// <param name="covered">The rectangles of the room to cover, in its pixels.</param>
    /// <param name="colour">The colour of the dark.</param>
    public void Cover(IReadOnlyList<PixelRect> covered, Color colour)
    {
        ArgumentNullException.ThrowIfNull(covered);
        if (colour == _colour && covered.SequenceEqual(_covered))
            return;
        (_covered, _colour) = (covered, colour);
        QueueRedraw();
    }

    /// <summary>All of <paramref name="shown"/> that none of <paramref name="lights"/> reaches, as rectangles that do not overlap.</summary>
    /// <param name="shown">The part of the room on the display.</param>
    /// <param name="lights">The boxes the room's lights reach.</param>
    /// <returns>The rectangles, in rows from the top, each row's from the left.</returns>
    public static IReadOnlyList<PixelRect> Unlit(PixelRect shown, IEnumerable<PixelRect> lights)
    {
        ArgumentNullException.ThrowIfNull(lights);
        List<PixelRect> within = [.. lights.Where(light => !light.IsEmpty && light.Overlaps(shown))];
        var unlit = new List<PixelRect>();
        if (shown.IsEmpty)
            return unlit;

        // The rows between every top and bottom of a light: within one, the same lights lie across the whole of it.
        int[] cuts = [.. within.SelectMany(light => new[] { light.Top, light.Bottom }).Append(shown.Top).Append(shown.Bottom)
            .Where(cut => cut >= shown.Top && cut <= shown.Bottom).Distinct().Order()];
        for (int row = 0; row + 1 < cuts.Length; row++)
        {
            int top = cuts[row], bottom = cuts[row + 1], left = shown.Left;
            foreach (PixelRect light in within.Where(light => light.Top <= top && light.Bottom >= bottom).OrderBy(light => light.Left))
            {
                if (light.Left > left)
                    unlit.Add(new PixelRect(left, top, Math.Min(light.Left, shown.Right) - left, bottom - top));
                left = Math.Max(left, light.Right);
            }

            if (left < shown.Right)
                unlit.Add(new PixelRect(left, top, shown.Right - left, bottom - top));
        }

        return unlit;
    }

    /// <inheritdoc/>
    public override void _Draw()
    {
        foreach (PixelRect covered in _covered)
            DrawRect(new Rect2(covered.Left, covered.Top, covered.Width, covered.Height), _colour);
    }
}
