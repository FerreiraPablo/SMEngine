using Engine.Actors.Components;
using Engine.Collision;
using Engine.Shared;

namespace Engine.Actors.Movement;

/// <summary>
/// Waiting, springing out and coming back: the mover rests at its home, springs away from it at a speed that falls
/// off each update until it is spent or something stops it, then comes back at a steady speed and rests again. It
/// springs upward, or downward where it hangs. It springs by itself when its wait is over, or only when it is told to.
/// </summary>
public sealed class Spring
{
    /// <summary>The speed it springs away with.</summary>
    public Pixels SpringSpeed { get; set; } = Pixels.FromWhole(6);

    /// <summary>How much of that speed it loses each update.</summary>
    public Pixels Slowing { get; set; } = Pixels.FromParts(0, Pixels.FractionsPerPixel / 4);

    /// <summary>How far it goes each update coming back.</summary>
    public Pixels ReturnSpeed { get; set; } = Pixels.FromWhole(1);

    /// <summary>Whether it springs downward, from a ceiling, and not upward.</summary>
    public bool Downward { get; set; }

    /// <summary>How many updates it rests at home between springs.</summary>
    public int WaitUpdates { get; set; } = 60;

    /// <summary>Whether it springs by itself when its wait is over. One that does not waits for <see cref="Release"/>.</summary>
    public bool SpringsItself { get; set; } = true;

    /// <summary>How its moves are tried; null for the way the game gives its enemies.</summary>
    public MoveOptions? Options { get; set; }

    /// <summary>What it is doing; none until it is first launched or moved, while it is resting with no wait left.</summary>
    private StateMachine<IMoves>? _stage;

    /// <summary>What its move of this update is reported as.</summary>
    private MoveReport _report;

    /// <summary>Its stages, which are those of the one mover it moves.</summary>
    /// <param name="mover">The mover.</param>
    private StateMachine<IMoves> StageOf(IMoves mover) => _stage ??= new StateMachine<IMoves>(mover, new Resting(this, Countdown.Over));

    /// <summary>Whether it is at its home, waiting.</summary>
    public bool IsResting => _stage is null || _stage.Current is Resting;

    /// <summary>Springs <paramref name="mover"/> now from where it is, if it is resting; its wait is cut short.</summary>
    public void Release(IMoves mover)
    {
        StateMachine<IMoves> stage = StageOf(mover);
        if (stage.Current is Resting)
            stage.ChangeTo(new Springing(this, mover.Position.Y));
    }

    /// <summary>
    /// Moves <paramref name="mover"/> for one update. What stops its spring is reported as a ceiling or, for one that
    /// springs downward, a floor; being home again is reported as finished.
    /// </summary>
    public MoveReport Step(IMoves mover)
    {
        _report = MoveReport.Nothing;
        StageOf(mover).Step();
        return _report;
    }

    /// <summary>At home, waiting: for its wait to be over, where it springs by itself, or to be released.</summary>
    /// <param name="spring">The spring, whose settings it waits by.</param>
    /// <param name="wait">The updates of its wait; over already for the rest a spring begins in.</param>
    private sealed class Resting(Spring spring, Countdown wait) : State<IMoves>
    {
        /// <summary>The updates left of its wait.</summary>
        private Countdown _wait = wait;

        /// <inheritdoc/>
        public override State<IMoves> Step(IMoves owner)
        {
            _wait = _wait.Stepped();
            return spring.SpringsItself && !_wait.IsRunning ? new Springing(spring, owner.Position.Y) : this;
        }
    }

    /// <summary>Going away from home, slowing, until its speed is spent or something stops it.</summary>
    /// <param name="spring">The spring, whose settings it springs by.</param>
    /// <param name="home">How high its home is.</param>
    private sealed class Springing(Spring spring, Pixels home) : State<IMoves>
    {
        /// <summary>The speed it has left.</summary>
        private Pixels _speed = spring.SpringSpeed;

        /// <inheritdoc/>
        public override State<IMoves> Step(IMoves owner)
        {
            int away = spring.Downward ? 1 : -1;
            bool stopped = Moving.Down(owner, _speed * away, spring.Options).Blocked;
            _speed -= spring.Slowing;
            spring._report = new MoveReport(false, stopped && spring.Downward, stopped && !spring.Downward, false, false);
            return stopped || _speed <= Pixels.Zero ? new Returning(spring, home) : this;
        }
    }

    /// <summary>Coming back home at a steady speed.</summary>
    /// <param name="spring">The spring, whose settings it comes back by.</param>
    /// <param name="home">How high its home is.</param>
    private sealed class Returning(Spring spring, Pixels home) : State<IMoves>
    {
        /// <inheritdoc/>
        public override State<IMoves> Step(IMoves owner)
        {
            int away = spring.Downward ? 1 : -1;
            Pixels left = (owner.Position.Y - home).Abs();
            Moving.Down(owner, (left < spring.ReturnSpeed ? left : spring.ReturnSpeed) * -away, spring.Options);
            if (owner.Position.Y != home && left > spring.ReturnSpeed)
                return this;
            spring._report = new MoveReport(false, false, false, false, true);
            return new Resting(spring, Countdown.Of(spring.WaitUpdates));
        }
    }
}
