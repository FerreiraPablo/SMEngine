using Engine.Collision;
using Engine.Shared;
using Engine.World;

namespace Engine.Actors;

/// <summary>
/// A line that reaches out and latches: fired a way, its end goes further from where it is held each update, takes
/// hold of the first thing there that can be latched onto (<see cref="ILatchable"/>), and is given up where it meets
/// the room's solid ground or has reached as far as it goes. What it holds is told as it is taken hold of and let go.
/// Whoever fires it says where it is held from each update, and what hanging from it does to them
/// (<see cref="LineSwing"/>, whose length they may reel in and pay out), and may pull what it holds toward them
/// (<see cref="Pull"/>). A line strung between two places is ridden by <see cref="LineRide"/>.
/// </summary>
/// <param name="reach">How far the line goes at most, in pixels.</param>
/// <param name="speed">How much longer it gets each update.</param>
public sealed class LatchLine(int reach, Pixels speed)
{
    /// <summary>Half a pixel, by which a place is taken to the nearest whole pixel.</summary>
    private static readonly Pixels Half = Pixels.FromParts(0, Pixels.FractionsPerPixel / 2);

    /// <summary>The way it was fired.</summary>
    private Heading _way;

    /// <summary>Whether it is out: fired, and neither given up nor let go.</summary>
    public bool IsOut { get; private set; }

    /// <summary>How long it is now.</summary>
    public Pixels Length { get; private set; }

    /// <summary>What it has hold of; null while it holds nothing.</summary>
    public ILatchable? Held { get; private set; }

    /// <summary>Whether it has hold of something.</summary>
    public bool IsLatched => Held is not null;

    /// <summary>Where its end was as it last reached out, in the room.</summary>
    public PixelPosition Tip { get; private set; }

    /// <summary>Where its end is: where what it holds says a line holds it, or where it last reached.</summary>
    public PixelPosition End => Held?.LatchPoint ?? Tip;

    /// <summary>Fires it a way, from no length. One already out is let go first.</summary>
    /// <param name="way">The way it goes.</param>
    public void Fire(Heading way)
    {
        Release();
        (_way, Length, IsOut) = (way, Pixels.Zero, true);
    }

    /// <summary>
    /// Plays one update of a line that is out and holds nothing: it gets longer, and its end takes hold of what can
    /// be latched onto there, or is given up in solid ground or at its full reach.
    /// </summary>
    /// <param name="collision">The room's colliders, among whose hurtboxes and solids what can be latched onto is looked for.</param>
    /// <param name="terrain">The room's terrain, whose solid ground stops it.</param>
    /// <param name="origin">Where it is held from on this update, in the room.</param>
    /// <param name="from">Whoever fired it, which it never takes hold of.</param>
    /// <returns>Whether it has hold of something.</returns>
    public bool Extend(CollisionWorld collision, Terrain terrain, PixelPosition origin, ICollisionOwner? from = null)
    {
        ArgumentNullException.ThrowIfNull(collision);
        ArgumentNullException.ThrowIfNull(terrain);
        if (!IsOut || IsLatched)
            return IsLatched;
        Length += speed;
        if (Length >= Pixels.FromWhole(reach))
        {
            Release();
            return false;
        }

        PixelOffset reached = _way.OnCircle(Length);
        Tip = PixelPosition.FromWhole(origin.X.Whole + (reached.X + Half).Whole, origin.Y.Whole + (reached.Y + Half).Whole);
        var around = PixelRect.Around(Tip.X.Whole, Tip.Y.Whole, 2, 2);
        ILatchable? found = collision.Overlapping(around, ColliderRole.Hurtbox, except: from)
            .Concat(collision.Overlapping(around, ColliderRole.Solid, except: from))
            .Select(collider => collider.CollisionOwner as ILatchable)
            .FirstOrDefault(latchable => latchable is { CanBeLatched: true });
        if (found is not null)
        {
            Held = found;
            found.Latched(Tip);
            return true;
        }

        if (terrain.IsSolidIn(new PixelRect(Tip.X.Whole, Tip.Y.Whole, 1, 1), SlopeTreatment.Wall))
            Release();
        return false;
    }

    /// <summary>
    /// Pulls what it holds toward where the line is held from, where what it holds can be pulled
    /// (<see cref="IPullable"/>), which answers the pull for itself.
    /// </summary>
    /// <param name="toward">Where the line is held from on this update, in the room.</param>
    /// <param name="by">How hard, in pixels an update, more than nothing.</param>
    /// <returns>Whether something was pulled: it holds something, and that can be pulled.</returns>
    public bool Pull(PixelPosition toward, double by)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(by);
        if (Held is not IPullable pulled)
            return false;
        pulled.Pulled(toward, by);
        return true;
    }

    /// <summary>Lets go of what it holds, which is told, and is out no more.</summary>
    public void Release()
    {
        Held?.Unlatched();
        (Held, IsOut) = (null, false);
    }
}
