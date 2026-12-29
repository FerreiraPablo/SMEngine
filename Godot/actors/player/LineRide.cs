using Engine.Shared;

namespace Engine.Actors;

/// <summary>
/// The ride of something along a line strung between two places: it is some way along the line, goes further along
/// or back each update at a speed, and stops at either end. Whoever rides is put where it is each update
/// (<see cref="Place"/>), and says what the ride does to them, as with a swing (<see cref="LineSwing"/>).
/// </summary>
public sealed class LineRide
{
    /// <summary>A ride of the line from <paramref name="from"/> to <paramref name="to"/>, begun at <paramref name="along"/> of it.</summary>
    /// <param name="from">The end the ride is counted from, in the room.</param>
    /// <param name="to">The other end, in the room; not the same place.</param>
    /// <param name="along">How far along it begins, in pixels from <paramref name="from"/>; kept within the line.</param>
    /// <exception cref="ArgumentException">The two ends are one place.</exception>
    public LineRide(PixelPosition from, PixelPosition to, double along = 0)
    {
        double across = to.X.Whole - from.X.Whole, down = to.Y.Whole - from.Y.Whole;
        Length = Math.Sqrt(across * across + down * down);
        if (Length == 0)
            throw new ArgumentException("A line that is ridden is strung between two places.");
        (From, To, Along) = (from, to, Math.Clamp(along, 0, Length));
    }

    /// <summary>
    /// A ride of the line from <paramref name="from"/> to <paramref name="to"/>, begun at the place of it nearest
    /// <paramref name="rider"/>, as one who takes hold of it part of the way along.
    /// </summary>
    /// <param name="from">The end the ride is counted from, in the room.</param>
    /// <param name="to">The other end, in the room; not the same place.</param>
    /// <param name="rider">Where whoever takes hold of it is, in the room.</param>
    /// <returns>The ride, at rest where the rider is nearest the line.</returns>
    public static LineRide Nearest(PixelPosition from, PixelPosition to, PixelPosition rider)
    {
        var ride = new LineRide(from, to);
        double across = to.X.Whole - from.X.Whole, down = to.Y.Whole - from.Y.Whole;
        double along = ((rider.X.Whole - from.X.Whole) * across + (rider.Y.Whole - from.Y.Whole) * down) / ride.Length;
        ride.Along = Math.Clamp(along, 0, ride.Length);
        return ride;
    }

    /// <summary>The end the ride is counted from.</summary>
    public PixelPosition From { get; }

    /// <summary>The other end.</summary>
    public PixelPosition To { get; }

    /// <summary>How long the line is, in pixels.</summary>
    public double Length { get; }

    /// <summary>How far along the line the rider is, in pixels from <see cref="From"/>.</summary>
    public double Along { get; private set; }

    /// <summary>Whether the rider is at the end the ride is counted from.</summary>
    public bool IsAtFrom => Along <= 0;

    /// <summary>Whether the rider is at the other end.</summary>
    public bool IsAtTo => Along >= Length;

    /// <summary>Plays one update of the ride: the rider goes along the line by <paramref name="speed"/>, and no further than its ends.</summary>
    /// <param name="speed">How far, in pixels: more than nothing toward <see cref="To"/>, less toward <see cref="From"/>.</param>
    /// <returns>Whether the rider is at an end of the line.</returns>
    public bool Step(double speed)
    {
        Along = Math.Clamp(Along + speed, 0, Length);
        return IsAtFrom || IsAtTo;
    }

    /// <summary>Where the rider is, in the room.</summary>
    public PixelPosition Place => PixelPosition.FromWhole(
        From.X.Whole + (int)Math.Round((To.X.Whole - From.X.Whole) * Along / Length), From.Y.Whole + (int)Math.Round((To.Y.Whole - From.Y.Whole) * Along / Length));
}
