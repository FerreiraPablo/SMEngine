using Engine.Actors.Components;
using Engine.Shared;

namespace Engine.Actors.Movement;

/// <summary>
/// Coming out, flying off and being home again: the mover waits at its home until it is launched, comes out of it
/// upward or downward for a set distance, flies off the way it faces, and, once it has left the view, is put back at
/// its home to wait again. It goes through whatever is there, as a thing that comes out of a pipe or a wall does.
/// </summary>
public sealed class Sortie
{
    /// <summary>How far it goes each update coming out.</summary>
    public Pixels EmergeSpeed { get; set; } = Pixels.FromWhole(1);

    /// <summary>How far it comes out before it flies off, in pixels.</summary>
    public int EmergeDistance { get; set; } = 16;

    /// <summary>Whether it comes out downward, and not upward.</summary>
    public bool EmergesDownward { get; set; }

    /// <summary>How far it goes across each update flying off.</summary>
    public Pixels FlightSpeed { get; set; } = Pixels.FromWhole(2);

    /// <summary>How far past the view's edges it must be to count as gone, in pixels (<see cref="World.Room.IsInView(PixelPosition, int)"/>).</summary>
    public int GoneMargin { get; set; } = 16;

    /// <summary>What it is doing; none until it is first launched or moved, while it is at home.</summary>
    private StateMachine<IMoves>? _stage;

    /// <summary>What its move of this update is reported as.</summary>
    private MoveReport _report;

    /// <summary>Its stages, which are those of the one mover it moves.</summary>
    /// <param name="mover">The mover.</param>
    private StateMachine<IMoves> StageOf(IMoves mover) => _stage ??= new StateMachine<IMoves>(mover, new Home());

    /// <summary>Whether it is at its home, waiting to be launched.</summary>
    public bool IsHome => _stage is null || _stage.Current is Home;

    /// <summary>Whether it is flying off.</summary>
    public bool IsFlying => _stage?.Current is Flying;

    /// <summary>Sends <paramref name="mover"/> out from where it is, which is its home. One already out goes on as it was.</summary>
    public void Launch(IMoves mover)
    {
        StateMachine<IMoves> stage = StageOf(mover);
        if (stage.Current is Home)
            stage.ChangeTo(new Emerging(this, mover.Position));
    }

    /// <summary>Moves <paramref name="mover"/> for one update; being home again is reported as finished.</summary>
    public MoveReport Step(IMoves mover)
    {
        _report = MoveReport.Nothing;
        StageOf(mover).Step();
        return _report;
    }

    /// <summary>At home, waiting to be launched.</summary>
    private sealed class Home : State<IMoves>
    {
        /// <inheritdoc/>
        public override State<IMoves> Step(IMoves owner) => this;
    }

    /// <summary>Coming out of its home.</summary>
    /// <param name="sortie">The sortie, whose settings it comes out by.</param>
    /// <param name="home">Where its home is.</param>
    private sealed class Emerging(Sortie sortie, PixelPosition home) : State<IMoves>
    {
        /// <inheritdoc/>
        public override State<IMoves> Step(IMoves owner)
        {
            owner.Position += new PixelOffset(Pixels.Zero, sortie.EmergesDownward ? sortie.EmergeSpeed : -sortie.EmergeSpeed);
            return Math.Abs(owner.Position.Y.Whole - home.Y.Whole) >= sortie.EmergeDistance ? new Flying(sortie, home) : this;
        }
    }

    /// <summary>Flying off, until it has left the view and is put back at its home.</summary>
    /// <param name="sortie">The sortie, whose settings it flies by.</param>
    /// <param name="home">Where its home is.</param>
    private sealed class Flying(Sortie sortie, PixelPosition home) : State<IMoves>
    {
        /// <inheritdoc/>
        public override State<IMoves> Step(IMoves owner)
        {
            owner.Position += new PixelOffset(owner.Facing.Toward(sortie.FlightSpeed), Pixels.Zero);
            if (owner.Room.IsInView(owner.Position, sortie.GoneMargin))
                return this;
            owner.Position = home;
            sortie._report = new MoveReport(false, false, false, false, true);
            return new Home();
        }
    }
}
