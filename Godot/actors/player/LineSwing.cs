using Engine.Shared;

namespace Engine.Actors;

/// <summary>
/// The swing of something hanging from a line: a line of a length that turns about what holds it, pulled by gravity
/// and pushed by whoever hangs. Whoever hangs is put where its end is each update (<see cref="EndFrom"/>). Its turning
/// is counted in whole numbers, far finer than a heading's steps, so that a swing plays the same wherever it is played.
/// </summary>
public sealed class LineSwing
{
    /// <summary>How many of the parts a swing's turning is counted in make one step of a heading.</summary>
    public const int PartsPerStep = 65536;

    /// <summary>How many of those parts make the angle whose arc is as long as the line: a turn's parts over twice pi, to the nearest.</summary>
    private const long PartsPerArc = 683565276;

    /// <summary>Half a pixel, by which a place is taken to the nearest whole pixel.</summary>
    private static readonly Pixels Half = Pixels.FromParts(0, Pixels.FractionsPerPixel / 2);

    /// <summary>The way the line points from what holds it, in parts.</summary>
    private long _way;

    /// <summary>A swing of <paramref name="length"/> pointing <paramref name="way"/>, at rest.</summary>
    /// <param name="length">How long the line is, more than nothing.</param>
    /// <param name="way">The way the line points from what holds it: downward for one hanging still.</param>
    /// <exception cref="ArgumentOutOfRangeException">The length is nothing or less.</exception>
    public LineSwing(Pixels length, Heading way)
    {
        if (length <= Pixels.Zero)
            throw new ArgumentOutOfRangeException(nameof(length), length, "A swing's line has a length.");
        (Length, _way) = (length, (long)way.Steps * PartsPerStep);
    }

    /// <summary>The swing of a line held at <paramref name="anchor"/> whose end is at <paramref name="end"/>, at rest.</summary>
    /// <param name="anchor">Where the line is held, in the room.</param>
    /// <param name="end">Where whoever hangs is, in the room; not the same place.</param>
    public static LineSwing Between(PixelPosition anchor, PixelPosition end)
    {
        long across = end.X.Whole - anchor.X.Whole, down = end.Y.Whole - anchor.Y.Whole;
        long parts = (long)Root((UInt128)(across * across + down * down) * Pixels.FractionsPerPixel * Pixels.FractionsPerPixel);
        return new LineSwing(
            Pixels.FromParts((int)(parts / Pixels.FractionsPerPixel), (int)(parts % Pixels.FractionsPerPixel)),
            Heading.Toward(PixelPosition.FromWhole(anchor.X.Whole, anchor.Y.Whole), PixelPosition.FromWhole(end.X.Whole, end.Y.Whole)));
    }

    /// <summary>How long the line is: drawn in or let out by whoever hangs.</summary>
    public Pixels Length { get; set; }

    /// <summary>The way the line points from what holds it, to the step.</summary>
    public Heading Way => Heading.FromSteps((int)(_way / PartsPerStep));

    /// <summary>
    /// Reels the line in or pays it out by <paramref name="by"/>, as whoever hangs does at a speed each update, and no
    /// shorter than <paramref name="shortest"/> nor longer than <paramref name="longest"/>. The swing turns on as it
    /// did: only its length changes.
    /// </summary>
    /// <param name="by">How much longer it gets: less than nothing reels it in.</param>
    /// <param name="shortest">The least length it is reeled in to, more than nothing.</param>
    /// <param name="longest">The most it is paid out to, no less than <paramref name="shortest"/>.</param>
    /// <returns>How much longer it got, which is nothing at the limit it was reeled toward.</returns>
    public Pixels Reel(Pixels by, Pixels shortest, Pixels longest)
    {
        if (shortest <= Pixels.Zero)
            throw new ArgumentOutOfRangeException(nameof(shortest), shortest, "A line is reeled in to a length.");
        if (longest < shortest)
            throw new ArgumentOutOfRangeException(nameof(longest), longest, "A line is paid out no less far than it is reeled in.");
        Pixels before = Length, reeled = before + by;
        // A line already shorter or longer than its limits is not jumped to them: it only never goes further past.
        if (by.IsNegative)
        {
            Pixels held = reeled < shortest ? shortest : reeled;
            Length = held < before ? held : before;
        }
        else
        {
            Pixels held = reeled > longest ? longest : reeled;
            Length = held > before ? held : before;
        }

        return Length - before;
    }

    /// <summary>How far it turns each update, clockwise, in parts of a heading's step (<see cref="PartsPerStep"/>).</summary>
    public long Turning { get; set; }

    /// <summary>Plays one update of the swing: gravity and the push change its turning, and it turns.</summary>
    /// <param name="gravity">The speed down gained each update.</param>
    /// <param name="push">The speed gained along the swing by whoever hangs pushing, more than nothing to the right.</param>
    public void Step(Pixels gravity, Pixels push = default)
    {
        // Gravity turns the line by as much of itself as lies across the line, which is as much as the line points across.
        Pixels gained = Way.Velocity(gravity).X - push;
        Turning += (long)((Int128)Parts(gained) * PartsPerArc / Parts(Length));
        long turn = (long)Heading.PerTurn * PartsPerStep;
        _way = (((_way + Turning) % turn) + turn) % turn;
    }

    /// <summary>Where the line's end is, held at <paramref name="anchor"/>.</summary>
    /// <param name="anchor">Where the line is held, in the room.</param>
    public PixelPosition EndFrom(PixelPosition anchor)
    {
        PixelOffset reached = Way.OnCircle(Length);
        return PixelPosition.FromWhole(anchor.X.Whole + (reached.X + Half).Whole, anchor.Y.Whole + (reached.Y + Half).Whole);
    }

    /// <summary>A distance as a count of the parts of a pixel.</summary>
    private static long Parts(Pixels distance) => (long)distance.Whole * Pixels.FractionsPerPixel + distance.Fraction;

    /// <summary>The whole number whose square is the most that is no more than <paramref name="of"/>.</summary>
    private static UInt128 Root(UInt128 of)
    {
        if (of < 2)
            return of;
        UInt128 guess = of, next = (of + 1) / 2;
        while (next < guess)
            (guess, next) = (next, (next + of / next) / 2);
        return guess;
    }
}
